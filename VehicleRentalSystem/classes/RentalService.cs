
using System;
using System.Collections.Generic;

namespace VehicleRentalSystem
{
    public class RentalService
    {
        private List<Vehicle> vehicles = new List<Vehicle>();
        private List<Rental> bookings = new List<Rental>();
        private int nextBookingId = 1;

        // Add Vehicle
        public void AddVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
            {
                Console.WriteLine("Invalid vehicle details.");
                return;
            }

            vehicles.Add(vehicle);
            Console.WriteLine("Vehicle added successfully!");
        }

        // Calculate Bill - Method Overloading
        public void CalculateBill(decimal price)
        {
            Console.WriteLine("Rental Amount: Rs. " + price);
        }

        public void CalculateBill(decimal price, int days)
        {
            decimal total = price * days;
            Console.WriteLine("Total Rental Amount: Rs. " + total);
        }

        public void CalculateBill(decimal price, int days, decimal discount)
        {
            decimal total = price * days;
            decimal discountAmount = total * discount / 100;
            decimal finalAmount = total - discountAmount;

            Console.WriteLine("Total Amount: Rs. " + total);
            Console.WriteLine("Discount: Rs. " + discountAmount);
            Console.WriteLine("Final Amount: Rs. " + finalAmount);
        }

        // Search Vehicle
        public void SearchVehicle(int vehicleId, string vehicleName)
        {
            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.VehicleId == vehicleId ||
                    vehicle.VehicleName.Equals(
                        vehicleName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    vehicle.DisplayVehicleDetails();
                    return;
                }
            }

