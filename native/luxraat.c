// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

/*
 * A confined Lua 5.3 state for the scripts the Roon Core sends to a RAAT endpoint.
 *
 * A Lua error is a longjmp, which must not cross managed frames. So the managed side never touches the Lua API: it
 * calls lux_call, which runs protected, and it is called back through one host function that gets and returns plain
 * values.
 *
 * The state has no library that reaches files, processes, native modules or the debug interface. Memory is limited by
 * the allocator, running time by the number of VM instructions of one call.
 */

#include <math.h>
#include <stdint.h>
#include <stdlib.h>
#include <string.h>

#include "lua/lauxlib.h"
#include "lua/lua.h"
#include "lua/lualib.h"

#if defined(_WIN32)
#define LUX_EXPORT __declspec(dllexport)
#else
#define LUX_EXPORT __attribute__((visibility("default")))
#endif

/* The most values one call passes or returns */
#define MAX_VALUES 16
/* The instructions between two checks of the budget */
#define BUDGET_STEP 1000
/* The longest buffer a script may create */
#define MAX_BUFFER (64 << 20)
#define ERROR_SIZE 4096
#define BUFFER_TYPE "buffer"

enum { VALUE_NIL, VALUE_BOOLEAN, VALUE_INTEGER, VALUE_NUMBER, VALUE_BYTES };

enum { RESULT_OK, RESULT_ERROR, RESULT_EXHAUSTED };

/* A value crossing the boundary. The bytes belong to the side that passes them, for the duration of the call. */
typedef struct lux_value {
    int64_t type;
    union {
        int64_t integer;
        double number;
    } scalar;
    const void *data;
    int64_t length;
} lux_value;

/* Returns the number of results, or -1 with the error message as the first result */
typedef int (*lux_host)(void *context, const lux_value *arguments, int count, lux_value *results);

typedef struct lux_state {
    lua_State *lua;
    lux_host host;
    void *context;
    size_t used;
    size_t limit;
    int64_t budget;
    int exhausted;
    int dispatcher;
    char error[ERROR_SIZE];
} lux_state;

typedef struct buffer {
    size_t length;
    uint8_t data[];
} buffer;

typedef struct call {
    const lux_value *arguments;
    int count;
} call;

typedef struct chunk {
    const char *text;
    size_t length;
} chunk;

static lux_state *state_of(lua_State *L)
{
    return *(lux_state **)lua_getextraspace(L);
}

static void *allocate(void *context, void *block, size_t old_size, size_t new_size)
{
    lux_state *state = context;
    void *result;
    /* Without a block, old_size is the kind of object being created */
    if (block == NULL)
        old_size = 0;
    if (new_size == 0) {
        free(block);
        state->used -= old_size;
        return NULL;
    }
    if (new_size > old_size && new_size - old_size > state->limit - state->used)
        return NULL;
    result = realloc(block, new_size);
    if (result != NULL)
        state->used += new_size - old_size;
    return result;
}

/* Once the budget is spent the hook runs at every instruction, so that a script catching the error cannot go on */
static void on_count(lua_State *L, lua_Debug *record)
{
    lux_state *state = state_of(L);
    (void)record;
    state->budget -= BUDGET_STEP;
    if (state->budget > 0)
        return;
    state->exhausted = 1;
    lua_sethook(L, on_count, LUA_MASKCOUNT, 1);
    luaL_error(L, "the script ran for too long");
}

/* ---- buffer: byte arrays with offsets from 0 ---- */

static buffer *check_buffer(lua_State *L)
{
    return luaL_checkudata(L, 1, BUFFER_TYPE);
}

/* The bytes of argument 1 at the offset in argument 2 */
static uint8_t *check_range(lua_State *L, size_t count)
{
    buffer *self = check_buffer(L);
    lua_Integer offset = luaL_checkinteger(L, 2);
    luaL_argcheck(L, offset >= 0 && (size_t)offset <= self->length && count <= self->length - (size_t)offset, 2,
                  "outside the buffer");
    return self->data + offset;
}

