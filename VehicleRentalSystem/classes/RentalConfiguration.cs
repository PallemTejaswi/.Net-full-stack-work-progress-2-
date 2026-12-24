
using System;

namespace VehicleRentalSystem
{
    public class RentalConfiguration
    {
        public string CompanyName { get; private set; }
        public decimal GSTRate { get; private set; }
        public int MaximumRentalDays { get; private set; }

        // Private Constructor
        private RentalConfiguration()
        {
            CompanyName = Vehicle.companyName;
            GSTRate = Vehicle.GST_RATE;
            MaximumRentalDays = Vehicle.MAX_RENTAL_DAYS;
        }

        // Static Factory Method
        public static RentalConfiguration CreateConfiguration()
        {
            return new RentalConfiguration();
        }

        public void DisplayConfiguration()
        {
            Console.WriteLine("\nRental Configuration");
            Console.WriteLine("Company: " + CompanyName);
            Console.WriteLine("GST Rate: " + GSTRate + "%");
            Console.WriteLine("Maximum Rental Days: " + MaximumRentalDays);
        }
    }
}
