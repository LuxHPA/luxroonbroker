-- SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
-- SPDX-License-Identifier: GPL-3.0-or-later

-- An endpoint script of ours that uses the functions the Core's scripts use. A message of type 1 is a command in
-- words; the answers are messages of type 2.

local words = require("words")

local clock, listener = uv.new_udp(), uv.new_tcp()
local token, current, pending, position, channels = nil, nil, "", 0, -1

local function say(...)
    local text = table.concat({ ... }, " ")
    local message = buffer.new(#text)
    message:set_string(0, text)
    raat.session.send_message(2, message)
end

-- RAATCLKQ and an id; the answer adds the time and the delay
clock:bind("0.0.0.0", 0)
uv.udp_recv_start(clock, function(err, data, from)
    local query = buffer.new(data)
    local answer = buffer.new(28)
    answer:set_string(0, "RAATCLKR")
    answer:set_int32_be(8, query:get_int32_be(8))
    answer:set_int64_be(12, raat.output.get_local_time(token))
    answer:set_int64_be(20, raat.output.get_output_delay(token))
    uv.udp_send(clock, answer, from.ip, from.port, function(failure) say("clock", tostring(failure)) end)
end)

-- Commands of one byte: 0 samples, 1 channels, 3 position
local function parse()
    while #pending > 0 do
        local input = buffer.new(pending)
        local command = input:get_uint8(0)
        local size = command == 1 and 5 or 9
        if #pending < size then
            return
        end
        if command == 0 then
            local count, length = input:get_int32_be(1), input:get_int32_be(5)
            if #pending < size + length then
                return
            end
            local data = buffer.new(length)
            data:set_string(0, pending, size, length)
            current:write_chmap(position, 0.0, 0.0, data, count, channels)
            position = position + count
            size = size + length
        elseif command == 1 then
            channels = input:get_int32_be(1)
        else
            position = input:get_int64_be(1)
        end
        pending = pending:sub(size + 1)
    end
end

listener:bind("0.0.0.0", 0)
listener:listen(10, function()
    local connection = uv.new_tcp()
    listener:accept(connection)
    pending = ""
    connection:read_start(function(err, data)
        if data then
            pending = pending .. data
            parse()
        else
            connection:close(function() say("closed") end)
        end
    end)
end)

local commands = {}

function commands.info()
    local format = raat.output.supported_formats[1]
    say("info", raat.info.unique_id, format.sample_type, format.sample_rate, format.bits_per_sample, format.channels,
        tostring(raat.volume.is_supported))
end

function commands.setup(sample_type, rate, bits, count, capacity)
    local format = {
        sample_type = sample_type, sample_subtype = "none", sample_rate = tonumber(rate),
        bits_per_sample = tonumber(bits), channels = tonumber(count)
    }
    raat.output.setup(format, {
        on_setup = function(success, result)
            if success then
                token = result
                -- As the Core does: two of the largest streams exceed the memory of a session
                current = nil
                current = stream.new(format, tonumber(capacity or 1000))
                say("ready", uv.udp_getsockname(clock).port, uv.tcp_getsockname(listener).port)
            else
                say("failed", result)
            end
        end,
        on_output_lost = function() say("lost") end
    })
end

-- Nanoseconds ahead: 1 ms unless given
function commands.start(sample, ahead)
    raat.output.start(token, raat.output.get_local_time(token) + tonumber(ahead or 1e6), tonumber(sample), current)
    say("started")
end

function commands.stop()
    raat.output.stop(token)
    say("stopped", current:get_stats({}).samples_dropped)
end

function commands.delay() say("delay", raat.output.get_output_delay(token)) end

function commands.mute(value) raat.volume.set_mute(value == "true") end

function commands.volume(value) raat.volume.set_volume(tonumber(value)) end

function commands.tick()
    local timer, count = uv.new_timer(), 0
    timer:start(1, 1, function()
        count = count + 1
        if count == 3 then
            timer:stop()
            timer:close()
            say("tick", count)
        end
    end)
end

table.insert(raat.session.message_handlers, function(kind, body)
    local arguments = words.split(body)
    commands[table.remove(arguments, 1)](table.unpack(arguments))
end)
table.insert(raat.output.message_handlers, function(message) say("path", message) end)
if raat.volume.is_supported then
    table.insert(raat.volume.state_change_handlers, function() say("volume", raat.volume.state.value) end)
end