static int buffer_new(lua_State *L)
{
    size_t length;
    const char *text = NULL;
    buffer *self;
    if (lua_type(L, 1) == LUA_TSTRING)
        text = lua_tolstring(L, 1, &length);
    else {
        lua_Integer size = luaL_checkinteger(L, 1);
        luaL_argcheck(L, size >= 0 && size <= MAX_BUFFER, 1, "invalid size");
        length = (size_t)size;
    }
    self = lua_newuserdata(L, sizeof *self + length);
    self->length = length;
    if (text != NULL)
        memcpy(self->data, text, length);
    else
        memset(self->data, 0, length);
    luaL_setmetatable(L, BUFFER_TYPE);
    return 1;
}

static int buffer_length(lua_State *L)
{
    lua_pushinteger(L, (lua_Integer)check_buffer(L)->length);
    return 1;
}

/* set_string(offset, text [, first, count]) */
static int buffer_set_string(lua_State *L)
{
    size_t length;
    const char *text = luaL_checklstring(L, 3, &length);
    lua_Integer first = luaL_optinteger(L, 4, 0);
    lua_Integer count;
    luaL_argcheck(L, first >= 0 && (size_t)first <= length, 4, "outside the string");
    count = luaL_optinteger(L, 5, (lua_Integer)(length - (size_t)first));
    luaL_argcheck(L, count >= 0 && (size_t)count <= length - (size_t)first, 5, "outside the string");
    memcpy(check_range(L, (size_t)count), text + first, (size_t)count);
    return 0;
}

static int buffer_get_string(lua_State *L)
{
    lua_Integer count = luaL_checkinteger(L, 3);
    luaL_argcheck(L, count >= 0, 3, "invalid length");
    lua_pushlstring(L, (const char *)check_range(L, (size_t)count), (size_t)count);
    return 1;
}

static uint64_t read_big_endian(lua_State *L, int size)
{
    const uint8_t *data = check_range(L, (size_t)size);
    uint64_t value = 0;
    int i;
    for (i = 0; i < size; i++)
        value = value << 8 | data[i];
    return value;
}

static int write_big_endian(lua_State *L, int size)
{
    uint8_t *data = check_range(L, (size_t)size);
    /* The scripts compute with floats too: a number with a fraction is rounded down */
    uint64_t value = lua_isinteger(L, 3) ? (uint64_t)lua_tointeger(L, 3)
                                         : (uint64_t)(lua_Integer)floor(luaL_checknumber(L, 3));
    int i;
    for (i = size - 1; i >= 0; i--) {
        data[i] = (uint8_t)value;
        value >>= 8;
    }
    return 0;
}

static int buffer_get_uint8(lua_State *L)
{
    lua_pushinteger(L, (lua_Integer)read_big_endian(L, 1));
    return 1;
}

static int buffer_get_int32(lua_State *L)
{
    lua_pushinteger(L, (int32_t)(uint32_t)read_big_endian(L, 4));
    return 1;
}

static int buffer_get_int64(lua_State *L)
{
    lua_pushinteger(L, (lua_Integer)read_big_endian(L, 8));
    return 1;
}

static int buffer_get_float64(lua_State *L)
{
    uint64_t bits = read_big_endian(L, 8);
    double value;
    memcpy(&value, &bits, sizeof value);
    lua_pushnumber(L, value);
    return 1;
}

static int buffer_set_uint8(lua_State *L)
{
    return write_big_endian(L, 1);
}

static int buffer_set_int32(lua_State *L)
{
    return write_big_endian(L, 4);
}

static int buffer_set_int64(lua_State *L)
{
    return write_big_endian(L, 8);
}

