namespace HttpResponseHandler.Exceptions
{
    public class InternalServerErrorException : ServerErrorException
    {
        public InternalServerErrorException(string url)
            : base(500, "Internal Server Error", url,
                  "An unexpected error occurred on the server.")
        {
        }
    }
}
