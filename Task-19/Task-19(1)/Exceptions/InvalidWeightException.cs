
using System;

namespace CourierManagement.Exceptions
{
    public class InvalidWeightException : Exception
    {
        public InvalidWeightException(string message)
            : base(message)
        {
        }
    }
}