static const luaL_Reg buffer_methods[] = {
    {"length", buffer_length},
    {"set_string", buffer_set_string},
    {"get_string", buffer_get_string},
    {"set_uint8", buffer_set_uint8},
    {"get_uint8", buffer_get_uint8},
    {"set_int32_be", buffer_set_int32},
    {"get_int32_be", buffer_get_int32},
    {"set_int64_be", buffer_set_int64},
    {"get_int64_be", buffer_get_int64},
    {"get_float64_be", buffer_get_float64},
    {NULL, NULL}
};

static const luaL_Reg buffer_functions[] = {{"new", buffer_new}, {NULL, NULL}};

/* ---- values ---- */

static lux_value to_value(lua_State *L, int index)
{
    lux_value value = {VALUE_NIL, {0}, NULL, 0};
    buffer *bytes;
    size_t length;
    switch (lua_type(L, index)) {
    case LUA_TNIL:
        break;
    case LUA_TBOOLEAN:
        value.type = VALUE_BOOLEAN;
        value.scalar.integer = lua_toboolean(L, index);
        break;
    case LUA_TNUMBER:
        if (lua_isinteger(L, index)) {
            value.type = VALUE_INTEGER;
            value.scalar.integer = lua_tointeger(L, index);
        } else {
            value.type = VALUE_NUMBER;
            value.scalar.number = lua_tonumber(L, index);
        }
        break;
    case LUA_TSTRING:
        value.type = VALUE_BYTES;
        value.data = lua_tolstring(L, index, &length);
        value.length = (int64_t)length;
        break;
    default:
        bytes = luaL_testudata(L, index, BUFFER_TYPE);
        if (bytes == NULL)
            luaL_error(L, "a %s cannot be passed here", luaL_typename(L, index));
        value.type = VALUE_BYTES;
        value.data = bytes->data;
        value.length = (int64_t)bytes->length;
        break;
    }
    return value;
}

static void push_values(lua_State *L, const lux_value *values, int count)
{
    int i;
    luaL_checkstack(L, count, NULL);
    for (i = 0; i < count; i++)
        switch (values[i].type) {
        case VALUE_BOOLEAN:
            lua_pushboolean(L, values[i].scalar.integer != 0);
            break;
        case VALUE_INTEGER:
            lua_pushinteger(L, values[i].scalar.integer);
            break;
        case VALUE_NUMBER:
            lua_pushnumber(L, values[i].scalar.number);
            break;
        case VALUE_BYTES:
            lua_pushlstring(L, values[i].length > 0 ? values[i].data : "", (size_t)values[i].length);
            break;
        default:
            lua_pushnil(L);
            break;
        }
}

static int call_host(lua_State *L)
{
    lux_state *state = state_of(L);
    lux_value arguments[MAX_VALUES];
    lux_value results[MAX_VALUES];
    int count = lua_gettop(L);
    int i;
    if (count > MAX_VALUES)
        return luaL_error(L, "too many arguments");
    for (i = 0; i < count; i++)
        arguments[i] = to_value(L, i + 1);
    count = state->host(state->context, arguments, count, results);
    if (count < 0) {
        luaL_where(L, 2);
        push_values(L, results, 1);
        lua_concat(L, 2);
        return lua_error(L);
    }
    push_values(L, results, count);
    return count;
}

/* ---- protected calls ---- */

static int add_traceback(lua_State *L)
{
    luaL_traceback(L, L, luaL_tolstring(L, 1, NULL), 1);
    return 1;
}

