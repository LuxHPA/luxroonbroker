// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

internal sealed partial class TestCore
{
    /// <summary>
    /// The device 10 with its settings and the common configuration 60, as the installed Core serves them: a Squeezebox,
    /// or a device of a RAAT endpoint, which has no settings of its own
    /// </summary>
    /// <param name="mac">The MAC address of the device, as the Core writes it</param>
    /// <param name="enabled">Whether the device starts enabled</param>
    /// <param name="supportsDop">Whether the device offers DoP among its DSD strategies</param>
    /// <param name="raat">Whether the device is one of a RAAT endpoint</param>
    internal sealed class DeviceConfigurationFixture(string mac, bool enabled, bool supportsDop, bool raat)
    {
        #region Internal methods

        /// <summary>
        /// The definitions and the objects of the device, its common configuration and its external volume control
        /// </summary>
        /// <returns>The frames that replace the device of the initial state</returns>
        internal Frame[] InitialFrames()
        {
            Frame[] common =
            [
                Define(20, "AudioDeviceCommonConfig"),
                Define(22, "ExternalVolumeControl"),
                this.DeviceFrame() with { Header = 3 },
                Push(60, 20, new WireWriter().Int32(0)) with { Header = 3 },
                Push(70, 22, new WireWriter().Int32(0)) with { Header = 3 },
            ];
            if (raat)
            {
                return
                [
                    .. common,
                    Define(23, "DataList<Sooloos.Broker.Api.RaatServer>"),
                    Define(24, "RaatServer", new MemberDefinition("MachineId", 3), new MemberDefinition("Devices", 23)),
                    Define(25, "DataList<Sooloos.Broker.Api.RaatServerAudioDevice>"),
                    Define(26, "RaatServerAudioDevice", new MemberDefinition("LocalUniqueId", 20), new MemberDefinition("IsEnabled", 2),
                        new MemberDefinition("Endpoint", 23), new MemberDefinition("Name", 20), new MemberDefinition("CommonConfig", 23)),
                    Push(6, 2, new WireWriter().Int32(1).UInt64(7).Int32(2).UInt64(8).Int32(3).UInt64(9).Int32(4).UInt64(80).Int32(0)) with { Header = 3 },
                    Push(7, 3, new WireWriter().Int32(1).UInt64(11)) with { Header = 3 },
                    Push(80, 23, new WireWriter().Int32(1).UInt64(81)) with { Header = 3 },
                    Push(81, 24, new WireWriter().Int32(1).Guid(RaatKey.MachineId).Int32(2).UInt64(82).Int32(0)) with { Header = 3 },
                    Push(82, 25, new WireWriter().Int32(1).UInt64(10)) with { Header = 3 },
                ];
            }
            return
            [
                .. common,
                Define(4, "SqueezeboxAudioDevice", new MemberDefinition("MacAddress", 20), new MemberDefinition("IsEnabled", 2),
                    new MemberDefinition("Endpoint", 23), new MemberDefinition("Name", 20), new MemberDefinition("MaxSampleRate", 0),
                    new MemberDefinition("SupportsDsdStrategy", 2), new MemberDefinition("SupportedDsdStrategies", 24),
                    new MemberDefinition("DsdStrategy", 9), new MemberDefinition("SupportsMaxSampleRateMultiplier", 2),
                    new MemberDefinition("MaxSampleRateMultiplier", 10), new MemberDefinition("SupportsDisableVolume", 2),
                    new MemberDefinition("DisableVolume", 2), new MemberDefinition("SupportsResyncDelay", 2),
                    new MemberDefinition("ResyncDelay", 5), new MemberDefinition("SupportsUseFlacCompression", 2),
                    new MemberDefinition("UseFlacCompression", 2), new MemberDefinition("CommonConfig", 23)),
            ];
        }

