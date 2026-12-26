
using System;
using CourierManagement.Interfaces;
using CourierManagement.Models;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        // Interface reference as method parameter
        // Loose Coupling - Tracking
        public void TrackShipment(ITrackable shipment)
        {
            shipment.TrackShipment();

            Console.WriteLine(
                "Current Location: " + shipment.GetCurrentLocation()
            );
        }

        // Deliver shipment using interface
        public void DeliverShipment(IDeliverable shipment)
        {
            shipment.DeliverShipment();

            Console.WriteLine("Delivery completed successfully!");
        }

        // Update delivery status using interface
        public void UpdateStatus(IDeliverable shipment)
        {
            shipment.UpdateDeliveryStatus();
        }

        // Calculate and display insurance
        public void DisplayInsurance(IInsurable shipment)
        {
            decimal insurance = shipment.CalculateInsurance();

            shipment.DisplayInsuranceDetails();

            Console.WriteLine("Insurance Charge: Rs. " + insurance);
        }

        // Demonstrate interface references
        public void DemonstrateInterfaces()
        {
            InternationalShipment international =
                new InternationalShipment(
                    "SH2001",
                    "Ravi Kumar",
                    "Sai Kumar",
                    "Vijayawada",
                    "Hyderabad",
                    10,
                    "India",
                    300
                );

            // ITrackable reference
            ITrackable trackable = international;
            trackable.TrackShipment();

            // IInsurable reference
            IInsurable insurable = international;
            insurable.DisplayInsuranceDetails();

            // IDeliverable reference
            IDeliverable deliverable = international;
            deliverable.DeliverShipment();
        }
    }
}
