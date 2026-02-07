using System;
﻿using Newtonsoft.Json.Linq;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        public JArray GetPictureQualitySettings()
        {
            var response = PostRequest("video", new
            {
                method = "getPictureQualitySettings",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
            return response;
        }

        public object SetPictureQualitySettings(object settings)
        {
            var response = PostRequest("video", new
            {
                method = "setPictureQualitySettings",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new[] { new { settings } }
            });
            return response;
        }
    }
}