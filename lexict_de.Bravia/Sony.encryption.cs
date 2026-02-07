using System;
﻿namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        public string GetPublicKey()
        {
            var response = PostRequest("accessControl", new
            {
                method = "getPublicKey",
                version = "1.0",
                id = GetNextRequestId(),
                @params = new object[] { }
            });
            return response.First.Value<string>("publicKey");
        }
    }
}