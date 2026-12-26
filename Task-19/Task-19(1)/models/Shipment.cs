
using System;

namespace CourierManagement.Models
{
    public class Shipment
    {
        // Properties
        public string ShipmentId { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public double Weight { get; set; }
        public DateTime BookingDate { get; set; }
        public string DeliveryStatus { get; set; }

        // Constructor
        public Shipment(string shipmentId, string senderName,
            string receiverName, string source,
            string destination, double weight)
        {
            ShipmentId = shipmentId;
            SenderName = senderName;
            ReceiverName = receiverName;
            Source = source;
            Destination = destination;
            Weight = weight;
            BookingDate = DateTime.Now;
            DeliveryStatus = "Booked";
        }

        // Virtual method for delivery charge
        public virtual decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 50;
        }

        // Display shipment details
        public virtual void DisplayShipmentDetails()
        {
            Console.WriteLine("\n========== SHIPMENT DETAILS ==========");
            Console.WriteLine("Shipment ID      : " + ShipmentId);
            Console.WriteLine("Sender Name      : " + SenderName);
            Console.WriteLine("Receiver Name    : " + ReceiverName);
            Console.WriteLine("Source           : " + Source);
            Console.WriteLine("Destination      : " + Destination);
            Console.WriteLine("Package Weight   : " + Weight + " kg");
            Console.WriteLine("Booking Date     : " + BookingDate);
            Console.WriteLine("Delivery Status  : " + DeliveryStatus);
            Console.WriteLine("Delivery Charge  : Rs. " + CalculateDeliveryCharge());
        }

        // Update delivery status
        public virtual void UpdateDeliveryStatus()
        {
            Console.Write("Enter New Delivery Status: ");
            DeliveryStatus = Console.ReadLine() ?? "Booked";

            Console.WriteLine("Delivery status updated successfully!");
        }
    }
}
