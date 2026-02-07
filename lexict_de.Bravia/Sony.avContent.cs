using System;
﻿using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        /// <summary>
        /// Get the number of content items in the specified source.
        /// </summary>
        /// <param name="uri">source URI, eg. "extInput:hdmi"</param>
        /// <returns>int: number of inputs</returns>
        public int GetContentCount(string uri = null)
        {
            var response = PostRequest("avContent", new
            {
                method = "getContentCount",
                version = "1.1",
                id = GetNextRequestId(),
                @params = new object[] { new { source = uri } }
            });
            return response.Count;
        }

        /// <summary>
        /// Gets the list of content items from the specified URI.
        /// </summary>
        /// <param name="uri">string: URI of schemes, eg. "extInput:hdmi"</param>
        /// <param name="startIndex">start index of schemes to be retrieved from the list</param>
        /// <param name="count">number of schemes to be rerieved from the start index</param>
        /// <returns>object[]: array of { uri, title, index }</returns>
        public JArray GetContentList(string uri = null, int stIdx = 0, int cnt = 50)
        {
            var payload = new
            {
                method = "getContentList",
                version = "1.5",
                id = GetNextRequestId(),
                @params = new[] { new { stIdx, cnt, uri } }
            };
            // Debug.WriteLine(JsonConvert.SerializeObject(payload));
            var response = PostRequest("avContent", payload);
            return response;
        }

        /// <summary>
        /// Gets the list of schemes available the device can handle.
        /// </summary>
        /// <returns>object[]: array of schemes</returns>
        public JArray GetSchemeList()
        {
            var response = PostRequest("avContent", new
            {
                method = "getSchemeList",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Gets the list of sources for the specified scheme.
        /// </summary>
        /// <param name="scheme">string: default="extInput"</param>
        /// <returns>object[]: array of sources</returns>
        public JArray GetSourceList(string scheme = "extInput")
        {
            var response = PostRequest("avContent", new
            {
                method = "getSourceList",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { scheme } }
            });
            return response;
        }

        /// <summary>
        /// Get information on the current status of all external input sources of the device.
        /// </summary>
        /// <returns>object[]: array of { icon, connection, label, title, uri, status }</returns>
        public JArray GetCurrentExternalInputsStatus()
        {
            var response = PostRequest("avContent", new
            {
                method = "getCurrentExternalInputsStatus",
                version = "1.1",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Get information of the currently playing content or the currently selected input.
        /// </summary>
        /// <returns>object: { source, title, uri }</returns>
        public JToken GetPlayingContentInfo()
        {
            var response = PostRequest("avContent", new
            {
                method = "getPlayingContentInfo",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
            return response.First;
        }

        /// <summary>
        /// Play content from the specified URI.
        /// </summary>
        /// <param name="uri">source URI, eg. extInput:hdmi?port=1</param>
        /// <returns>bool: success</returns>
        public bool SetPlayContent(string uri)
        {
            var test = new
            {
                method = "setPlayContent",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { uri } }
            };
            var response = PostRequest("avContent", new
            {
                method = "setPlayContent",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { uri } }
            });
            return true;
        }

        /// <summary>
        /// Play content from the specified URI.
        /// </summary>
        /// <param name="hdmi">Select HDMI port for output</param>
        /// <returns>bool: success</returns>
        public bool SetHdmiInput(int hdmi)
        {
            return SetPlayContent("extInput:hdmi?port=" + hdmi.ToString());
        }
    }
}