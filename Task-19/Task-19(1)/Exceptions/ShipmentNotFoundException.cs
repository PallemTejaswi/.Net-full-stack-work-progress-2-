
using System;

namespace CourierManagement.Exceptions
{
    public class ShipmentNotFoundException : Exception
    {
        public ShipmentNotFoundException(string message)
            : base(message)
        {
        }
    }
}
