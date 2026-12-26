namespace HttpResponseHandler.Exceptions
{
    public class GatewayTimeoutException : ServerErrorException
    {
        public GatewayTimeoutException(string url)
            : base(504, "Gateway Timeout", url,
                  "The upstream server did not respond in time.")
        {
        }
    }
}
