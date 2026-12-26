namespace HttpResponseHandler.Exceptions
{
    public class UnauthorizedException : ClientErrorException
    {
        public UnauthorizedException(string url)
            : base(401, "Unauthorized", url, "Authentication is required.")
        {
        }
    }
}
