namespace HttpResponseHandler.Exceptions
{
    public class ConflictException : ClientErrorException
    {
        public ConflictException(string url)
            : base(409, "Conflict", url, "The request conflicts with the current resource state.")
        {
        }
    }
}
