namespace HttpResponseHandler.Exceptions
{
    public class ServiceUnavailableException : ServerErrorException
    {
        public ServiceUnavailableException(string url)
            : base(503, "Service Unavailable", url,
                  "The server is temporarily unavailable.")
        {
        }
    }
}
