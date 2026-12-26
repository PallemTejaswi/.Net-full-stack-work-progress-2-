
using System;
using System.IO;
using Microsoft.CSharp.RuntimeBinder;
using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Services;
using CourierManagement.Exceptions;
using CourierManagement.Utilities;

namespace CourierManagementSystem
{
    class Program
    {
        static ShipmentService shipmentService = new ShipmentService();
        static DeliveryService deliveryService = new DeliveryService();

        static void Main(string[] args)
        {
            bool running = true;

            Console.WriteLine("========================================");
            Console.WriteLine(" COURIER AND LOGISTICS MANAGEMENT SYSTEM");
            Console.WriteLine("========================================");

            while (running)
            {
                try
                {
                    DisplayMenu();

                    int choice = InputHelper.ReadInt("Enter your choice: ");

                    switch (choice)
                    {
                        case 1:
                            RegisterCustomer();
                            break;

                        case 2:
                            BookDomesticShipment();
                            break;

                        case 3:
                            BookInternationalShipment();
                            break;

                        case 4:
                            BookExpressShipment();
                            break;

                        case 5:
                            DisplayAllShipments();
                            break;

                        case 6:
                            TrackShipment();
                            break;

                        case 7:
                            CalculateDeliveryCharges();
                            break;

                        case 8:
                            CalculatePackageDimensions();
                            break;

                        case 9:
                            UpdateDeliveryStatus();
                            break;

                        case 10:
                            CancelShipment();
                            break;

                        case 11:
                            DisplayShipmentStatistics();
                            break;

                        case 12:
                            DemonstrateModernTypes();
                            break;

                        case 13:
                            DemonstrateExceptionHandling();
                            break;

                        case 14:
                            running = false;
                            Console.WriteLine("Thank you for using Courier Management System!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please select 1 to 14.");
                            break;
                    }
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine("\nInvalidWeightException: " + ex.Message);
                }
                catch (ShipmentNotFoundException ex)
                {
                    Console.WriteLine("\nShipmentNotFoundException: " + ex.Message);
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine("\nInvalidDestinationException: " + ex.Message);
                }
                catch (DeliveryLimitExceededException ex)
                {
                    Console.WriteLine("\nDeliveryLimitExceededException: " + ex.Message);
                }
                catch (Exception ex) when (ex is ArgumentException)
                {
                    Console.WriteLine("\nInvalid argument: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nUnexpected error: " + ex.Message);
                }
                finally
                {
                    Console.WriteLine("\nOperation completed.");
                }

                Console.WriteLine();
            }
        }

        // Display Menu
        static void DisplayMenu()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       COURIER AND LOGISTICS SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. Book Domestic Shipment");
            Console.WriteLine("3. Book International Shipment");
            Console.WriteLine("4. Book Express Shipment");
            Console.WriteLine("5. Display All Shipments");
            Console.WriteLine("6. Track Shipment");
            Console.WriteLine("7. Calculate Delivery Charges");
            Console.WriteLine("8. Calculate Package Dimensions");
            Console.WriteLine("9. Update Delivery Status");
            Console.WriteLine("10. Cancel Shipment");
            Console.WriteLine("11. Display Shipment Statistics");
            Console.WriteLine("12. Demonstrate Records, Tuples and Dynamic");
            Console.WriteLine("13. Demonstrate Exception Handling");
            Console.WriteLine("14. Exit");
            Console.WriteLine("========================================");
        }

        // Register Customer
        static void RegisterCustomer()
        {
            Console.WriteLine("\n========== CUSTOMER REGISTRATION ==========");

            int id = InputHelper.ReadInt("Enter Customer ID: ");

            string name = InputHelper.ReadString("Enter Customer Name: ");
            string email = InputHelper.ReadString("Enter Email: ");
            string phone = InputHelper.ReadString("Enter Phone Number: ");
            string address = InputHelper.ReadString("Enter Address: ");

            Customer customer = new Customer(
                id, name, email, phone, address
            );

            shipmentService.RegisterCustomer(customer);
        }

