
using System;
using VehicleRentalSystem;

class Program
{
    static RentalService rentalService = new RentalService();

    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("     VEHICLE RENTAL MANAGEMENT SYSTEM");
        Console.WriteLine("========================================");

        InitializeVehicles();

        Vehicle.DisplayCompanyDetails();

        RentalConfiguration configuration =
            RentalConfiguration.CreateConfiguration();

        configuration.DisplayConfiguration();

        DemonstrateConstructors();
        DemonstrateTypeCasting();
        DemonstrateMethodParameters();
        DemonstrateMethodOverloading();

        Customer.RegisterCustomer(
            customerName: "Tejaswi",
            email: "tejaswi@gmail.com",
            phoneNumber: "9876543210",
            age: 21,
            city: "Gudlavalleru"
        );

        Customer customer = new Customer(
            "Tejaswi",
            "tejaswi@gmail.com",
            "9876543210"
        );

        customer.CustomerPin = "1234";
        customer.DisplayCustomerDetails();

        while (true)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Display All Vehicles");
            Console.WriteLine("3. Display Available Vehicles");
            Console.WriteLine("4. Register Customer");
            Console.WriteLine("5. Search Vehicle");
            Console.WriteLine("6. Book Vehicle");
            Console.WriteLine("7. Return Vehicle");
            Console.WriteLine("8. Calculate Bill");
            Console.WriteLine("9. Booking History");
            Console.WriteLine("10. Display Statistics");
            Console.WriteLine("11. Exit");

