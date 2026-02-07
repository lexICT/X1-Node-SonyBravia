// #define USE_HTTP_CLIENT // Use HttpClient instead of WebRequest

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

#if USE_HTTP_CLIENT
using System.Net.Http;
using System.Net.Http.Headers;
#else
#endif

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        public Uri HostUri { get; set; }
        public string PSK { get; set; }

        /// <summary>
        /// Request ID
        /// </summary>
        private int _id = 1;

        /// <summary>
        /// create Http Client with accept and default headers for REST API
        /// </summary>
        // private readonly HttpClient rest_client = new HttpClient();
        /// <summary>
        /// Constructor for BraviaControl
        /// </summary>
        /// <param name="HostUri">URI for access to API (eg. https://192.168.88.40)</param>
        /// <param name="PSK">Pre-shared key from Sony Bravia TV</param>
        public BraviaControl(Uri HostUri, string PSK)
        {
            this.HostUri = HostUri;
            this.PSK = PSK;
        }

        private JArray PostRequest(string endpoint, object payload)
        {
#if USE_HTTP_CLIENT
            HttpContent PayloadContent = new StringContent(JsonConvert.SerializeObject(payload));

            var client = new HttpClient();
            HttpResponseMessage response;
            client.BaseAddress = this.HostUri;
            client.DefaultRequestHeaders.Add("X-Auth-PSK", this.PSK);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                response = client.PostAsync(new Uri(this.HostUri, "sony/" + endpoint), PayloadContent).Result;
            }
            catch (Exception e)
            {
                throw new BraviaControlException($"BraviaControlError: HttpRequest - {e.Message}");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new BraviaControlException($"BraviaControlError: HttpResponse - {response.StatusCode}");
            }

            JObject resultJson = JObject.Parse(response.Content.ReadAsStringAsync().Result);

            if (resultJson.ContainsKey("error"))
            {
                throw new BraviaControlException($"BraviaControlError: API - {JsonConvert.SerializeObject(resultJson.Property("error"))}");
            }

            return new JObject( resultJson.Property("result") );
#else
            // Create a request for the URL. 		
            WebRequest request = WebRequest.Create(new Uri(HostUri, "sony/" + endpoint));
            request.Headers.Add("X-Auth-PSK", PSK);
            request.Method = "POST";
            request.ContentType = "application/json";
            var payloadString = JsonConvert.SerializeObject(payload);
            request.ContentLength = payloadString.Length;

            // Get the response.
            HttpWebResponse response;
            try
            {
                Encoding unicode = Encoding.UTF8;
                var reqStream = request.GetRequestStream();
                reqStream.Write(unicode.GetBytes(payloadString), 0, payloadString.Length);
                reqStream.Close();
                response = (HttpWebResponse)request.GetResponse();
            }
            catch (Exception e)
            {
                throw new BraviaControlException($"BraviaControlError: HttpRequest - {e.Message}");
            }

            // Get the stream containing content returned by the server.
            Stream dataStream = response.GetResponseStream();
            // Open the stream using a StreamReader for easy access.
            StreamReader reader = new StreamReader(dataStream);
            // Read the content.
            string responseContent = reader.ReadToEnd();
            // Cleanup the streams and the response.
            reader.Close();
            dataStream.Close();
            response.Close();

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var resultJson = JObject.Parse(responseContent);

                if (resultJson.Property("error") != null)
                    throw new BraviaControlException(
                        $"BraviaControlError: API - {JsonConvert.SerializeObject(resultJson.Property("error"))}");

                return (JArray)resultJson.Property("result").Value;
            }
            else
            {
                // Handle error
                throw new BraviaControlException($"BraviaControlError: HttpResonse - {response.StatusCode}");
            }
#endif
        }

        /// <summary>
        /// Exception class for BraviaControl
        /// </summary>
        public class BraviaControlException : Exception
        {
            public BraviaControlException(string message) : base(message)
            {
            }
        }
    }
}