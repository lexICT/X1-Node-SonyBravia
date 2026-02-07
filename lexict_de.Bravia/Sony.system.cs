using System;
using Newtonsoft.Json.Linq;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        /// <summary>
        /// Sets the power status of the TV
        /// </summary>
        /// <param name="status">true to power on, false to power off</param>
        /// <returns>true if successful</returns>
        public bool SetPowerStatus(bool status)
        {
            PostRequest("system", new
            {
                method = "setPowerStatus",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { status } }
            });

            return true;
        }

        /// <summary>
        /// Gets the current power status of the TV
        /// </summary>
        /// <returns>true if TV is on, false if off</returns>
        public bool GetPowerStatus()
        {
            var response = PostRequest("system", new
            {
                method = "getPowerStatus",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });

            if (response == null || response.Count == 0)
                throw new BraviaControlException("Invalid response: empty result");

            var statusToken = response[0]["status"];
            if (statusToken == null)
                throw new BraviaControlException("Invalid response: missing 'status' field");

            return statusToken.Value<string>() == "active";
        }

        /// <summary>
        /// Gets system information from the TV
        /// </summary>
        /// <returns>JSON array containing system information</returns>
        public JArray GetSystemInformation()
        {
            return PostRequest("system", new
            {
                method = "getSystemInformation",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
        }

        /// <summary>
        /// Reboots the TV
        /// </summary>
        /// <returns>true if successful</returns>
        public bool RequestReboot()
        {
            PostRequest("system", new
            {
                method = "requestReboot",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });

            return true;
        }

        /// <summary>
        /// Gets the current time from the TV
        /// </summary>
        /// <returns>JSON array containing dateTime, timeZoneOffsetMinute, dstOffsetMinute</returns>
        public JArray GetCurrentTime()
        {
            return PostRequest("system", new
            {
                method = "getCurrentTime",
                version = "1.1",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
        }

        /// <summary>
        /// Gets REST API interface information
        /// </summary>
        /// <returns>JSON array containing modelName, serverName, interfaceVersion, productName, productCategory</returns>
        public JArray GetInterfaceInformation()
        {
            return PostRequest("system", new
            {
                method = "getInterfaceInformation",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
        }

        /// <summary>
        /// Gets LED indicator status
        /// </summary>
        /// <returns>JSON array containing mode and status</returns>
        public JArray GetLEDIndicatorStatus()
        {
            return PostRequest("system", new
            {
                method = "getLEDIndicatorStatus",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
        }

        /// <summary>
        /// Gets network settings
        /// </summary>
        /// <param name="netif">Network interface (empty for all, "wlan0", "eth0")</param>
        /// <returns>JSON array containing hwaddr, ipAddrV4, ipAddrV6, netmask, gateway, dns</returns>
        public JArray GetNetworkSettings(string netif = "")
        {
            return PostRequest("system", new
            {
                method = "getNetworkSettings",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { netif } }
            });
        }

        /// <summary>
        /// Gets power saving mode
        /// </summary>
        /// <returns>Power saving mode: "off", "low", "high", "pictureOff"</returns>
        public string GetPowerSavingMode()
        {
            var response = PostRequest("system", new
            {
                method = "getPowerSavingMode",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });

            if (response == null || response.Count == 0)
                throw new BraviaControlException("Invalid response: empty result");

            var modeToken = response.First["mode"];
            if (modeToken == null)
                throw new BraviaControlException("Invalid response: missing 'mode' field");

            return modeToken.Value<string>();
        }

        /// <summary>
        /// Gets remote controller information
        /// </summary>
        /// <returns>JSON array containing remote controller information</returns>
        public JArray GetRemoteControllerInfo()
        {
            return PostRequest("system", new
            {
                method = "getRemoteControllerInfo",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
        }

        /// <summary>
        /// Gets remote device settings
        /// </summary>
        /// <param name="target">Target setting (empty for all)</param>
        /// <returns>JSON array containing target and currentValue</returns>
        public JArray GetRemoteDeviceSettings(string target = "")
        {
            return PostRequest("system", new
            {
                method = "getRemoteDeviceSettings",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { new { target } }
            });
        }

        /// <summary>
        /// Gets system supported functions
        /// </summary>
        /// <returns>JSON array containing option and value pairs</returns>
        public JArray GetSystemSupportedFunction()
        {
            return PostRequest("system", new
            {
                method = "getSystemSupportedFunction",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
        }

        /// <summary>
        /// Gets Wake-on-LAN mode status
        /// </summary>
        /// <returns>true if WoL is enabled, false otherwise</returns>
        public bool GetWolMode()
        {
            var response = PostRequest("system", new
            {
                method = "getWolMode",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });

            if (response == null || response.Count == 0)
                throw new BraviaControlException("Invalid response: empty result");

            var enabledToken = response.First["enabled"];
            if (enabledToken == null)
                throw new BraviaControlException("Invalid response: missing 'enabled' field");

            return enabledToken.Value<bool>();
        }

        /// <summary>
        /// Sets LED indicator status
        /// </summary>
        /// <param name="mode">LED mode</param>
        /// <param name="status">LED status</param>
        /// <returns>true if successful</returns>
        public bool SetLEDIndicatorStatus(string mode, string status)
        {
            PostRequest("system", new
            {
                method = "setLEDIndicatorStatus",
                version = "1.1",
                id = GetNextRequestId(),
                @params = new[] { new { mode, status } }
            });

            return true;
        }

        /// <summary>
        /// Sets the TV language
        /// </summary>
        /// <param name="language">Three-letter language code (e.g., "eng")</param>
        /// <returns>true if successful</returns>
        public bool SetLanguage(string language)
        {
            PostRequest("system", new
            {
                method = "setLanguage",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { language } }
            });

            return true;
        }

        /// <summary>
        /// Sets power saving mode
        /// </summary>
        /// <param name="mode">Power saving mode: "off", "low", "high", "pictureOff"</param>
        /// <returns>true if successful</returns>
        public bool SetPowerSavingMode(string mode)
        {
            PostRequest("system", new
            {
                method = "setPowerSavingMode",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { mode } }
            });

            return true;
        }
    }
}
