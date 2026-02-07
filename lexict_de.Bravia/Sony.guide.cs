using System;
﻿using Newtonsoft.Json.Linq;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        /// <summary>
        /// Get supported API information
        /// </summary>
        /// <param name="services"></param>
        /// <returns>object[]: https://pro-bravia.sony.net/develop/integrate/rest-api/spec/service/guide/v1_0/getSupportedApiInfo/index.html</returns>
        public JArray GetSupportedApiInfo(string[] services = null)
        {
            var response = PostRequest("guide", new
            {
                method = "getSupportedApiInfo",
                version = "1.0",
                id = GetNextRequestId(),

                @params = services != null ? new object[] { new { services } } : new object[] { }
            });
            return response;
        }
    }
}