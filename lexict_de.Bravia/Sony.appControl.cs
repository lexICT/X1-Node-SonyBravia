using System;
﻿using Newtonsoft.Json.Linq;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        /// <summary>
        /// Provides the list of applications that can be launched by setActiveApp 
        /// </summary>
        /// <returns>objext[]: { title, uri, icon }</returns>
        public JArray GetApplicationList()
        {
            var response = PostRequest("appControl", new
            {
                method = "getApplicationList",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Provides the status (on/off) of the application itself or the accompanying status related to a specific application.
        /// </summary>
        /// <returns>object[]: { name, status }</returns>
        public JArray GetApplicationStatusList()
        {
            var response = PostRequest("appControl", new
            {
                method = "getApplicationStatusList",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Gets the text from the current software keyboard
        /// </summary>
        /// <param name="encKey">optional private key of the TV</param>
        /// <returns>string: UTF8-encoded text of curent software keyboard</returns>
        public string GetTextForm(string encKey = null)
        {
            var response = PostRequest("appControl", new
            {
                method = "getTextForm",
                version = encKey != null ? "1.1" : "1.0",
                id = GetNextRequestId(),
                @params = encKey != null ? new object[] { new { encKey } } : new object[] { }
            });

            return response.First.Value<string>("text");
        }

        /// <summary>
        /// Sets the active application
        /// </summary>
        /// <param name="uri">"localapp://webappruntime?url=target_url"
        /// <returns>bool: success</returns>
        public bool SetActiveApp(string uri)
        {
            var response = PostRequest("appControl", new
            {
                method = "setActiveApp",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { uri } }
            });
            return true;
        }

        /// <summary>
        /// Sets the active application to a web app
        /// </summary>
        /// <param name="url">Uri: URL of website, eg. https://www.heise.de</param>
        /// <returns>bool: success</returns>
        public bool SetActiveAppUrl(Uri url)
        {
            return SetActiveApp("localapp://webappruntime?url={url}");
        }

        /// <summary>
        /// Sets the active application to a manifest of an application
        /// </summary>
        /// <param name="url">URL of an application manifest, eg. file:///...</param>
        /// <returns>bool: success</returns>
        public bool SetActiveAppManifest(Uri url)
        {
            return SetActiveApp("localapp://webappruntime?url={url}");
        }

        /// <summary>
        /// Sets the active application to an application by ID
        /// </summary>
        /// <param name="id">id of the application in the USB storage as in localapp://webappruntime?auid={id}</param>
        /// <returns>bool: success</returns>
        public bool SetActiveAppUrl(string id)
        {
            return SetActiveApp("localapp://webappruntime?auid={id}");
        }

        /// <summary>
        /// Set the text of the software keyboard
        /// </summary>
        /// <param name="text">UTF8-encoded text to set the software keyboard to</param>
        /// <param name="encKey">optional private key of the TV</param>
        /// <returns>bool: success</returns>
        public bool SetTextForm(string text, string encKey = null)
        {
            var response = PostRequest("appControl", new
            {
                method = "setTextForm",
                version = encKey != null ? "1.1" : "1.0",
                id = GetNextRequestId(),
                @params = encKey != null ? new object[] { new { text, encKey } } : new object[] { new { text } }
            });
            return true;
        }

        /// <summary>
        /// Terminate all applications
        /// </summary>
        /// <returns>bool: success</returns>
        public bool TerminateApps()
        {
            var response = PostRequest("appControl", new
            {
                method = "terminateApps",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });

            return true;
        }

        /// <summary>
        /// Provides functions to retrieve the status of WebAppRuntime and to retrieve the URL of the current webpage to open on WebApp
        /// </summary>
        /// <param name="uri"></param>
        /// <returns>object[]: { active, url }</returns>
        public JArray GetWebAppStatus(string uri)
        {
            var response = PostRequest("appControl", new
            {
                method = "getWebAppStatus",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { uri } }
            });
            return response;
        }
    }
}