
using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    // Hierarchical Inheritance and Multiple Interface Implementation
    public class InternationalShipment : Shipment,
        ITrackable, IInsurable, IDeliverable
    {
        // Additional Properties
        public string DestinationCountry { get; set; }
        public decimal CustomsCharge { get; set; }
        public decimal InternationalShippingCharge { get; set; }

        // Constructor
        public InternationalShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            string destinationCountry,
            decimal customsCharge)
            : base(shipmentId, senderName, receiverName,
                  source, destination, weight)
        {
            DestinationCountry = destinationCountry;
            CustomsCharge = customsCharge;
            InternationalShippingCharge = (decimal)weight * 500;
        }

        // Override delivery charge
        public override decimal CalculateDeliveryCharge()
        {
            return InternationalShippingCharge + CustomsCharge;
        }

        // Override display method
        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine("Shipment Type    : International");
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Charge   : Rs. " + CustomsCharge);
            Console.WriteLine("International Shipping Charge : Rs. "
                + InternationalShippingCharge);
        }

        // ITrackable Implementation
        public void TrackShipment()
        {
            Console.WriteLine("Tracking Shipment ID: " + ShipmentId);
            Console.WriteLine("Current Status: " + DeliveryStatus);
        }

        public string GetCurrentLocation()
        {
            return Destination;
        }

        // IInsurable Implementation
        public decimal CalculateInsurance()
        {
            return (decimal)Weight * 20;
        }

        public void DisplayInsuranceDetails()
        {
            Console.WriteLine("Insurance Amount: Rs. "
                + CalculateInsurance());
        }

        // IDeliverable Implementation
        public void DeliverShipment()
        {
            DeliveryStatus = "Delivered";
            Console.WriteLine("International shipment delivered successfully!");
        }

        public override void UpdateDeliveryStatus()
        {
            base.UpdateDeliveryStatus();
        }
    }
}
