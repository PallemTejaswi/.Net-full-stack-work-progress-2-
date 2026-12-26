
using System;

namespace CourierManagement.Models
{
    // Single-Level Inheritance
    public class DomesticShipment : Shipment
    {
        // Additional Properties
        public double Distance { get; set; }
        public string State { get; set; }

        // Constructor
        public DomesticShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            double distance,
            string state)
            : base(shipmentId, senderName, receiverName,
                  source, destination, weight)
        {
            Distance = distance;
            State = state;
        }

        // Override delivery charge
        public override decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 50;
        }

        // Override display method
        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine("Shipment Type    : Domestic");
            Console.WriteLine("Distance         : " + Distance + " km");
            Console.WriteLine("State            : " + State);
        }
    }
}