static int open_state(lua_State *L)
{
    static const luaL_Reg libraries[] = {
        {"_G", luaopen_base},           {LUA_COLIBNAME, luaopen_coroutine}, {LUA_TABLIBNAME, luaopen_table},
        {LUA_STRLIBNAME, luaopen_string}, {LUA_MATHLIBNAME, luaopen_math},  {LUA_UTF8LIBNAME, luaopen_utf8},
        {NULL, NULL}
    };
    const chunk *bootstrap = lua_touserdata(L, 1);
    const luaL_Reg *library;
    for (library = libraries; library->func != NULL; library++) {
        luaL_requiref(L, library->name, library->func, 1);
        lua_pop(L, 1);
    }
    luaL_newmetatable(L, BUFFER_TYPE);
    luaL_newlib(L, buffer_methods);
    lua_setfield(L, -2, "__index");
    /* The scripts get no way to the metatable through getmetatable */
    lua_pushboolean(L, 0);
    lua_setfield(L, -2, "__metatable");
    lua_pop(L, 1);
    if (luaL_loadbufferx(L, bootstrap->text, bootstrap->length, "=bootstrap", "t") != LUA_OK)
        return lua_error(L);
    lua_pushcfunction(L, call_host);
    luaL_newlib(L, buffer_functions);
    lua_call(L, 2, 1);
    luaL_checktype(L, -1, LUA_TFUNCTION);
    state_of(L)->dispatcher = luaL_ref(L, LUA_REGISTRYINDEX);
    return 0;
}

static int dispatch(lua_State *L)
{
    const call *arguments = lua_touserdata(L, 1);
    lua_rawgeti(L, LUA_REGISTRYINDEX, state_of(L)->dispatcher);
    push_values(L, arguments->arguments, arguments->count);
    lua_call(L, arguments->count, 0);
    return 0;
}

static int run(lux_state *state, lua_CFunction function, void *argument, int64_t budget)
{
    lua_State *L = state->lua;
    int status;
    if (state->exhausted)
        return RESULT_EXHAUSTED;
    state->budget = budget;
    lua_pushcfunction(L, add_traceback);
    lua_pushcfunction(L, function);
    lua_pushlightuserdata(L, argument);
    status = lua_pcall(L, 1, 0, 1);
    state->error[0] = 0;
    /* Only a string: converting another value could allocate, outside a protected call */
    if (status != LUA_OK && lua_type(L, -1) == LUA_TSTRING) {
        strncpy(state->error, lua_tostring(L, -1), ERROR_SIZE - 1);
        state->error[ERROR_SIZE - 1] = 0;
    }
    lua_settop(L, 0);
    if (state->exhausted)
        return RESULT_EXHAUSTED;
    return status == LUA_OK ? RESULT_OK : RESULT_ERROR;
}

/* ---- interface ---- */

/* Creates a state that uses at most memory_limit bytes; NULL without memory */
LUX_EXPORT lux_state *lux_new(int64_t memory_limit, lux_host host, void *context)
{
    lux_state *state = calloc(1, sizeof *state);
    if (state == NULL)
        return NULL;
    state->limit = (size_t)memory_limit;
    state->host = host;
    state->context = context;
    state->lua = lua_newstate(allocate, state);
    if (state->lua == NULL) {
        free(state);
        return NULL;
    }
    *(lux_state **)lua_getextraspace(state->lua) = state;
    lua_sethook(state->lua, on_count, LUA_MASKCOUNT, BUDGET_STEP);
    return state;
}

/* Runs the bootstrap script with the host function and the buffer module; it returns the function lux_call calls */
LUX_EXPORT int lux_open(lux_state *state, const char *bootstrap, int64_t length, int64_t budget)
{
    chunk argument;
    argument.text = bootstrap;
    argument.length = (size_t)length;
    return run(state, open_state, &argument, budget);
}

/* Calls the function of the bootstrap script, for at most budget instructions */
LUX_EXPORT int lux_call(lux_state *state, const lux_value *arguments, int count, int64_t budget)
{
    call argument;
    argument.arguments = arguments;
    argument.count = count;
    return run(state, dispatch, &argument, budget);
}

/* The message of the last call that failed, UTF-8 */
LUX_EXPORT const char *lux_error(const lux_state *state)
{
    return state->error;
}

LUX_EXPORT void lux_free(lux_state *state)
{
    lua_close(state->lua);
    free(state);
}
