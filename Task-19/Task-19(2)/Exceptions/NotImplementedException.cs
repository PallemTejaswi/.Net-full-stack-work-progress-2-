namespace HttpResponseHandler.Exceptions
{
    public class NotImplementedException : ServerErrorException
    {
        public NotImplementedException(string url)
            : base(501, "Not Implemented", url,
                  "The server does not support the requested functionality.")
        {
        }
    }
}
