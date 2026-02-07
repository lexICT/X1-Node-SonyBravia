using System;
﻿using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        /// <summary>
        /// Get the current audio output settings
        /// </summary>
        /// <param name="target">string: target name, default="outputTerminal"</param>
        /// <returns>string: "speaker", "speaker_hdmi", "hdmi", "audiosystem"</returns>
        public string GetSoundSettings(string target = "outputTerminal")
        {
            var response = PostRequest("audio", new
            {
                method = "getSoundSettings",
                version = "1.1",
                id = GetNextRequestId(),
                @params = target != null ? new[] { new { target } } : new object[] { }
            });
            return response.First.First.Value<string>("currentValue");
        }

        /// <summary>
        /// Get the current speaker settings
        /// </summary>
        /// <param name="target">string: target name, default="tvPosition", "subwooferLevel", "subwooferFreq", "subwooferPhase", "subwooferPower"</param>
        /// <returns>string: "tvPosition", "subwooferLevel", "subwooferFreq", "subwooferPhase", "subwooferPower"</returns>
        public string GetSpeakerSettings(string target = "tvPosition")
        {
            var response = PostRequest("audio", new
            {
                method = "getSpeakerSettings",
                version = "1.0",
                id = GetNextRequestId(),
                @params = target != null ? new[] { new { target } } : new object[] { }
            });
            return response.First.First.Value<string>("currentValue");
        }

        /// <summary>
        /// Get volume information for speaker & headphone
        /// </summary>
        /// <returns>object[]: { target, volume, mute, maxVolume, minVolume }</returns>
        public JToken GetVolumeInformation()
        {
            var response = PostRequest("audio", new
            {
                method = "getVolumeInformation",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });

            return response.First.First;
        }

        /// <summary>
        /// Set audio mute status
        /// </summary>
        /// <param name="status"></param>
        /// <returns>bool: success</returns>
        public bool SetAudioMute(bool status)
        {
            var response = PostRequest("audio", new
            {
                method = "setAudioMute",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { status } }
            });
            return true;
        }

        /// <summary>
        /// Set audio volume of target
        /// </summary>
        /// <param name="volume">string: volume of target (0-100) or relative (e.g. +10 or -5)</param>
        /// <param name="target">string: default="speaker", "headphone", "" for both</param>
        /// <returns>bool: success</returns>
        public bool SetAudioVolume(string volume, string target = "speaker")
        {
            var response = PostRequest("audio", new
            {
                method = "setAudioVolume",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { target, volume } }
            });
            return true;
        }

        /// <summary>
        /// Set audio volume of target
        /// </summary>
        /// <param name="volume">int: volume of target (0-100)</param>
        /// <param name="target">string: default="speaker", "headphone", "" for both</param>
        /// <returns>bool: success</returns>
        public bool SetAudioVolume(int volume, string target = "speaker")
        {
            if (volume < 0 || volume > 100) return false;
            return SetAudioVolume(volume.ToString(), target);
        }

        /// <summary>
        /// Set audio volume of target
        /// </summary>
        /// <param name="volume">string: volume of target (0-100) or relative (e.g. +10 or -5)</param>
        /// <param name="ui">bool: show volume change on TV's user interface</param>
        /// <param name="target">string: default="speaker", "headphone", "" for both</param>
        /// <returns>bool: success</returns>
        public bool SetAudioVolume(string volume, bool ui, string target = "speaker")
        {
            var response = PostRequest("audio", new
            {
                method = "setAudioVolume",
                version = "1.2",
                id = GetNextRequestId(),
                @params = new[] { new { target, ui, volume } }
            });
            return true;
        }

        /// <summary>
        /// Set audio volume of target
        /// </summary>
        /// <param name="volume">int: volume of target (0-100)</param>
        /// <param name="ui">bool: show volume change on TV's user interface</param>
        /// <param name="target">string: default="speaker", "headphone", "" for both</param>
        /// <returns>bool: success</returns>
        public bool SetAudioVolume(int volume, bool ui, string target = "speaker")
        {
            if (volume < 0 || volume > 100) return false;
            return SetAudioVolume(volume.ToString(), ui, target);
        }

        /// <summary>
        /// Set the current audio output settings
        /// </summary>
        /// <param name="settings">object[], eg. [{ "value": "speaker", "target": "outputTerminal" }]</param>
        /// <returns>bool: success</returns>
        public bool SetSoundSettings(object settings)
        {
            var response = PostRequest("audio", new
            {
                method = "setSoundSettings",
                version = "1.1",
                id = GetNextRequestId(),
                @params = new[] { new { settings } }
            });
            return true;
        }

        /// <summary>
        /// Set the current audio output settings
        /// </summary>
        /// <param name="value">string: audio output, default="speaker", "speaker_hdmi", "hdmi", "audiosystem"</param>
        /// <param name="target">string: target name, default="outputTerminal"</param>
        /// <returns>bool: success</returns>
        public bool SetSoundSettings(string value = "speaker", string target = "outputTerminal")
        {
            var response = PostRequest("audio", new
            {
                method = "setSoundSettings",
                version = "1.1",
                id = GetNextRequestId(),
                @params = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        {
                            "settings",
                            new List<object>
                            {
                                new Dictionary<string, string>
                                {
                                    { "value", value },
                                    { "target", target }
                                }
                            }
                        }
                    }
                }
            });
            return true;
        }

        /// <summary>
        /// Set the current speaker settings
        /// </summary>
        /// <param name="settings">object[], eg. {[ { "target": "tvPositon", "value": "wallMount" } ]}</param>
        /// <returns>bool: success</returns>
        public bool SetSpeakerSettings(object settings)
        {
            var response = PostRequest("audio", new
            {
                method = "setSpeakerSettings",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { settings } }
            });
            return true;
        }

        /// <summary>
        /// Set the current speaker settings
        /// </summary>
        /// <param name="value">string: depends on target (eg. "wallMount")</param>
        /// <param name="target">string: target name, default="tvPosition", "subwooferLevel", "subwooferFreq", "subwooferPhase", "subwooferPower"</param>
        /// <returns>bool: success</returns>
        public bool SetSpeakerSettings(string value, string target = "tvPosition")
        {
            var response = PostRequest("audio", new
            {
                method = "setSpeakerSettings",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        {
                            "settings",
                            new List<object>
                            {
                                new Dictionary<string, string>
                                {
                                    { "value", value },
                                    { "target", target }
                                }
                            }
                        }
                    }
                }
            });
            return true;
        }
    }
}