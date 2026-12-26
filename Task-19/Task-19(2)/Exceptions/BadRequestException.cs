namespace HttpResponseHandler.Exceptions
{
    public class BadRequestException : ClientErrorException
    {
        public BadRequestException(string url)
            : base(400, "Bad Request", url, "The request contains invalid data.")
        {
        }
    }
}
