-- SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
-- SPDX-License-Identifier: GPL-3.0-or-later

-- Builds the environment of the Core's scripts over one host function, then removes what they must not reach.
-- Returns the function the host calls for each event.

local host, buffer = ...
local ipairs, pairs, pcall, select, error, tostring, type = ipairs, pairs, pcall, select, error, tostring, type
local setmetatable, rawget, rawset, load, collectgarbage = setmetatable, rawget, rawset, load, collectgarbage
local insert, remove, concat = table.insert, table.remove, table.concat

local events = {}

-- Runs a callback after the current call returns, as the scripts expect
local deferred = {}
local function defer(callback, argument)
    if callback then
        insert(deferred, { callback, argument })
        host("defer")
    end
end

function events.deferred()
    local call = remove(deferred, 1)
    call[1](call[2])
end

local function call_all(handlers, ...)
    for _, handler in ipairs(handlers) do
        handler(...)
    end
end

---- confinement ----

dofile, loadfile = nil, nil

-- Binary chunks are not verified by Lua and could corrupt memory
function _G.load(text, name, _, ...)
    return load(text, name, "t", ...)
end

-- Finalizers run outside the instruction limit, so none is ever registered
function _G.setmetatable(object, metatable)
    local finalizer = type(metatable) == "table" and rawget(metatable, "__gc")
    if finalizer then
        rawset(metatable, "__gc", nil)
    end
    setmetatable(object, metatable)
    if finalizer then
        rawset(metatable, "__gc", finalizer)
    end
    return object
end

os = { exit = function() host("exit") end }

package = { loaded = {}, preload = {} }
local modules = package
function require(name)
    if modules.loaded[name] == nil then
        local open = modules.preload[name]
        if not open then
            error("module '" .. tostring(name) .. "' not found", 2)
        end
        local module = open(name)
        modules.loaded[name] = module == nil and true or module
    end
    return modules.loaded[name]
end

---- raat ----

raat = {}

raat.log = {}
for _, level in ipairs { "trace", "debug", "info", "warning", "error", "critical" } do
    raat.log[level] = function(...)
        local words = { ... }
        for i = 1, select("#", ...) do
            words[i] = tostring(words[i])
        end
        host("log", level, concat(words, " "))
    end
end
print = raat.log.debug

do
    local id, system, sysname, nodename, release, version, machine = host("identity")
    raat.info = { unique_id = id }
    raat.platform = {
        os = system,
        uname = { sysname = sysname, nodename = nodename, release = release, version = version, machine = machine }
    }
end

raat.session = {
    message_handlers = {},
    shutdown_handlers = {},
    send_message = function(kind, body) host("send_message", kind, body) end,
    set_client_type = function(name) host("log", "info", "Client type " .. tostring(name)) end
}
local session = raat.session

function events.message(kind, body)
    call_all(session.message_handlers, kind, body)
end

function events.shutdown()
    for _, handler in ipairs(session.shutdown_handlers) do
        local success, message = pcall(handler)
        if not success then
            host("log", "warning", "Shutdown handler: " .. tostring(message))
        end
    end
end

raat.transport = { is_supported = false }
raat.source_selection = { is_supported = false }
raat.app_channel = { is_supported = false }

---- raat.output ----

local setups = {}

local output = {
    is_supported = true,
    is_get_output_delay_supported = true,
    is_refresh_supported_formats_supported = true,
    message_handlers = {}
}
raat.output = output

function output.refresh_supported_formats()
    local formats = {}
    for i = 1, host("format_count") do
        local sample_type, rate, bits, channels = host("format", i)
        formats[i] = { sample_type = sample_type, sample_rate = rate, bits_per_sample = bits, channels = channels }
    end
    output.supported_formats = formats
end
output.refresh_supported_formats()

function output.setup(format, callbacks)
    local token = host("output_setup", format.sample_type, format.sample_subtype, format.sample_rate,
        format.bits_per_sample, format.channels)
    setups[token] = callbacks
end

function events.setup(token, failure, message)
    local callbacks = setups[token]
    if not callbacks then
        return
    end
    if failure then
        setups[token] = nil
        callbacks.on_setup(false, failure)
    else
        call_all(output.message_handlers, message)
        callbacks.on_setup(true, token)
    end
end

function events.lost(token)
    local callbacks = setups[token]
    setups[token] = nil
    if callbacks then
        callbacks.on_output_lost(nil)
    end
end

function output.teardown(token)
    setups[token] = nil
    host("output_teardown", token)
end

function output.start(token, time, sample, stream)
    host("output_start", token, time, sample, stream.id)
end

function output.stop(token) host("output_stop", token) end
function output.get_local_time(token) return (host("output_time", token)) end
function output.get_output_delay(token) return (host("output_delay", token)) end