        // Validate Weight
        static double ReadValidWeight()
        {
            while (true)
            {
                double weight = InputHelper.ReadDouble("Enter Package Weight (kg): ");

                try
                {
                    if (weight <= 0 || weight > 50)
                    {
                        throw new InvalidWeightException(
                            "Package weight must be greater than 0 and not exceed 50 kg."
                        );
                    }

                    return weight;
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine("\nException: InvalidWeightException");
                    Console.WriteLine("Message: " + ex.Message);
                    Console.WriteLine("Please enter a valid package weight.\n");
                }
            }
        }

        // Validate Destination
        static string ReadValidDestination(string source)
        {
            while (true)
            {
                string destination = InputHelper.ReadString("Enter Destination: ");

                if (string.IsNullOrWhiteSpace(destination) ||
                    source.Equals(destination, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDestinationException(
                        "Please provide a valid shipment destination."
                    );
                }

                return destination;
            }
        }

        // Read Package Dimensions
        static PackageDimensions ReadDimensions()
        {
            Console.WriteLine("\nEnter Package Dimensions in cm:");

            double length = InputHelper.ReadDouble("Length: ");
            double width = InputHelper.ReadDouble("Width: ");
            double height = InputHelper.ReadDouble("Height: ");

            if (length <= 0 || width <= 0 || height <= 0)
            {
                throw new ArgumentException(
                    "Package dimensions must be greater than zero."
                );
            }

            return new PackageDimensions(length, width, height);
        }

        // Display Invoice
        static void DisplayInvoice(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            var bill = shipmentService.CalculateShipmentBill(
                deliveryCharge,
                insuranceCharge,
                customsCharge
            );

            Console.WriteLine("\n========== SHIPMENT INVOICE ==========");
            Console.WriteLine("Delivery Charge : Rs. " + deliveryCharge);
            Console.WriteLine("Insurance Charge: Rs. " + insuranceCharge);
            Console.WriteLine("Customs Charge  : Rs. " + customsCharge);
            Console.WriteLine("Subtotal        : Rs. " + bill.Subtotal);
            Console.WriteLine("GST (18%)       : Rs. " + bill.GSTAmount);
            Console.WriteLine("Final Amount    : Rs. " + bill.FinalAmount);
            Console.WriteLine("======================================");
        }

        // Book Domestic Shipment
        static void BookDomesticShipment()
        {
            Console.WriteLine("\n========== DOMESTIC SHIPMENT BOOKING ==========");

            string id = shipmentService.GenerateShipmentId();

            string sender = InputHelper.ReadString("Enter Sender Name: ");
            string receiver = InputHelper.ReadString("Enter Receiver Name: ");
            string source = InputHelper.ReadString("Enter Source: ");
            string destination = ReadValidDestination(source);

            double weight = ReadValidWeight();

            PackageDimensions dimensions = ReadDimensions();

            double distance = InputHelper.ReadDouble("Enter Distance (km): ");

            if (distance <= 0)
            {
                throw new ArgumentException("Distance must be greater than zero.");
            }

            string state = InputHelper.ReadString("Enter State: ");

            DomesticShipment shipment = new DomesticShipment(
                id, sender, receiver, source, destination,
                weight, distance, state
            );

            shipmentService.AddShipment(shipment);

            shipment.DisplayShipmentDetails();

            Console.WriteLine("\nPackage Volumetric Weight: "
                + dimensions.CalculateVolumetricWeight() + " kg");

            DisplayInvoice(
                shipment.CalculateDeliveryCharge(), 0, 0
            );
        }

        // Book International Shipment
        static void BookInternationalShipment()
        {
            Console.WriteLine("\n========== INTERNATIONAL SHIPMENT BOOKING ==========");

            string id = shipmentService.GenerateShipmentId();

            string sender = InputHelper.ReadString("Enter Sender Name: ");
            string receiver = InputHelper.ReadString("Enter Receiver Name: ");
            string source = InputHelper.ReadString("Enter Source: ");
            string destination = ReadValidDestination(source);

            double weight = ReadValidWeight();

            PackageDimensions dimensions = ReadDimensions();

            string country = InputHelper.ReadString("Enter Destination Country: ");

            decimal customs = InputHelper.ReadDecimal("Enter Customs Charge: ");

            if (customs < 0)
            {
                throw new ArgumentException("Customs charge cannot be negative.");
            }

            InternationalShipment shipment = new InternationalShipment(
                id, sender, receiver, source, destination,
                weight, country, customs
            );

            shipmentService.AddShipment(shipment);

            shipment.DisplayShipmentDetails();

            decimal insurance = shipment.CalculateInsurance();

            deliveryService.DisplayInsurance(shipment);

            Console.WriteLine("\nVolumetric Weight: "
                + dimensions.CalculateVolumetricWeight() + " kg");

            DisplayInvoice(
                shipment.InternationalShippingCharge,
                insurance,
                customs
            );
        }

        // Book Express Shipment
        static void BookExpressShipment()
        {
            Console.WriteLine("\n========== EXPRESS SHIPMENT BOOKING ==========");

            string id = shipmentService.GenerateShipmentId();

            string sender = InputHelper.ReadString("Enter Sender Name: ");
            string receiver = InputHelper.ReadString("Enter Receiver Name: ");
            string source = InputHelper.ReadString("Enter Source: ");
            string destination = ReadValidDestination(source);

            double weight = ReadValidWeight();

            PackageDimensions dimensions = ReadDimensions();

            double distance = InputHelper.ReadDouble("Enter Distance (km): ");

            if (distance <= 0)
            {
                throw new ArgumentException("Distance must be greater than zero.");
            }

            string state = InputHelper.ReadString("Enter State: ");
            string priority = InputHelper.ReadString("Enter Priority Level: ");
            int hours = InputHelper.ReadInt("Enter Expected Delivery Hours: ");

            if (hours <= 0)
            {
                throw new ArgumentException("Delivery hours must be greater than zero.");
            }

            ExpressShipment shipment = new ExpressShipment(
                id, sender, receiver, source, destination,
                weight, distance, state, priority, hours
            );

            shipmentService.AddShipment(shipment);

            shipment.DisplayShipmentDetails();

            decimal insurance = (decimal)weight * 10;

            Console.WriteLine("\nExpress Insurance Charge: Rs. " + insurance);

            Console.WriteLine("Volumetric Weight: "
                + dimensions.CalculateVolumetricWeight() + " kg");

            DisplayInvoice(
                shipment.CalculateDeliveryCharge(),
                insurance,
                0
            );
        }

        // Display All Shipments
        static void DisplayAllShipments()
        {
            Shipment[] shipments = shipmentService.GetAllShipments();

            if (shipments.Length == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            Console.WriteLine("\n========== ALL SHIPMENTS ==========");

            foreach (Shipment shipment in shipments)
            {
                shipment.DisplayShipmentDetails();
                Console.WriteLine("-----------------------------------");
            }
        }

        // Track Shipment
        static void TrackShipment()
        {
            string id = InputHelper.ReadString("Enter Shipment ID: ");

            Shipment shipment = shipmentService.FindShipment(id);

            if (shipment is ITrackable trackable)
            {
                // Interface reference
                deliveryService.TrackShipment(trackable);
            }
            else
            {
                Console.WriteLine("Tracking information is unavailable.");
            }
        }

        // Calculate Delivery Charges
        static void CalculateDeliveryCharges()
        {
            Console.WriteLine("\n========== DELIVERY CHARGE CALCULATION ==========");

            Console.WriteLine("1. Calculate charge using weight");
            Console.WriteLine("2. Calculate charge using weight and distance");
            Console.WriteLine("3. Calculate charge using weight, distance and insurance");

            int choice = InputHelper.ReadInt("Enter choice: ");

            decimal charge;

            switch (choice)
            {
                case 1:
                    double weight1 = ReadValidWeight();

                    charge = shipmentService.CalculateCharge(weight1);

                    Console.WriteLine("Delivery Charge: Rs. " + charge);
                    break;

                case 2:
                    double weight2 = ReadValidWeight();
                    double distance = InputHelper.ReadDouble("Enter Distance: ");

                    if (distance <= 0)
                        throw new ArgumentException("Distance must be positive.");

                    charge = shipmentService.CalculateCharge(weight2, distance);

                    Console.WriteLine("Delivery Charge: Rs. " + charge);
                    break;

                case 3:
                    double weight3 = ReadValidWeight();
                    double distance3 = InputHelper.ReadDouble("Enter Distance: ");
                    decimal insurance = InputHelper.ReadDecimal("Enter Insurance Charge: ");

                    if (distance3 <= 0 || insurance < 0)
                        throw new ArgumentException("Invalid distance or insurance.");

                    charge = shipmentService.CalculateCharge(
                        weight3, distance3, insurance
                    );

                    Console.WriteLine("Total Charge: Rs. " + charge);
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            // Early binding demonstration
            Console.WriteLine("\nMethod overloading demonstrated successfully.");
        }

        // Package Dimensions
        static void CalculatePackageDimensions()
        {
            Console.WriteLine("\n========== PACKAGE DIMENSIONS ==========");

            PackageDimensions original = ReadDimensions();

            Console.WriteLine("\nOriginal Package:");
            original.DisplayDimensions();

            // Struct value-type behavior
            PackageDimensions copied = original;

            Console.WriteLine("\nEnter new dimensions for copied package:");

            copied.Length = InputHelper.ReadDouble("New Length: ");
            copied.Width = InputHelper.ReadDouble("New Width: ");
            copied.Height = InputHelper.ReadDouble("New Height: ");

            if (copied.Length <= 0 || copied.Width <= 0 || copied.Height <= 0)
            {
                throw new ArgumentException("Dimensions must be positive.");
            }

            Console.WriteLine("\nOriginal Package After Copy:");
            original.DisplayDimensions();

            Console.WriteLine("\nModified Copied Package:");
            copied.DisplayDimensions();

            // Interface reference
            IMeasurable measurable = original;

            Console.WriteLine("\nInterface Reference Volume: "
                + measurable.CalculateVolume());
        }

        // Update Delivery Status
        static void UpdateDeliveryStatus()
        {
            string id = InputHelper.ReadString("Enter Shipment ID: ");

            Shipment shipment = shipmentService.FindShipment(id);

            Console.WriteLine("\nAvailable Statuses:");
            Console.WriteLine("1. Booked");
            Console.WriteLine("2. In Transit");
            Console.WriteLine("3. Out for Delivery");
            Console.WriteLine("4. Delivered");
            Console.WriteLine("5. Cancelled");

            int choice = InputHelper.ReadInt("Select Status: ");

            string[] statuses =
            {
                "Booked",
                "In Transit",
                "Out for Delivery",
                "Delivered",
                "Cancelled"
            };

            if (choice < 1 || choice > statuses.Length)
            {
                throw new ArgumentException("Invalid delivery status choice.");
            }

            shipment.DeliveryStatus = statuses[choice - 1];

            Console.WriteLine("Delivery status updated successfully!");

            if (shipment.DeliveryStatus == "Delivered" &&
                shipment is IDeliverable deliverable)
            {
                Console.WriteLine("Delivery completed.");
            }
        }

        // Cancel Shipment
        static void CancelShipment()
        {
            string id = InputHelper.ReadString("Enter Shipment ID: ");

            shipmentService.CancelShipment(id);
        }

        // Display Statistics
        static void DisplayShipmentStatistics()
        {
            var statistics = shipmentService.GetShipmentStatistics();

            Console.WriteLine("\n========== SHIPMENT STATISTICS ==========");
            Console.WriteLine("Total Shipments     : " + statistics.TotalShipments);
            Console.WriteLine("Delivered Shipments : " + statistics.DeliveredShipments);
            Console.WriteLine("Pending Shipments   : " + statistics.PendingShipments);
            Console.WriteLine("Cancelled Shipments : " + statistics.CancelledShipments);

            // Tuple deconstruction
            var (total, delivered, pending, cancelled) = statistics;

            Console.WriteLine("\nTuple Deconstruction:");
            Console.WriteLine($"Total: {total}, Delivered: {delivered}, Pending: {pending}, Cancelled: {cancelled}");
        }

        // Records, Dynamic and Tuple Demonstration
        static void DemonstrateModernTypes()
        {
            Console.WriteLine("\n========== RECORD DEMONSTRATION ==========");

            Customer customer1 = new Customer(
                1, "Ravi Kumar", "ravi@gmail.com",
                "9876543210", "Vijayawada"
            );

            Customer customer2 = new Customer(
                1, "Ravi Kumar", "ravi@gmail.com",
                "9876543210", "Vijayawada"
            );

            Console.WriteLine("Customer 1: " + customer1.CustomerName
                + ", " + customer1.Address);

            Console.WriteLine("Customer 2: " + customer2.CustomerName
                + ", " + customer2.Address);

            Console.WriteLine("Record Equality: " + (customer1 == customer2));

            Customer updatedCustomer = customer1 with
            {
                Address = "Hyderabad"
            };

            Console.WriteLine("Original Address: " + customer1.Address);
            Console.WriteLine("Updated Address: " + updatedCustomer.Address);

            Console.WriteLine("\nRecord ToString():");
            Console.WriteLine(customer1);

            Console.WriteLine("\n========== TRACKING RECORD ==========");

            TrackingDetails tracking = new TrackingDetails(
                1001, "Hyderabad", "In Transit", DateTime.Now
            );

            Console.WriteLine(tracking);

            Console.WriteLine("\n========== DYNAMIC TYPE ==========");

            dynamic value = 1001;

            DisplayTrackingInformation(value);

            value = "SH1001";
            DisplayTrackingInformation(value);

            value = tracking;
            DisplayTrackingInformation(value);

            value = true;
            DisplayTrackingInformation(value);

            Console.WriteLine("\n========== VAR AND DYNAMIC ==========");

            var normalValue = 100;

            dynamic dynamicValue = 100;

            Console.WriteLine("Var Type: " + normalValue.GetType());
            Console.WriteLine("Dynamic Type: " + dynamicValue.GetType());

            dynamicValue = "Courier Tracking";
            Console.WriteLine("Dynamic reassigned value: " + dynamicValue);
        }

        // Dynamic Parameter
        static void DisplayTrackingInformation(dynamic trackingInfo)
        {
            Console.WriteLine("Value: " + trackingInfo);
            Console.WriteLine("Runtime Type: " + trackingInfo.GetType());
        }

        // Exception Demonstrations
        static void DemonstrateExceptionHandling()
        {
            Console.WriteLine("\n========== EXCEPTION HANDLING DEMONSTRATION ==========");

            // FormatException and OverflowException
            try
            {
                Console.Write("Enter package weight for exception test: ");
                double weight = double.Parse(Console.ReadLine() ?? "");

                Console.WriteLine("Weight: " + weight);
            }
            catch (FormatException)
            {
                Console.WriteLine("FormatException: Please enter numbers only.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("OverflowException: Number exceeds allowed range.");
            }
            finally
            {
                Console.WriteLine("Weight test completed.");
            }

            // DivideByZeroException
            try
            {
                int charge = 500;
                int divisor = 0;

                Console.WriteLine(charge / divisor);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("DivideByZeroException: Cannot divide by zero.");
            }

            // NullReferenceException
            try
            {
                Shipment? shipment = null;

                Console.WriteLine(shipment!.ShipmentId);
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("NullReferenceException: Shipment is not initialized.");
            }

            // IndexOutOfRangeException
            try
            {
                int[] numbers = { 10, 20, 30 };

                Console.WriteLine(numbers[5]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("IndexOutOfRangeException: Invalid array index.");
            }

            // FileNotFoundException
            try
            {
                File.ReadAllText("MissingShipmentReport.txt");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("FileNotFoundException: Shipment report not found.");
            }

            // ArgumentException
            try
            {
                throw new ArgumentException("Invalid shipment argument.");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("ArgumentException: Invalid arguments supplied.");
            }

            // Dynamic Runtime Binding Error
            try
            {
                dynamic trackingId = 1001;

                Console.WriteLine(trackingId.InvalidMember());
            }
            catch (RuntimeBinderException)
            {
                Console.WriteLine("Runtime Binding Error handled successfully.");
            }

            // Exception Filter
            try
            {
                int weight = -10;

                if (weight < 0)
                {
                    throw new ArgumentException("Weight cannot be negative.");
                }
            }
            catch (ArgumentException ex) when (ex.Message.Contains("negative"))
            {
                Console.WriteLine("Exception filter: Negative weight detected.");
            }

            Console.WriteLine("\nAll exception test cases completed.");
        }
    }
}
