
using System;

namespace VehicleRentalSystem
{
    public class Rental
    {
        public int BookingId { get; set; }
        public Vehicle RentedVehicle { get; set; }
        public Customer RentalCustomer { get; set; }
        public int RentalDays { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal AdditionalCharges { get; set; }

        // Computed Property
        public decimal TotalRentalAmount =>
            RentedVehicle.RentalPricePerDay * RentalDays;

        // Computed GST Property
        public decimal GSTAmount =>
            TotalRentalAmount * Vehicle.GST_RATE / 100;

        public decimal FinalRentalAmount { get; set; }

        // Constructor
        public Rental(int bookingId, Vehicle vehicle,
                      Customer customer, int rentalDays,
                      decimal discountPercentage,
                      decimal additionalCharges)
        {
            BookingId = bookingId;
            RentedVehicle = vehicle;
            RentalCustomer = customer;
            RentalDays = rentalDays;
            DiscountPercentage = discountPercentage;
            AdditionalCharges = additionalCharges;
        }

        // Display Rental Invoice
        public void DisplayRentalInvoice()
        {
            decimal baseAmount = RentedVehicle.RentalPricePerDay * RentalDays;

            decimal discount = (baseAmount + AdditionalCharges)
                               * DiscountPercentage / 100;

            decimal taxableAmount = baseAmount + AdditionalCharges - discount;

            decimal gst = Vehicle.CalculateGST(taxableAmount);

            FinalRentalAmount = taxableAmount + gst;

            Console.WriteLine("\n========================================");
            Console.WriteLine("             RENTAL INVOICE");
            Console.WriteLine("========================================");

            Console.WriteLine("Booking ID: " + BookingId);
            Console.WriteLine("Customer Name: " + RentalCustomer.CustomerName);
            Console.WriteLine("Vehicle Name: " + RentedVehicle.VehicleName);
            Console.WriteLine("Rental Days: " + RentalDays);

            Console.WriteLine("\nBase Rental Amount: Rs. " + baseAmount);
            Console.WriteLine("Additional Charges: Rs. " + AdditionalCharges);
            Console.WriteLine("Discount (" + DiscountPercentage + "%): Rs. " + discount);
            Console.WriteLine("Taxable Amount: Rs. " + taxableAmount);
            Console.WriteLine("GST (18%): Rs. " + gst);

            Console.WriteLine("\nFinal Rental Amount: Rs. " + FinalRentalAmount);
            Console.WriteLine("========================================");
        }
    }
}
