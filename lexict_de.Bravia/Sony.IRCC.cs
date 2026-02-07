using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Resources;
using System.Text;

namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        /// <summary>
        /// Sends an IRCC (Infrared Remote Control Code) command to the TV
        /// </summary>
        /// <param name="irccCode">Base64-encoded IRCC code or shortcode (e.g., "Power")</param>
        /// <returns>true if successful</returns>
        /// <exception cref="BraviaControlException">Thrown when the command fails</exception>
        public bool SendIRCC(string irccCode)
        {
            if (string.IsNullOrWhiteSpace(irccCode))
                throw new ArgumentNullException(nameof(irccCode));

            // Check if IRCC is a shortcode and resolve it
            var rm = new ResourceManager("lexict_de.Bravia.BraviaControl", Assembly.GetExecutingAssembly());
            var resolvedCode = rm.GetString(irccCode, CultureInfo.CurrentCulture);
            if (resolvedCode != null)
                irccCode = resolvedCode;

            // Validate base64 format
            try
            {
                Convert.FromBase64String(irccCode);
            }
            catch (FormatException)
            {
                throw new BraviaControlException(
                    string.Format("Invalid IRCC code '{0}': not a valid base64 string or unknown shortcode", irccCode));
            }

            var soapEnvelope = string.Format(
                "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\" s:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\">" +
                "<s:Body><u:X_SendIRCC xmlns:u=\"urn:schemas-sony-com:service:IRCC:1\"><IRCCCode>{0}</IRCCCode></u:X_SendIRCC></s:Body></s:Envelope>",
                irccCode);

            var requestUri = new Uri(_hostUri, "sony/ircc");
            var request = (HttpWebRequest)WebRequest.Create(requestUri);
            request.Method = "POST";
            request.ContentType = "text/xml";
            request.Headers.Add("X-Auth-PSK", _psk);
            request.Timeout = 10000;

            var contentBytes = Encoding.UTF8.GetBytes(soapEnvelope);
            request.ContentLength = contentBytes.Length;

            try
            {
                using (var requestStream = request.GetRequestStream())
                {
                    requestStream.Write(contentBytes, 0, contentBytes.Length);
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

                    return true;
                }
            }
            catch (WebException ex)
            {
                throw new BraviaControlException(
                    string.Format("Network error sending IRCC command: {0}", ex.Message), ex);
            }
        }
    }
}
