using Newtonsoft.Json.Linq;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        public bool SetPowerStatus(bool status)
        {
            /// <summary>
            /// Sets Power Status
            /// <\summary>
            /// <param name="status">true: power on, false: power off</param>
            /// <result>bool: success</result>
            var response = PostRequest($"system", new
            {
                method = "setPowerStatus",
                version = "1.0",
                id = _id++,
                @params = new[] { new { status } }
            });

            return true;
        }

        /// <summary>
        /// Gets power status
        /// </summary>
        /// <returns>bool: state</returns>
        public bool GetPowerStatus()
        {
            var response = PostRequest($"system", new
            {
                method = "getPowerStatus",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });

            return response[0].Value<string>("status") == "active";
        }

        /// <summary>
        /// Get System Information
        /// </summary>
        /// <returns>object: https://pro-bravia.sony.net/develop/integrate/rest-api/spec/service/system/v1_0/getSystemInformation/index.html</returns>
        public JArray GetSystemInformation()
        {
            var response = PostRequest($"system", new
            {
                method = "getSystemInformation",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Reboot TV
        /// </summary>
        /// <returns>bool: success</returns>
        public bool RequestReboot()
        {
            var response = PostRequest($"system", new
            {
                method = "requestReboot",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });

            return true;
        }

        /// <summary>
        /// Get Current Time of TV
        /// </summary>
        /// <returns> { dateTime, timeZoneOffsetMinute, dstOffsetMinute }</returns>
        public JArray GetCurrentTime()
        {
            var response = PostRequest($"system", new
            {
                method = "getCurrentTime",
                version = "1.1",
                id = _id++,
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Provides information of the REST API interface provided by the server.
        /// This API must not include private information.
        /// </summary>
        /// <returns>object: { modelName, serverName, interfaceVersion, productName, productCategory</returns>
        public JArray GetInterfaceInformation()
        {
            var response = PostRequest($"system", new
            {
                method = "getInterfaceInformation",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Get LED Indicator Status
        /// </summary>
        /// <returns>object: {mode, status}</returns>
        public JArray GetLEDIndicatorStatus()
        {
            var response = PostRequest($"system", new
            {
                method = "getLEDIndicatorStatus",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Get Network Settings
        /// </summary>
        /// <param name="netifType">network interface, default ="" for all, wlan0 / eth0</param>
        /// <returns>object[]: { hwaddr, ippAddrV4, ipAddrV6, netmask, gateway, dns} </returns>
        public JArray GetNetworkSettings(string netif = "")
        {
            var response = PostRequest($"system", new
            {
                method = "getNetworkSettings",
                version = "1.0",
                id = _id++,
                @params = new[] { new { netif } }
            });
            return response;
        }

        /// <summary>
        /// Get Power Saving Mode
        /// </summary>
        /// <returns>string: "off", "low", "high", "pictureOff"</returns>
        public string GetPowerSavingMode()
        {
            var response = PostRequest($"system", new
            {
                method = "getPowerSavingMode",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });
            return response.First.Value<string>("text");
        }

        /// <summary>
        /// Provides information of the device's remote controller, espaecially the supported IRCC.
        /// </summary>
        /// <returns>object[] - https://pro-bravia.sony.net/develop/integrate/rest-api/spec/service/system/v1_0/getRemoteControllerInfo/index.html</returns>
        public JArray GetRemoteControllerInfo()
        {
            var response = PostRequest($"system", new
            {
                method = "getRemoteControllerInfo",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Provides the current settings and supported settings related to remote devices, which can access the server device from outside the door
        /// </summary>
        /// <param name="value"></param>
        /// <returns>object[] - { target, currentValue }</returns>
        public JArray GetRemoteDeviceSettings(string target = "")
        {
            var response = PostRequest($"system", new
            {
                method = "getRemoteDeviceSettings",
                version = "1.0",
                id = _id++,
                @params = new object[] { new { target } }
            });
            return response;
        }

        /// <summary>
        /// Provides the list of device capabilities within the scope of system service handling.
        /// </summary>
        /// <returns>object[]: { option, value }</returns>
        public JArray GetSystemSupportedFunction()
        {
            var response = PostRequest($"system", new
            {
                method = "getSystemSupportedFunction",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });
            return response;
        }

        /// <summary>
        /// Provides information on the device's WoL (Wake-on-LAN) mode settings.
        /// The mode indicates whether the device receives the WoL packet to power on.
        /// </summary>
        /// <returns>bool: enabled/disabled</returns>
        public bool GetWolMode()
        {
            var response = PostRequest($"system", new
            {
                method = "getWolMode",
                version = "1.0",
                id = _id++,
                @params = new object[] { }
            });

            return response.First.Value<bool>("enabled");
        }

        /// <summary>
        /// Provides function to light up a specific LED Indicator, usually equipped in the front of the device to show the current device status to the user.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="status"></param>
        /// <returns>bool: success</returns>
        public bool SetLEDIndicatorStatus(string mode, string status)
        {
            var response = PostRequest($"system", new
            {
                method = "setLEDIndicatorStatus",
                version = "1.1",
                id = _id++,
                @params = new[] { new { mode, status } }
            });

            return true;
        }

        /// <summary>
        /// Set Language
        /// </summary>
        /// <param name="language">Three letter code for TV's language (eg. 'eng')</param>
        /// <returns>bool: success</returns>
        public bool SetLanguage(string language)
        {
            var response = PostRequest($"system", new
            {
                method = "setLanguage",
                version = "1.0",
                id = _id++,
                @params = new[] { new { language } }
            });
            return true;
        }

        /// <summary>
        /// Sets Power Saving Mode
        /// </summary>
        /// <param name="mode">power saving mode: "off", "low", "high", "pictureOff"</param>
        /// <returns></returns>
        public bool SetPowerSavingMode(string mode)
        {
            var response = PostRequest($"system", new
            {
                method = "setPowerSavingMode",
                version = "1.0",
                id = _id++,
                @params = new[] { new { mode } }
            });
            return true;
        }
    }
}