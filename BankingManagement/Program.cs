
using System;
using System.Collections.Generic;

namespace BankingManagement
{
    class Program
    {
        static List<BankAccount> accounts = new List<BankAccount>();
        static Dictionary<long, int> accountPins = new Dictionary<long, int>();

        static void Main(string[] args)
        {
            int choice = 0;

            Console.WriteLine("Welcome to ABC Banking Management System!");

            do
            {
                // Display menu without clearing the screen
                DisplayBankName();
                DisplayMenu();

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        CreateNewAccount();
                        break;

                    case 2:
                        DepositAmount();
                        break;

                    case 3:
                        WithdrawAmount();
                        break;

                    case 4:
                        CheckAccountBalance();
                        break;

                    case 5:
                        DisplayAccountDetails();
                        break;

                    case 6:
                        DisplayTransactionHistory();
                        break;

                    case 7:
                        CalculateAccountInterest();
                        break;

                    case 8:
                        TransferMoney();
                        break;

                    case 9:
                        DisplayBankStatistics();
                        DemonstrateParameters();
                        break;

                    case 10:
                        Console.WriteLine("Thank you for using ABC Bank!");
                        break;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }

                if (choice != 10)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }

            } while (choice != 10);

            Console.WriteLine("\nApplication closed successfully.");
        }

        // Display Bank Name
        static void DisplayBankName()
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine("       " + BankAccount.bankName);
            Console.WriteLine("    BANKING MANAGEMENT SYSTEM");
            Console.WriteLine("====================================");
        }

        // Display Menu
        static void DisplayMenu()
        {
            Console.WriteLine("\n1. Create Bank Account");
            Console.WriteLine("2. Deposit Amount");
            Console.WriteLine("3. Withdraw Amount");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. Display Account Details");
            Console.WriteLine("6. Display Transaction History");
            Console.WriteLine("7. Calculate Interest");
            Console.WriteLine("8. Transfer Amount");
            Console.WriteLine("9. Display Bank Statistics");
            Console.WriteLine("10. Exit");
        }

        // Validate Account Number
        static bool ValidateAccountNumber(long number)
        {
            return number > 0;
        }

        // Create New Account
        static void CreateNewAccount()
        {
            BankAccount account = new BankAccount();

            account.CreateAccount();

            if (!account.isActive ||
                !ValidateAccountNumber(account.accountNumber))
            {
                Console.WriteLine("Account creation failed.");
                return;
            }

            foreach (BankAccount existingAccount in accounts)
            {
                if (existingAccount.accountNumber == account.accountNumber)
                {
                    Console.WriteLine("Account number already exists.");
                    BankAccount.totalAccounts--;
                    return;
                }
            }

            Console.Write("Create a 4-digit account PIN: ");

            if (!int.TryParse(Console.ReadLine(), out int pin) ||
                pin < 1000 || pin > 9999)
            {
                Console.WriteLine("Invalid PIN. Account not added.");
                account.isActive = false;
                BankAccount.totalAccounts--;
                return;
            }

            accounts.Add(account);
            accountPins.Add(account.accountNumber, pin);

            Console.WriteLine("Account successfully added!");
        }

        // Find Account
        static BankAccount? FindAccount()
        {
            Console.Write("Enter Account Number: ");

            if (!long.TryParse(Console.ReadLine(), out long number))
            {
                Console.WriteLine("Invalid account number.");
                return null;
            }

            foreach (BankAccount account in accounts)
            {
                if (account.accountNumber == number)
                {
                    return account;
                }
            }

            Console.WriteLine("Account not found.");
            return null;
        }

        // Verify PIN
        static bool VerifyPin(BankAccount account)
        {
            int attempts = 0;

            while (attempts < 3)
            {
                Console.Write("Enter Account PIN: ");

                if (int.TryParse(Console.ReadLine(), out int pin))
                {
                    if (accountPins[account.accountNumber] == pin)
                    {
                        Console.WriteLine("PIN verified successfully.");
                        return true;
                    }
                }

                attempts++;

                Console.WriteLine("Incorrect PIN. Attempts remaining: " +
                    (3 - attempts));
            }

            Console.WriteLine("Account Temporarily Locked.");
            return false;
        }

        // Deposit Amount
        static void DepositAmount()
        {
            BankAccount? account = FindAccount();

            if (account == null || !VerifyPin(account))
                return;

            Console.Write("How many deposit amounts do you want to process? ");

            if (!int.TryParse(Console.ReadLine(), out int count) ||
                count <= 0)
            {
                Console.WriteLine("Invalid count.");
                return;
            }

            for (int i = 1; i <= count; i++)
            {
                Console.Write("Enter deposit amount " + i + ": ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal amount)
                    || amount <= 0)
                {
                    Console.WriteLine("Invalid amount. Skipping this amount.");
                    continue;
                }

                account.Deposit(amount);
            }
        }

        // Withdraw Amount
        static void WithdrawAmount()
        {
            BankAccount? account = FindAccount();

            if (account == null || !VerifyPin(account))
                return;

            Console.Write("Enter withdrawal amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                account.Withdraw(amount);
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        // Check Balance
        static void CheckAccountBalance()
        {
            BankAccount? account = FindAccount();

            if (account == null || !VerifyPin(account))
                return;

            account.CheckBalance();
        }

        // Display Account Details
        static void DisplayAccountDetails()
        {
            BankAccount? account = FindAccount();

            if (account == null || !VerifyPin(account))
                return;

            account.DisplayAccountDetails();
        }

        // Display Transaction History
        static void DisplayTransactionHistory()
        {
            BankAccount? account = FindAccount();

            if (account == null || !VerifyPin(account))
                return;

            account.DisplayTransactions();
        }

        // Calculate Interest
        static void CalculateAccountInterest()
        {
            BankAccount? account = FindAccount();

            if (account == null || !VerifyPin(account))
                return;

            account.CalculateInterest();

            Console.WriteLine("\n===== NEXT 5 YEARS PROJECTION =====");

            decimal projectedBalance = account.balance;

            decimal rate = account.accountType switch
            {
                "Savings" => 4.0m,
                "Current" => 0.0m,
                "Salary" => 3.5m,
                _ => 0.0m
            };

            for (int year = 1; year <= 5; year++)
            {
                projectedBalance =
                    projectedBalance + (projectedBalance * rate / 100);

                Console.WriteLine("Year " + year +
                    " Balance: Rs. " + projectedBalance);
            }
        }

        // Transfer Money
        static void TransferMoney()
        {
            BankAccount? sender = FindAccount();

            if (sender == null || !VerifyPin(sender))
                return;

            Console.Write("Enter Receiver Account Number: ");

            if (!long.TryParse(Console.ReadLine(), out long receiverNumber))
            {
                Console.WriteLine("Invalid receiver account number.");
                return;
            }

            BankAccount? receiver = null;

            foreach (BankAccount account in accounts)
            {
                if (account.accountNumber == receiverNumber)
                {
                    receiver = account;
                    break;
                }
            }

            if (receiver == null)
            {
                Console.WriteLine("Receiver account not found.");
                return;
            }

            Console.Write("Enter Transfer Amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                sender.TransferAmount(receiver, amount);
            }
            else
            {
                Console.WriteLine("Invalid transfer amount.");
            }
        }

        // Display Bank Statistics
        static void DisplayBankStatistics()
        {
            Console.WriteLine("\n========== BANK STATISTICS ==========");

            Console.WriteLine("Bank Name: " + BankAccount.bankName);
            Console.WriteLine("Total Accounts: " + BankAccount.totalAccounts);
            Console.WriteLine("Total Transactions: " +
                BankAccount.totalTransactions);

            Console.WriteLine("=====================================");

            // Console.Read demonstration
            Console.Write("\nEnter a character: ");

            int character = Console.Read();

            Console.WriteLine("Integer value of character: " + character);

            Console.ReadLine();
        }

        // Demonstrate Value, Ref and Out Parameters
        static void DemonstrateParameters()
        {
            Console.WriteLine("\n===== METHOD PARAMETERS =====");

            // Pass by Value
            decimal originalBalance = 10000;

            BankAccount.CalculateAnnualInterest(originalBalance, 4);

            Console.WriteLine("Original Balance After Method: Rs. " +
                originalBalance);

            // Ref Parameter
            decimal balance = 5000;

            Console.WriteLine("\nBefore Update: Rs. " + balance);

            BankAccount.UpdateBalance(ref balance, 2000);

            Console.WriteLine("After Update: Rs. " + balance);

            // Out Parameters
            BankAccount.CalculateLoanDetails(
                100000,
                10,
                2,
                out decimal totalInterest,
                out decimal totalRepayment,
                out decimal monthlyInstallment
            );

            Console.WriteLine("\nLoan Details:");
            Console.WriteLine("Total Interest: Rs. " + totalInterest);
            Console.WriteLine("Total Repayment: Rs. " + totalRepayment);
            Console.WriteLine("Monthly Installment: Rs. " +
                monthlyInstallment);
        }
    }
}
