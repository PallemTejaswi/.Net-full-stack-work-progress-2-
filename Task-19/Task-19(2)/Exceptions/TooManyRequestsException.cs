namespace HttpResponseHandler.Exceptions
{
    public class TooManyRequestsException : ClientErrorException
    {
        public TooManyRequestsException(string url)
            : base(429, "Too Many Requests", url, "Too many requests were sent. Please try again later.")
        {
        }
    }
}
