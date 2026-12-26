
using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    // Multilevel Inheritance and Hybrid Inheritance
    public class ExpressShipment : DomesticShipment,
        ITrackable, IDeliverable
    {
        // Additional Properties
        public string PriorityLevel { get; set; }
        public int ExpectedDeliveryHours { get; set; }

        // Constructor
        public ExpressShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            double distance,
            string state,
            string priorityLevel,
            int expectedDeliveryHours)
            : base(shipmentId, senderName, receiverName,
                  source, destination, weight, distance, state)
        {
            PriorityLevel = priorityLevel;
            ExpectedDeliveryHours = expectedDeliveryHours;
        }

        // Override delivery charge
        public override decimal CalculateDeliveryCharge()
        {
            return base.CalculateDeliveryCharge() + 200;
        }

        // Override display method
        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine("Shipment Type    : Express");
            Console.WriteLine("Priority Level   : " + PriorityLevel);
            Console.WriteLine("Expected Delivery Hours : "
                + ExpectedDeliveryHours);
        }

        // ITrackable Implementation
        public void TrackShipment()
        {
            Console.WriteLine("Tracking Express Shipment: " + ShipmentId);
            Console.WriteLine("Current Status: " + DeliveryStatus);
            Console.WriteLine("Current Location: " + Source);
        }

        public string GetCurrentLocation()
        {
            return Source;
        }

        // IDeliverable Implementation
        public void DeliverShipment()
        {
            DeliveryStatus = "Delivered";
            Console.WriteLine("Express shipment delivered successfully!");
        }

        public override void UpdateDeliveryStatus()
        {
            base.UpdateDeliveryStatus();
        }
    }
}
