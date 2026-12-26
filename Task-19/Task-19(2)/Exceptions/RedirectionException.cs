using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions
{
    public class RedirectionException : HttpResponseException
    {
        public string RedirectUrl { get; set; }

        public RedirectionException(
            int statusCode,
            string statusName,
            string requestUrl,
            string redirectUrl,
            string message)
            : base(statusCode, statusName, requestUrl, message)
        {
            RedirectUrl = redirectUrl;
        }
    }
}
