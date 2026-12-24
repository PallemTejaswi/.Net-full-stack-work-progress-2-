
using System;

namespace VehicleRentalSystem
{
    public class Vehicle
    {
        // Instance Fields
        private int vehicleId;
        private string vehicleName;
        private string registrationNumber;
        private decimal rentalPricePerDay;
        private bool isAvailable;

        // Static Fields
        public static string companyName;
        public static int totalVehicles;
        public static int totalBookings;
        public static decimal totalRevenue;

        // Constant Fields
        public const decimal GST_RATE = 18;
        public const int MAX_RENTAL_DAYS = 30;

        // Readonly Field
        public readonly DateTime registrationDate;

        // Auto Properties
        public string VehicleName { get; set; }
        public string VehicleColor { get; set; }

        // Read-Only Property
        public int VehicleId
        {
            get { return vehicleId; }
        }

        // Read-Write Property
        public decimal RentalPricePerDay
        {
            get { return rentalPricePerDay; }
            set
            {
                if (value > 0)
                {
                    rentalPricePerDay = value;
                }
                else
                {
                    Console.WriteLine("Invalid rental price!");
                }
            }
        }

        // Init-Only Property
        public string RegistrationNumber
        {
            get { return registrationNumber; }
            init { registrationNumber = value; }
        }

        // Availability Property
        public bool IsAvailable
        {
            get { return isAvailable; }
            set { isAvailable = value; }
        }

        // Static Constructor
        static Vehicle()
        {
            companyName = "Tejaswi Vehicle Rentals";
            totalVehicles = 0;
            totalBookings = 0;
            totalRevenue = 0;

            Console.WriteLine("Vehicle Static Constructor Executed");
        }

        // Parameterless Constructor
        public Vehicle()
        {
            this.vehicleId = ++totalVehicles;
            this.vehicleName = "Unknown Vehicle";
            this.rentalPricePerDay = 500;
            this.registrationNumber = "Not Registered";
            this.isAvailable = true;
            this.registrationDate = DateTime.Now;

            VehicleName = vehicleName;
            VehicleColor = "White";

            Console.WriteLine("Parameterless Constructor Executed");
        }

        // Parameterized Constructor
        public Vehicle(int vehicleId, string vehicleName)
            : this(vehicleId, vehicleName, 500)
        {
            Console.WriteLine("Two Parameter Constructor Executed");
        }

        // Constructor Chaining
        public Vehicle(int vehicleId, string vehicleName,
                       decimal rentalPricePerDay)
        {
            this.vehicleId = vehicleId;
            this.vehicleName = vehicleName;
            this.rentalPricePerDay = rentalPricePerDay;
            this.registrationNumber = "Not Registered";
            this.isAvailable = true;
            this.registrationDate = DateTime.Now;

            VehicleName = vehicleName;
            VehicleColor = "White";

            totalVehicles++;

            Console.WriteLine("Three Parameter Constructor Executed");
        }

        // Copy Constructor
        public Vehicle(Vehicle existingVehicle)
        {
            this.vehicleId = ++totalVehicles;
            this.vehicleName = existingVehicle.vehicleName;
            this.rentalPricePerDay = existingVehicle.rentalPricePerDay;
            this.registrationNumber = existingVehicle.registrationNumber;
            this.isAvailable = existingVehicle.isAvailable;
            this.registrationDate = DateTime.Now;

            VehicleName = existingVehicle.VehicleName;
            VehicleColor = existingVehicle.VehicleColor;

            Console.WriteLine("Copy Constructor Executed");
        }

        // Computed Properties
        public decimal TotalRentalAmount(int days) =>
            rentalPricePerDay * days;

        public decimal GSTAmount(int days) =>
            TotalRentalAmount(days) * GST_RATE / 100;

        // Static Method
        public static void DisplayCompanyDetails()
        {
            Console.WriteLine("\nCompany Name: " + companyName);
            Console.WriteLine("GST Rate: " + GST_RATE + "%");
            Console.WriteLine("Maximum Rental Days: " + MAX_RENTAL_DAYS);
        }

        public static void DisplayStatistics()
        {
            Console.WriteLine("\nTotal Vehicles: " + totalVehicles);
            Console.WriteLine("Total Bookings: " + totalBookings);
            Console.WriteLine("Total Revenue: Rs. " + totalRevenue);
        }

        public static decimal CalculateGST(decimal amount)
        {
            return amount * GST_RATE / 100;
        }

        public static bool ValidateRentalDays(int days)
        {
            return days > 0 && days <= MAX_RENTAL_DAYS;
        }

        // Non-Static Methods
        public virtual void DisplayVehicleDetails()
        {
            Console.WriteLine("\nVehicle ID: " + vehicleId);
            Console.WriteLine("Vehicle Name: " + vehicleName);
            Console.WriteLine("Registration Number: " + registrationNumber);
            Console.WriteLine("Rental Price/Day: Rs. " + rentalPricePerDay);
            Console.WriteLine("Availability: " +
                (isAvailable ? "Available" : "Rented"));
            Console.WriteLine("Registration Date: " + registrationDate);
        }

        public void RentVehicle()
        {
            if (isAvailable)
            {
                isAvailable = false;
                Console.WriteLine("Vehicle rented successfully!");
            }
            else
            {
                Console.WriteLine("Vehicle is already rented!");
            }
        }

        public void ReturnVehicle()
        {
            isAvailable = true;
            Console.WriteLine("Vehicle returned successfully!");
        }

        public virtual decimal CalculateRental(int days)
        {
            return rentalPricePerDay * days;
        }

        public void UpdateRentalPrice(decimal price)
        {
            RentalPricePerDay = price;
        }

        // Access Current Object Using this
        public void ShowCurrentVehicle()
        {
            this.DisplayVehicleDetails();
        }
    }
}