            Console.WriteLine("Vehicle not found.");
        }

        public void SearchVehicle(
            int vehicleId, string vehicleName, decimal maxPrice)
        {
            bool found = false;

            foreach (Vehicle vehicle in vehicles)
            {
                bool idMatches = vehicleId <= 0 ||
                    vehicle.VehicleId == vehicleId;

                bool nameMatches = string.IsNullOrWhiteSpace(vehicleName) ||
                    vehicle.VehicleName.Equals(
                        vehicleName,
                        StringComparison.OrdinalIgnoreCase);

                bool priceMatches = maxPrice <= 0 ||
                    vehicle.RentalPricePerDay <= maxPrice;

                if (idMatches && nameMatches && priceMatches)
                {
                    vehicle.DisplayVehicleDetails();
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching vehicle found.");
            }
        }

        // Display Booking - Method Overloading
        public void DisplayBooking(int bookingId, string customerName)
        {
            foreach (Rental booking in bookings)
            {
                if (booking.BookingId == bookingId &&
                    booking.RentalCustomer.CustomerName.Equals(
                        customerName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    booking.DisplayRentalInvoice();
                    return;
                }
            }

            Console.WriteLine("Booking not found.");
        }

        public void DisplayBooking(string customerName, int bookingId)
        {
            DisplayBooking(bookingId, customerName);
        }

        // Display Message - Method Overloading
        public static void DisplayMessage()
        {
            Console.WriteLine(
                "Welcome to Vehicle Rental Management System!");
        }

        public static void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

        // Out Parameter
        public static void CalculateRentalBill(
            decimal price, int days, out decimal total)
        {
            total = price * days;
            Console.WriteLine("Total Rental Bill: Rs. " + total);
        }

        // In Parameter
        public static void DisplayRentalPrice(in decimal price)
        {
            Console.WriteLine("Rental Price: Rs. " + price);
        }

        // Params Parameter
        public static decimal CalculateTotalAdditionalCharges(
            params decimal[] charges)
        {
            decimal total = 0;

            foreach (decimal charge in charges)
            {
                total += charge;
            }

            return total;
        }

        // Book Vehicle
        public void BookVehicle(
            int vehicleId,
            Customer customer,
            int rentalDays,
            decimal discountPercentage = 0,
            decimal additionalCharges = 0)
        {
            Vehicle selectedVehicle = vehicles.Find(
                v => v.VehicleId == vehicleId);

            if (selectedVehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            if (!selectedVehicle.IsAvailable)
            {
                Console.WriteLine("Vehicle is not available.");
                return;
            }

            if (customer == null)
            {
                Console.WriteLine("Invalid customer details.");
                return;
            }

            if (!Vehicle.ValidateRentalDays(rentalDays))
            {
                Console.WriteLine("Invalid rental days.");
                return;
            }

            if (discountPercentage < 0 ||
                discountPercentage > 100)
            {
                Console.WriteLine("Invalid discount percentage.");
                return;
            }

            if (additionalCharges < 0)
            {
                Console.WriteLine(
                    "Additional charges cannot be negative.");
                return;
            }

            decimal rentalAmount =
                selectedVehicle.CalculateRental(rentalDays);

            decimal discountAmount =
                rentalAmount * discountPercentage / 100;

            decimal taxableAmount =
                rentalAmount - discountAmount + additionalCharges;

            decimal gstAmount =
                taxableAmount * Vehicle.GST_RATE / 100;

            decimal finalAmount = taxableAmount + gstAmount;

            Rental rental = new Rental(
                nextBookingId,
                selectedVehicle,
                customer,
                rentalDays,
                discountPercentage,
                additionalCharges
            );

            rental.FinalRentalAmount = finalAmount;

            // Save booking
            bookings.Add(rental);

            // Update statistics
            Vehicle.totalBookings++;
            Vehicle.totalRevenue += finalAmount;

            nextBookingId++;

            selectedVehicle.RentVehicle();

            Console.WriteLine("\nVehicle booked successfully!");
            Console.WriteLine("Booking ID: " + rental.BookingId);
            Console.WriteLine("Vehicle: " +
                selectedVehicle.VehicleName);
            Console.WriteLine("Customer: " +
                customer.CustomerName);
            Console.WriteLine("Rental Days: " + rentalDays);
            Console.WriteLine("Total Amount: Rs. " + finalAmount);
        }

        // Return Vehicle
        public void ReturnVehicle(int vehicleId)
        {
            Vehicle selectedVehicle = vehicles.Find(
                v => v.VehicleId == vehicleId);

            if (selectedVehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            if (selectedVehicle.IsAvailable)
            {
                Console.WriteLine(
                    "This vehicle is already available.");
                return;
            }

            selectedVehicle.ReturnVehicle();

            Console.WriteLine("Vehicle returned successfully!");
        }

        // Display All Vehicles
        public void DisplayAllVehicles()
        {
            Console.WriteLine("\n========== ALL VEHICLES ==========");

            if (vehicles.Count == 0)
            {
                Console.WriteLine("No vehicles available.");
                return;
            }

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayVehicleDetails();
                Console.WriteLine("--------------------------------");
            }
        }

        // Display Available Vehicles
        public void DisplayAvailableVehicles()
        {
            Console.WriteLine(
                "\n========== AVAILABLE VEHICLES ==========");

            bool found = false;

            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.IsAvailable)
                {
                    vehicle.DisplayVehicleDetails();
                    Console.WriteLine("--------------------------------");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No available vehicles.");
            }
        }

        // Display Booking History - Option 9
        public void DisplayBookingHistory()
        {
            Console.WriteLine(
                "\n========== BOOKING HISTORY ==========");

            if (bookings.Count == 0)
            {
                Console.WriteLine("No booking history available.");
                return;
            }

            foreach (Rental booking in bookings)
            {
                Console.WriteLine("\nBooking ID: " +
                    booking.BookingId);

                Console.WriteLine("Vehicle Name: " +
                    booking.RentedVehicle.VehicleName);

                Console.WriteLine("Customer Name: " +
                    booking.RentalCustomer.CustomerName);

                Console.WriteLine("Rental Days: " +
                    booking.RentalDays);

                Console.WriteLine("Total Amount: Rs. " +
                    booking.FinalRentalAmount);

                Console.WriteLine("--------------------------------");
            }

            Console.WriteLine(
                "Total Bookings: " + bookings.Count);
        }
    }
}