        /// <summary>
        /// Answers a call on the device or on its common configuration, and pushes the device again after a change
        /// </summary>
        /// <param name="core">The fixture that received the call</param>
        /// <param name="target">The id of the target object</param>
        /// <param name="signature">The signature of the method</param>
        /// <param name="arguments">The encoded arguments</param>
        /// <param name="requestId">The request id, when the call expects a reply</param>
        /// <returns>Whether the call was on the device or on its configuration</returns>
        internal async Task<bool> HandleAsync(TestCore core, ulong target, string signature, byte[] arguments, uint? requestId)
        {
            if (target == 60 && signature.Contains("::GetConfigInfo("))
            {
                await this.AnswerConfigInfoAsync(core, requestId);
                return true;
            }
            if (target == 60 && signature.Contains("::EditConfig("))
            {
                await this.ApplyConfigEditAsync(core, arguments, requestId);
                return true;
            }
            if (target == 30 && signature.Contains("::SetName("))
            {
                WireReader name = new WireReader(arguments);
                this.EndpointName = name.String();
                name.Finish();
                Assert.Null(requestId);
                await core.SendAsync(this.EndpointFrame());
                await core.SendAsync(new Frame(6, null, []));
                return true;
            }
            if (target != 10)
                return false;
            WireReader reader = new WireReader(arguments);
            if (signature.Contains("::SetDsdStrategy("))
            {
                int strategy = reader.Int32();
                if (!this.IgnoreDsdWrites)
                    this.DsdStrategy = strategy;
                this.DsdWriteReceived.TrySetResult();
            }
            else if (signature.Contains("::SetMaxSampleRateMultiplier("))
            {
                if (reader.Boolean())
                    this.Multiplier = reader.Int32();
                else
                    this.Multiplier = null;
            }
            else if (signature.Contains("::SetDisableVolume("))
                this.DisableVolume = reader.Boolean();
            else if (signature.Contains("::SetResyncDelay("))
                this.ResyncDelay = reader.Double();
            else if (signature.Contains("::SetUseFlacCompression("))
                this.Flac = reader.Boolean();
            else if (signature.Contains("::Enable("))
            {
                // The defaults of the device come before the enable, those of its common configuration after it; the
                // defaults the Core does not offer keep the values the fixture starts with
                int expectedStrategy = supportsDop ? 2 : 0;
                this.DefaultsVerifiedAtEnable = raat || this.DsdStrategy == expectedStrategy && this.Multiplier == 4 && !this.DisableVolume
                    && this.ResyncDelay == 0d && !this.Flac;
                Assert.True(this.DefaultsVerifiedAtEnable);
                this.Enabled = true;
            }
            else
                return false;
            reader.Finish();
            Assert.Null(requestId);
            await core.SendAsync(this.DeviceFrame());
            if (this.Enabled)
                await core.SendAsync(this.EndpointFrame());
            await core.SendAsync(new Frame(6, null, []));
            return true;
        }

        #endregion

        #region Private methods

        /// <summary>
        /// The endpoint of the enabled device, which names its device, with the name of the endpoint when it has one
        /// </summary>
        /// <returns>The UPDATEOBJ frame of the endpoint</returns>
        private Frame EndpointFrame()
        {
            WireWriter writer = new WireWriter().Int32(1).ByteArray([20]).Int32(2).UInt64(30);
            if (this.EndpointName != null)
                writer.Int32(3).String(this.EndpointName);
            return Push(20, 5, writer.Int32(4).UInt64(10).Int32(0));
        }

