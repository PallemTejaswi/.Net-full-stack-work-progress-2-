namespace HttpResponseHandler.Exceptions
{
    public class FoundRedirectException : RedirectionException
    {
        public FoundRedirectException(string requestUrl, string redirectUrl)
            : base(302, "Found", requestUrl, redirectUrl,
                  "The requested resource is temporarily available at another URL.")
        {
        }
    }
}
