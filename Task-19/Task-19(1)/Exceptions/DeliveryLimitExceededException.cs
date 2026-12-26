
using System;

namespace CourierManagement.Exceptions
{
    public class DeliveryLimitExceededException : Exception
    {
        public DeliveryLimitExceededException(string message)
            : base(message)
        {
        }
    }
}
