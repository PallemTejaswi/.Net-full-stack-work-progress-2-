
using System;

namespace HttpResponseHandler.Exceptions
{
    public class HttpResponseException : Exception
    {
        public int StatusCode { get; set; }
        public string StatusName { get; set; }
        public string RequestUrl { get; set; }
        public DateTime Timestamp { get; set; }

        public HttpResponseException(
            int statusCode,
            string statusName,
            string requestUrl,
            string message)
            : base(message)
        {
            StatusCode = statusCode;
            StatusName = statusName;
            RequestUrl = requestUrl;
            Timestamp = DateTime.Now;
        }
    }
}
