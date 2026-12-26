
using System;

namespace CourierManagement.Exceptions
{
    public class InvalidDestinationException : Exception
    {
        public InvalidDestinationException(string message)
            : base(message)
        {
        }
    }
}
