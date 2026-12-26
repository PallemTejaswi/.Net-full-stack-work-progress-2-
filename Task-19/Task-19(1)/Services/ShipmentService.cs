
using System;
using CourierManagement.Models;
using CourierManagement.Exceptions;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        // Arrays to store customers and shipments
        private Shipment?[] shipments = new Shipment[100];
        private Customer?[] customers = new Customer[100];

        private int shipmentCount = 0;
        private int customerCount = 0;
        private int shipmentIdCounter = 1001;

        private int dailyBookingCount = 0;
        private DateTime bookingDate = DateTime.Today;

        // Generate Unique Shipment ID
        public string GenerateShipmentId()
        {
            return "SH" + shipmentIdCounter++;
        }

        // Register Customer
        public void RegisterCustomer(Customer customer)
        {
            if (customerCount >= customers.Length)
            {
                throw new Exception("Customer storage is full.");
            }

            customers[customerCount] = customer;
            customerCount++;

            Console.WriteLine("Customer registered successfully!");
        }

        // Display Customers
        public void DisplayCustomers()
        {
            if (customerCount == 0)
            {
                Console.WriteLine("No customers registered.");
                return;
            }

            for (int i = 0; i < customerCount; i++)
            {
                Console.WriteLine("\nCustomer ID: " + customers[i]!.CustomerId);
                Console.WriteLine("Name: " + customers[i]!.CustomerName);
                Console.WriteLine("Email: " + customers[i]!.Email);
                Console.WriteLine("Phone: " + customers[i]!.PhoneNumber);
                Console.WriteLine("Address: " + customers[i]!.Address);
            }
        }

        // Add Shipment
        public void AddShipment(Shipment shipment)
        {
            if (bookingDate != DateTime.Today)
            {
                bookingDate = DateTime.Today;
                dailyBookingCount = 0;
            }

            if (dailyBookingCount >= 20)
            {
                throw new DeliveryLimitExceededException(
                    "Daily shipment booking limit exceeded.");
            }

            if (shipmentCount >= shipments.Length)
            {
                throw new DeliveryLimitExceededException(
                    "Shipment storage limit exceeded.");
            }

            shipments[shipmentCount] = shipment;
            shipmentCount++;
            dailyBookingCount++;

            Console.WriteLine("\nShipment booked successfully!");
        }

        // Get All Shipments
        public Shipment[] GetAllShipments()
        {
            Shipment[] result = new Shipment[shipmentCount];

            for (int i = 0; i < shipmentCount; i++)
            {
                result[i] = shipments[i]!;
            }

            return result;
        }

        // Find Shipment
        public Shipment FindShipment(string shipmentId)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i]!.ShipmentId == shipmentId)
                {
                    return shipments[i]!;
                }
            }

            throw new ShipmentNotFoundException(
                "Shipment not found. Please enter a valid shipment ID.");
        }

        // Cancel Shipment
        public void CancelShipment(string shipmentId)
        {
            Shipment shipment = FindShipment(shipmentId);

            if (shipment.DeliveryStatus == "Delivered")
            {
                Console.WriteLine("Delivered shipment cannot be cancelled.");
                return;
            }

            shipment.DeliveryStatus = "Cancelled";

            Console.WriteLine("Shipment cancelled successfully!");
        }

        // Early Binding - Method Overloading

        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50;
        }

        public decimal CalculateCharge(double weight, double distance)
        {
            return (decimal)(weight * 50 + distance * 2);
        }

        public decimal CalculateCharge(
            double weight,
            double distance,
            decimal insuranceCharge)
        {
            return (decimal)(weight * 50 + distance * 2)
                   + insuranceCharge;
        }

        // Calculate Shipment Bill using Named Tuple
        public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
            CalculateShipmentBill(
                decimal deliveryCharge,
                decimal insuranceCharge,
                decimal customsCharge)
        {
            decimal subtotal = deliveryCharge
                               + insuranceCharge
                               + customsCharge;

            decimal gstAmount = subtotal * 18 / 100;

            decimal finalAmount = subtotal + gstAmount;

            return (subtotal, gstAmount, finalAmount);
        }

        // Shipment Statistics using Tuple
        public (int TotalShipments, int DeliveredShipments,
            int PendingShipments, int CancelledShipments)
            GetShipmentStatistics()
        {
            int delivered = 0;
            int pending = 0;
            int cancelled = 0;

            for (int i = 0; i < shipmentCount; i++)
            {
                string status = shipments[i]!.DeliveryStatus;

                if (status == "Delivered")
                {
                    delivered++;
                }
                else if (status == "Cancelled")
                {
                    cancelled++;
                }
                else
                {
                    pending++;
                }
            }

            return (shipmentCount, delivered, pending, cancelled);
        }
    }
}
