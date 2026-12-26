namespace HttpResponseHandler.Exceptions
{
    public class TemporaryRedirectException : RedirectionException
    {
        public TemporaryRedirectException(string requestUrl, string redirectUrl)
            : base(307, "Temporary Redirect", requestUrl, redirectUrl,
                  "The resource is temporarily redirected.")
        {
        }
    }
}