-- The clock of the other players of a group; a player alone keeps its own
function output.set_remote_time() end

---- raat.volume ----

local volume = { is_supported = false }
raat.volume = volume

local function read_volume(state)
    state.value, state.mute = host("volume")
    return state.value ~= nil
end

local volume_state = { type = "number", min = 0, max = 100, step = 1 }
if read_volume(volume_state) then
    volume.is_supported = true
    volume.is_double_volume_supported = false
    volume.state = volume_state
    volume.state_change_handlers = {}
    function volume.set_volume(value) host("set_volume", value) end
    function volume.set_mute(muted) host("set_mute", muted) end
    function events.volume()
        read_volume(volume_state)
        call_all(volume.state_change_handlers, volume_state)
    end
end

---- buffer, stream, codec ----

package.loaded.buffer = buffer
_G.buffer = buffer

local Stream = {}
Stream.__index = Stream
local live_streams = setmetatable({}, { __mode = "v" })
local stream_ids = {}

stream = { has_write_chmap = true }

function stream.new(format, capacity)
    -- Lua does not see the size of the samples, so it would keep the streams of past tracks for long
    collectgarbage()
    for id in pairs(stream_ids) do
        if not live_streams[id] then
            stream_ids[id] = nil
            host("stream_free", id)
        end
    end
    local id = host("stream_new", format.sample_type, format.sample_rate, format.bits_per_sample, format.channels,
        capacity)
    local self = setmetatable({ id = id }, Stream)
    live_streams[id] = self
    stream_ids[id] = true
    return self
end

-- The gain and the peak describe the track, they are not applied to the samples
function Stream:write(sample, _, _, data, count)
    host("stream_write", self.id, sample, data, count, -1)
end

function Stream:write_chmap(sample, _, _, data, count, channels)
    host("stream_write", self.id, sample, data, count, channels)
end

function Stream:clear() host("stream_clear", self.id) end

function Stream:get_stats(stats)
    stats = stats or {}
    stats.samples_dropped = host("stream_dropped", self.id)
    return stats
end

package.loaded.stream = stream

codec = { new = function(name) error("codec '" .. tostring(name) .. "' is not supported", 2) end }
package.loaded.codec = codec

---- luv: the sockets and timers the scripts use, which find it as the global uv ----

local handles = {}
local Handle = {}
Handle.__index = Handle

local function new_handle(kind)
    return function()
        local self = setmetatable({ id = host("handle_new", kind) }, Handle)
        handles[self.id] = self
        return self
    end
end

local function address(ip, port)
    return { ip = ip, port = port, family = "inet" }
end

function Handle:close(callback)
    handles[self.id] = nil
    host("handle_close", self.id)
    defer(callback)
end

function Handle:bind(ip, port) return host("handle_bind", self.id, ip, port) end

function Handle:listen(backlog, callback)
    self.on_connection = callback
    return host("tcp_listen", self.id, backlog)
end

function Handle:accept(client) return host("tcp_accept", self.id, client.id) end

function Handle:read_start(callback)
    self.on_read = callback
    return host("tcp_read", self.id)
end

function Handle:send(data, ip, port, callback)
    local result, message, name = host("udp_send", self.id, data, ip, port)
    defer(callback, message)
    return result, message, name
end

function Handle:start(timeout, period, callback)
    self.on_timer = callback
    return host("timer_start", self.id, timeout, period)
end

function Handle:stop() return host("timer_stop", self.id) end

local function getsockname(handle) return address(host("handle_address", handle.id)) end

uv = {
    new_tcp = new_handle("tcp"),
    new_udp = new_handle("udp"),
    new_timer = new_handle("timer"),
    tcp_getsockname = getsockname,
    udp_getsockname = getsockname,
    udp_send = Handle.send,
    udp_recv_start = function(handle, callback)
        handle.on_datagram = callback
        return host("udp_receive", handle.id, true)
    end,
    udp_recv_stop = function(handle) return host("udp_receive", handle.id, false) end
}
package.loaded.luv = uv

function events.connection(id)
    if handles[id] then
        handles[id].on_connection(nil)
    end
end

function events.read(id, data)
    if handles[id] then
        handles[id].on_read(nil, data)
    end
end

function events.datagram(id, data, ip, port)
    if handles[id] then
        handles[id].on_datagram(nil, data, address(ip, port), {})
    end
end

function events.timer(id)
    if handles[id] then
        handles[id].on_timer()
    end
end

---- the Core's scripts ----

function events.script(text, name, module)
    local script, message = load(text, "=" .. name, "t")
    if not script then
        error(message, 0)
    end
    if module then
        modules.preload[module] = script
    else
        script()
    end
end

return function(event, ...)
    events[event](...)
end
