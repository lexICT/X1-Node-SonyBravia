using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace lexict_de.Bravia
{
    /// <summary>
    /// Client for Sony Bravia REST API
    /// </summary>
    public partial class BraviaControl : IDisposable
    {
        private readonly Uri _hostUri;
        private readonly string _psk;
        private int _requestId;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the BraviaControl class
        /// </summary>
        /// <param name="hostUri">Base URI for the Bravia API (e.g., http://192.168.1.100)</param>
        /// <param name="psk">Pre-shared key for authentication</param>
        /// <exception cref="ArgumentNullException">Thrown when hostUri or psk is null</exception>
        public BraviaControl(Uri hostUri, string psk)
        {
            if (hostUri == null) throw new ArgumentNullException(nameof(hostUri));
            if (string.IsNullOrWhiteSpace(psk)) throw new ArgumentNullException(nameof(psk));

            _hostUri = hostUri;
            _psk = psk;
            _requestId = 1;
        }

        /// <summary>
        /// Sends a POST request to the specified endpoint
        /// </summary>
        /// <param name="endpoint">API endpoint (e.g., "system", "audio")</param>
        /// <param name="payload">Request payload object</param>
        /// <returns>JSON array response</returns>
        /// <exception cref="BraviaControlException">Thrown when the request fails</exception>
        private JArray PostRequest(string endpoint, object payload)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(BraviaControl));

            var requestUri = new Uri(_hostUri, "sony/" + endpoint);
            var request = (HttpWebRequest)WebRequest.Create(requestUri);
            
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers.Add("X-Auth-PSK", _psk);
            request.Timeout = 10000; // 10 second timeout

            var payloadString = JsonConvert.SerializeObject(payload);
            var payloadBytes = Encoding.UTF8.GetBytes(payloadString);
            request.ContentLength = payloadBytes.Length;

            try
            {
                using (var requestStream = request.GetRequestStream())
                {
                    requestStream.Write(payloadBytes, 0, payloadBytes.Length);
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var reader = new StreamReader(responseStream, Encoding.UTF8))
                {
                    var responseContent = reader.ReadToEnd();

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        throw new BraviaControlException(
                            string.Format("HTTP error: {0} ({1})", response.StatusCode, (int)response.StatusCode));
                    }

                    var resultJson = JObject.Parse(responseContent);
                    var errorProperty = resultJson.Property("error");
                    
                    if (errorProperty != null)
                    {
                        throw new BraviaControlException(
                            string.Format("API error: {0}", errorProperty.Value.ToString()));
                    }

                    var resultProperty = resultJson.Property("result");
                    if (resultProperty == null)
                    {
                        throw new BraviaControlException("Invalid response: missing 'result' property");
                    }

                    return (JArray)resultProperty.Value;
                }
            }
            catch (WebException ex)
            {
                throw new BraviaControlException(
                    string.Format("Network error: {0}", ex.Message), ex);
            }
            catch (JsonException ex)
            {
                throw new BraviaControlException(
                    string.Format("JSON parsing error: {0}", ex.Message), ex);
            }
        }

        /// <summary>
        /// Gets the next request ID in a thread-safe manner
        /// </summary>
        private int GetNextRequestId()
        {
            return Interlocked.Increment(ref _requestId);
        }

        /// <summary>
        /// Disposes resources used by this instance
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes resources used by this instance
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }

        /// <summary>
        /// Exception thrown when a Bravia API operation fails
        /// </summary>
        public class BraviaControlException : Exception
        {
            public BraviaControlException(string message) : base(message)
            {
            }

            public BraviaControlException(string message, Exception innerException) 
                : base(message, innerException)
            {
            }
        }
    }
}
