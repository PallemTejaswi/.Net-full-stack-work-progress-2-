
using System;

namespace VehicleRentalSystem
{
    public class Customer
    {
        // Auto-Implemented Properties
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }

        // Write-Only Property
        private string customerPin = "";

        public string CustomerPin
        {
            set
            {
                if (value != null &&
                    value.Length == 4 &&
                    int.TryParse(value, out _))
                {
                    customerPin = value;
                    Console.WriteLine("Customer PIN set successfully.");
                }
                else
                {
                    Console.WriteLine("Invalid PIN! Enter exactly 4 digits.");
                }
            }
        }

        // Constructor
        public Customer(string customerName, string customerEmail,
                        string phoneNumber)
        {
            CustomerName = customerName;
            CustomerEmail = customerEmail;
            PhoneNumber = phoneNumber;
        }

        // Named Arguments Method
        public static void RegisterCustomer(
            string customerName,
            string email,
            string phoneNumber,
            int age,
            string city)
        {
            Console.WriteLine("\nCustomer Registered Successfully!");
            Console.WriteLine("Name: " + customerName);
            Console.WriteLine("Email: " + email);
            Console.WriteLine("Phone: " + phoneNumber);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("City: " + city);
        }

        // Display Customer Details
        public void DisplayCustomerDetails()
        {
            Console.WriteLine("\nCustomer Name: " + CustomerName);
            Console.WriteLine("Email: " + CustomerEmail);
            Console.WriteLine("Phone: " + PhoneNumber);
        }
    }
}