            Console.Write("\nEnter your choice: ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty.");
                continue;
            }

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddVehicle();
                    break;

                case 2:
                    rentalService.DisplayAllVehicles();
                    break;

                case 3:
                    rentalService.DisplayAvailableVehicles();
                    break;

                case 4:
                    RegisterCustomer();
                    break;

                case 5:
                    SearchVehicle();
                    break;

                case 6:
                    BookVehicle();
                    break;

                case 7:
                    ReturnVehicle();
                    break;

                case 8:
                    CalculateBill();
                    break;

                case 9:
                    Console.WriteLine(
                        "\n========== BOOKING HISTORY ==========");

                    rentalService.DisplayBookingHistory();

                    Console.WriteLine(
                        "\nPress Enter to return to Main Menu...");

                    Console.ReadLine();
                    break;

                case 10:
                    Console.WriteLine(
                        "\n========== VEHICLE STATISTICS ==========");

                    Vehicle.DisplayStatistics();

                    Console.WriteLine(
                        "\nPress Enter to return to Main Menu...");

                    Console.ReadLine();
                    break;

                case 11:
                    Console.WriteLine(
                        "\nThank you for using Vehicle Rental System!");
                    return;

                default:
                    Console.WriteLine(
                        "Invalid choice. Please select 1 to 11.");
                    break;
            }
        }
    }

    // Initialize Vehicles
    static void InitializeVehicles()
    {
        rentalService.AddVehicle(new Car(
            101, "Swift", 1500, "TN01AB1234",
            5, "Petrol", true));

        rentalService.AddVehicle(new Car(
            102, "Honda City", 2500, "TN02CD5678",
            5, "Diesel", true));

        rentalService.AddVehicle(new Bike(
            103, "Royal Enfield", 800, "AP03EF1234",
            350, true, 35m));

        rentalService.AddVehicle(new Bike(
            104, "Pulsar", 600, "AP04GH5678",
            150, true, 45m));

        rentalService.AddVehicle(new Truck(
            105, "Tata Truck", 5000, "AP05IJ1234",
            10, 6, 10000m));

        rentalService.AddVehicle(new Truck(
            106, "Ashok Leyland", 6000, "AP06KL5678",
            15, 10, 15000m));

        Console.WriteLine("\nSample vehicles added successfully!");
    }

    // Add Vehicle
    static void AddVehicle()
    {
        Console.WriteLine("\n1. Car");
        Console.WriteLine("2. Bike");
        Console.WriteLine("3. Truck");

        Console.Write("Select vehicle type: ");

        if (!int.TryParse(Console.ReadLine(), out int type))
        {
            Console.WriteLine("Invalid vehicle type.");
            return;
        }

        Console.Write("Enter Vehicle ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
            return;

        Console.Write("Enter Vehicle Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter Rental Price Per Day: ");

        if (!decimal.TryParse(
            Console.ReadLine(), out decimal price))
            return;

        Console.Write("Enter Registration Number: ");
        string registration = Console.ReadLine() ?? "";

        Vehicle vehicle;

        switch (type)
        {
            case 1:
                Console.Write("Enter Number of Seats: ");

                if (!int.TryParse(Console.ReadLine(), out int seats))
                    return;

                Console.Write("Enter Fuel Type: ");
                string fuel = Console.ReadLine() ?? "Petrol";

                Console.Write("Is AC Available? (true/false): ");

                bool ac = bool.TryParse(
                    Console.ReadLine(), out bool acValue) && acValue;

                vehicle = new Car(
                    id, name, price, registration,
                    seats, fuel, ac);
                break;

            case 2:
                Console.Write("Enter Engine Capacity: ");

                if (!int.TryParse(Console.ReadLine(), out int engine))
                    return;

                Console.Write("Helmet Available? (true/false): ");

                bool helmet = bool.TryParse(
                    Console.ReadLine(), out bool helmetValue) && helmetValue;

                Console.Write("Enter Mileage: ");

                if (!decimal.TryParse(
                    Console.ReadLine(), out decimal mileage))
                    return;

                vehicle = new Bike(
                    id, name, price, registration,
                    engine, helmet, mileage);
                break;

            case 3:
                Console.Write("Enter Loading Capacity: ");

                if (!int.TryParse(Console.ReadLine(), out int capacity))
                    return;

                Console.Write("Enter Number of Wheels: ");

                if (!int.TryParse(Console.ReadLine(), out int wheels))
                    return;

                Console.Write("Enter Maximum Load: ");

                if (!decimal.TryParse(
                    Console.ReadLine(), out decimal load))
                    return;

                vehicle = new Truck(
                    id, name, price, registration,
                    capacity, wheels, load);
                break;

            default:
                Console.WriteLine("Invalid vehicle type.");
                return;
        }

        rentalService.AddVehicle(vehicle);
    }

    // Register Customer
    static void RegisterCustomer()
    {
        Console.Write("\nEnter Customer Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine() ?? "";

        Customer customer = new Customer(name, email, phone);

        Console.Write("Enter 4-digit PIN: ");
        customer.CustomerPin = Console.ReadLine() ?? "";

        customer.DisplayCustomerDetails();
    }

    // Search Vehicle
    static void SearchVehicle()
    {
        Console.WriteLine("\n1. Search by ID");
        Console.WriteLine("2. Search by Name");
        Console.WriteLine("3. Search by Price");

        Console.Write("Enter choice: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
            return;

        switch (choice)
        {
            case 1:
                Console.Write("Enter Vehicle ID: ");

                if (int.TryParse(Console.ReadLine(), out int id))
                    rentalService.SearchVehicle(id, "");
                break;

            case 2:
                Console.Write("Enter Vehicle Name: ");
                string name = Console.ReadLine() ?? "";

                rentalService.SearchVehicle(0, name);
                break;

            case 3:
                Console.Write("Enter Maximum Price: ");

                if (decimal.TryParse(
                    Console.ReadLine(), out decimal price))
                {
                    rentalService.SearchVehicle(0, "", price);
                }
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }

    // Book Vehicle
    static void BookVehicle()
    {
        Console.Write("\nEnter Vehicle ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
            return;

        Console.Write("Enter Customer Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter Customer Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine() ?? "";

        Console.Write("Enter Rental Days: ");

        if (!int.TryParse(Console.ReadLine(), out int days))
            return;

        Customer customer = new Customer(name, email, phone);

        rentalService.BookVehicle(id, customer, days);
    }

    // Return Vehicle
    static void ReturnVehicle()
    {
        Console.Write("\nEnter Vehicle ID to return: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            rentalService.ReturnVehicle(id);
        }
        else
        {
            Console.WriteLine("Invalid Vehicle ID.");
        }
    }

    // Calculate Bill
    static void CalculateBill()
    {
        Console.Write("Enter Daily Rental Price: ");

        if (!decimal.TryParse(
            Console.ReadLine(), out decimal price))
            return;

        Console.Write("Enter Number of Days: ");

        if (!int.TryParse(Console.ReadLine(), out int days))
            return;

        if (!Vehicle.ValidateRentalDays(days))
        {
            Console.WriteLine("Invalid rental days.");
            return;
        }

        decimal total = price * days;
        decimal gst = Vehicle.CalculateGST(total);
        decimal finalAmount = total + gst;

        Console.WriteLine("\n========== RENTAL BILL ==========");
        Console.WriteLine("Base Amount: " + total);
        Console.WriteLine("GST: " + gst);
        Console.WriteLine("Final Amount: " + finalAmount);
    }

    // Constructor Demonstration
    static void DemonstrateConstructors()
    {
        Console.WriteLine("\n========== CONSTRUCTOR DEMO ==========");

        Vehicle vehicle1 = new Vehicle();
        Vehicle vehicle2 = new Vehicle(201, "Demo Vehicle");
        Vehicle vehicle3 = new Vehicle(202, "Test Vehicle", 1000);
        Vehicle vehicle4 = new Vehicle(vehicle3);

        vehicle2.DisplayVehicleDetails();
        vehicle3.DisplayVehicleDetails();
        vehicle4.DisplayVehicleDetails();
    }

    // Type Casting Demonstration
    static void DemonstrateTypeCasting()
    {
        Console.WriteLine("\n========== TYPE CASTING DEMO ==========");

        byte smallNumber = 10;
        int number = smallNumber;

        int integerValue = 100;
        double doubleValue = integerValue;

        Console.WriteLine("Implicit byte to int: " + number);
        Console.WriteLine("Implicit int to double: " + doubleValue);

        double amount = 1250.75;
        int convertedAmount = (int)amount;

        Console.WriteLine("Explicit double to int: " + convertedAmount);

        Vehicle vehicle = new Car(
            301, "Casting Car", 1500, "AP01AA1111",
            5, "Petrol", true);

        Car? car = vehicle as Car;

        if (car != null)
        {
            Console.WriteLine("Downcasting successful.");
            car.DisplayVehicleDetails();
        }
    }

    // Method Parameters Demonstration
    static void DemonstrateMethodParameters()
    {
        Console.WriteLine("\n========== METHOD PARAMETERS DEMO ==========");

        decimal totalAmount;

        RentalService.CalculateRentalBill(
            1000, 5, out totalAmount);

        Console.WriteLine("Total Bill: " + totalAmount);

        decimal price = 1500;

        RentalService.DisplayRentalPrice(in price);

        decimal additionalCharges =
            RentalService.CalculateTotalAdditionalCharges(
                100, 200, 300);

        Console.WriteLine("Additional Charges: " + additionalCharges);
    }

    // Method Overloading Demonstration
    static void DemonstrateMethodOverloading()
    {
        Console.WriteLine("\n========== METHOD OVERLOADING DEMO ==========");

        rentalService.CalculateBill(1000);
        rentalService.CalculateBill(1000, 5);
        rentalService.CalculateBill(1000, 5, 10);

        RentalService.DisplayMessage();
    }
}
