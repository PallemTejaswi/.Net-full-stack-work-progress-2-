namespace HttpResponseHandler.Exceptions
{
    public class BadGatewayException : ServerErrorException
    {
        public BadGatewayException(string url)
            : base(502, "Bad Gateway", url,
                  "The server received an invalid response from an upstream server.")
        {
        }
    }
}
