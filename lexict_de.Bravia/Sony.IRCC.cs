namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        /// <summary>
        /// Send IRCC code to Sony Bravia TV
        /// </summary>
        /// <param name="IRCC">string: base64-coded IRCC or shortcode (eg. 'Power')</param>
        /// <returns>bool: success</returns>
        /// <exception cref="BraviaControlException"></exception>
        public bool SendIRCCAsync(string IRCC)
        {
            // check if IRCC is IRCC short code
            var rm = new ResourceManager("lexict_de.Bravia.BraviaControl", Assembly.GetExecutingAssembly());
            var shortcode = rm.GetString(IRCC, CultureInfo.CurrentCulture);

            // if shortcode is not null, use it as IRCC
            if (shortcode != null) IRCC = shortcode;

            // check if IRCC is a valid base64 string
            try
            {
                Convert.FromBase64String(IRCC);
            }
            catch (FormatException)
            {
                throw new BraviaControlException("BraviaControlError: IRCC code '" + IRCC +
                                                 "' is not a valid base64 string; maybe wrong IRCC shortcode");
            }

#if USE_HTTP_CLIENT
#else
            String content =
                "<s:Envelope xmlns:s = \"http://schemas.xmlsoap.org/soap/envelope/\" s:encodingStyle = \"http://schemas.xmlsoap.org/soap/encoding/\"><s:Body><u:X_SendIRCC xmlns:u = \"urn:schemas-sony-com:service:IRCC:1\"><IRCCCode>" +
                IRCC + "</IRCCCode></u:X_SendIRCC></s:Body></s:Envelope>";

            // Create a request for the URL.
            WebRequest request = WebRequest.Create(new Uri(HostUri, "sony/ircc"));
            request.Headers.Add("X-Auth-PSK", PSK);
            request.Method = "POST";
            request.ContentType = "text/xml";
            request.ContentLength = content.Length;

            // Get the response.
            HttpWebResponse response;
            try
            {
                Encoding unicode = Encoding.UTF8;
                var reqStream = request.GetRequestStream();
                reqStream.Write(unicode.GetBytes(content), 0, content.Length);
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
                return true;
            else
                // Handle error
                throw new BraviaControlException($"BraviaControlError: HttpResonse - {response.StatusCode}");
#endif
        }
    }
}