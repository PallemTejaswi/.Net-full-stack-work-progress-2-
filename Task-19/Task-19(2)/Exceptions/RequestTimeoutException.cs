namespace HttpResponseHandler.Exceptions
{
    public class RequestTimeoutException : ClientErrorException
    {
        public RequestTimeoutException(string url)
            : base(408, "Request Timeout", url, "The request took too long to complete.")
        {
        }
    }
}