        /// <summary>
        /// The device with its current settings; the settings at their .NET default are omitted, as the Core omits them
        /// </summary>
        /// <returns>The UPDATEOBJ frame of the device</returns>
        private Frame DeviceFrame()
        {
            WireWriter writer = new WireWriter().Int32(1).String(raat ? RaatKey.DeviceId.ToString() : mac);
            if (this.Enabled)
                writer.Int32(2).Boolean(true).Int32(3).UInt64(20);
            if (raat)
                return Push(10, 26, writer.Int32(4).String("aa").Int32(5).UInt64(60).Int32(0));
            byte[] strategies;
            if (supportsDop)
                strategies = new byte[] { 3, 0, 2, 1 };
            else
                strategies = new byte[] { 1, 0 };
            writer.Int32(4).String("aa").Int32(5).Int32(768000).Int32(6).Boolean(true).Int32(7).ByteArray(strategies);
            if (this.DsdStrategy != 0)
                writer.Int32(8).Int32(this.DsdStrategy);
            writer.Int32(9).Boolean(true);
            if (this.Multiplier.HasValue)
                writer.Int32(10).Boolean(true).Int32(this.Multiplier.Value);
            writer.Int32(11).Boolean(true);
            if (this.DisableVolume)
                writer.Int32(12).Boolean(true);
            writer.Int32(13).Boolean(true);
            if (this.ResyncDelay != 0)
                writer.Int32(14).Double(this.ResyncDelay);
            writer.Int32(15).Boolean(true);
            if (this.Flac)
                writer.Int32(16).Boolean(true);
            return Push(10, 4, writer.Int32(17).UInt64(60).Int32(0));
        }

        /// <summary>
        /// Answers GetConfigInfo with the common settings by value, then defines their type and flushes
        /// </summary>
        /// <param name="core">The fixture that received the call</param>
        /// <param name="requestId">The request id of the call</param>
        private async Task AnswerConfigInfoAsync(TestCore core, uint? requestId)
        {
            WireWriter fields = new WireWriter().Int32(1).Boolean(true);
            if (this.ExternalVolume)
                fields.Int32(2).UInt64(70);
            fields.Int32(3).Boolean(true);
            if (this.OffersMixing && this.Enabled)
                fields.Int32(4).Bytes(StringList("none", "downmix_only")).Int32(5).String(this.Mixing);
            fields.Int32(6).Boolean(true).Int32(7).String(this.Mqa)
                .Int32(8).Bytes(StringList("none", "core_decoder_and_renderer", "core_decoder", "renderer")).Int32(9).Boolean(true);
            if (this.MqaDecoder)
                fields.Int32(10).Boolean(true);
            byte[] body = fields.Int32(0).ToArray();
            // The by-value response goes before its DEFTYPE and FLUSH
            await core.SendAsync(new Frame(0xc0, requestId, new WireWriter().String("Success")
                .UInt64(1).UInt32(21).Int32(body.Length).Bytes(body).ToArray()));
            await core.SendAsync(Define(21, "AudioDeviceCommonConfigInfo", new MemberDefinition("SupportsExternalVolumeControl", 2),
                new MemberDefinition("ExternalVolumeControl", 23), new MemberDefinition("SupportsOutputMixing", 2),
                new MemberDefinition("SupportedOutputMixing", 24), new MemberDefinition("OutputMixing", 20),
                new MemberDefinition("SupportsMQACapabilities", 2), new MemberDefinition("MQACapabilities", 20),
                new MemberDefinition("SupportedMQACapabilities", 24), new MemberDefinition("SupportsEnableMQACoreDecoder", 2),
                new MemberDefinition("EnableMQACoreDecoder", 2)));
            await core.SendAsync(new Frame(6, null, []));
        }

        /// <summary>
        /// Applies an EditConfig of the common settings and answers it
        /// </summary>
        /// <param name="core">The fixture that received the call</param>
        /// <param name="arguments">The encoded edit</param>
        /// <param name="requestId">The request id of the call</param>
        private async Task ApplyConfigEditAsync(TestCore core, byte[] arguments, uint? requestId)
        {
            // The installed Core answers the edit of the configuration only of an enabled device
            Assert.True(this.Enabled);
            WireReader outer = new WireReader(arguments);
            Assert.Equal(1ul, outer.UInt64());
            uint typeId = outer.UInt32();
            WireReader fields = new WireReader(outer.Bytes(outer.Int32()));
            outer.Finish();
            TypeDefinition definition = core._clientSchemas.Types[typeId];
            Assert.Equal("Sooloos.Broker.Api.AudioDeviceCommonConfigEdit", definition.Name);
            uint index;
            while ((index = fields.UInt32()) != 0)
            {
                TypeMember member = definition.Members[index - 1];
                string[] parts = member.Name.Split("::");
                string name = parts[parts.Length - 1];
                object? value = core._clientSchemas.ReadValue(ref fields, member.Type);
                this.EditedCommonFields.Add(name);
                switch (name)
                {
                    case "ClearExternalVolumeControl":
                        if ((bool)value!)
                            this.ExternalVolume = false;
                        break;
                    case "OutputMixing":
                        this.Mixing = (string)value!;
                        break;
                    case "MQACapabilities":
                        this.Mqa = (string)value!;
                        break;
                    case "EnableMQACoreDecoder":
                        this.MqaDecoder = (bool)value!;
                        break;
                    default:
                        throw new InvalidDataException("An unrequested common setting was edited");
                }
            }
            fields.Finish();
            await core.SendAsync(new Frame(0xc0, requestId, new WireWriter().String("Success").ToArray()));
        }

        /// <summary>
        /// A list of strings as the Core sends an IList&lt;string&gt; member: length-prefixed, counted, then one string per element
        /// </summary>
        /// <param name="values">The strings</param>
        /// <returns>The encoded member</returns>
        private static byte[] StringList(params string[] values)
        {
            WireWriter contents = new WireWriter().Int32(values.Length);
            foreach (string value in values)
                contents.String(value);
            byte[] body = contents.ToArray();
            return new WireWriter().Int32(body.Length).Bytes(body).ToArray();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Whether the device is enabled
        /// </summary>
        internal bool Enabled { get; private set; } = enabled;

        /// <summary>
        /// The name of the endpoint of the device, which the Core keeps across a disable; <see langword="null"/> for a
        /// device never named
        /// </summary>
        internal string? EndpointName { get; set; }

        /// <summary>
        /// The DSD strategy of the device
        /// </summary>
        internal int DsdStrategy { get; private set; }

        /// <summary>
        /// The maximum sample rate multiplier of the device
        /// </summary>
        internal int? Multiplier { get; private set; } = 1;

        /// <summary>
        /// Whether the volume of the device is disabled
        /// </summary>
        internal bool DisableVolume { get; private set; } = true;

        /// <summary>
        /// The resync delay of the device, in seconds
        /// </summary>
        internal double ResyncDelay { get; private set; } = 0.25;

        /// <summary>
        /// Whether the device uses FLAC compression
        /// </summary>
        internal bool Flac { get; private set; } = true;

        /// <summary>
        /// The MQA capabilities of the common configuration
        /// </summary>
        internal string Mqa { get; private set; } = "renderer";

        /// <summary>
        /// Whether the common configuration enables the MQA Core decoder
        /// </summary>
        internal bool MqaDecoder { get; private set; } = true;

        /// <summary>
        /// The output mixing of the common configuration
        /// </summary>
        internal string Mixing { get; private set; } = "none";

        /// <summary>
        /// Whether the common configuration has an external volume control
        /// </summary>
        internal bool ExternalVolume { get; private set; } = true;

        /// <summary>
        /// Whether the device settings held their defaults when the enable arrived
        /// </summary>
        internal bool DefaultsVerifiedAtEnable { get; private set; }

        /// <summary>
        /// Whether the Core offers the output mixing choices of an enabled device; without them it sends neither the
        /// choices nor the setting, as the installed Core does for any disabled device
        /// </summary>
        internal bool OffersMixing { get; set; } = true;

        /// <summary>
        /// Whether the device keeps its DSD strategy when one is set
        /// </summary>
        internal bool IgnoreDsdWrites { get; set; }

        /// <summary>
        /// Completes when the first write of the DSD strategy arrives
        /// </summary>
        internal TaskCompletionSource DsdWriteReceived { get; } = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        /// <summary>
        /// The names of the common settings the edits changed
        /// </summary>
        internal HashSet<string> EditedCommonFields { get; } = new HashSet<string>();

        #endregion
    }
}
