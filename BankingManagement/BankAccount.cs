
using System;
using System.Collections.Generic;

namespace BankingManagement
{
    public class BankAccount
    {
        // Instance Variables
        public long accountNumber;
        public string accountHolderName;
        public decimal balance;
        public string accountType;
        public int age;
        public char gender;
        public bool isActive;

        // Static Variables
        public static string bankName = "ABC Bank";
        public static int totalAccounts = 0;
        public static int totalTransactions = 0;
        private static int nextTransactionId = 1;

        // Constant Variables
        public const decimal MINIMUM_BALANCE = 500;
        public const decimal MAXIMUM_WITHDRAWAL = 25000;

        // Readonly Variable
        public readonly DateTime accountCreatedDate;

        // Transaction History
        public List<string> transactions = new List<string>();

        // Constructor
        public BankAccount()
        {
            accountCreatedDate = DateTime.Now;
            accountHolderName = "";
            accountType = "";
        }

        // Generate Transaction ID
        private static int GenerateTransactionId()
        {
            int id = nextTransactionId;
            nextTransactionId++;
            totalTransactions++;
            return id;
        }

        // Add Transaction Details
        private void AddTransaction(int id, string type, decimal amount, DateTime date)
        {
            transactions.Add(
                "Transaction ID : " + id +
                " | Type : " + type +
                " | Amount : Rs. " + amount +
                " | Date : " + date +
                " | Balance After Transaction : Rs. " + balance
            );
        }

        // Create Account
        public void CreateAccount()
        {
            Console.WriteLine("\n===== CREATE BANK ACCOUNT =====");

            Console.Write("Enter Account Number: ");
            long.TryParse(Console.ReadLine(), out accountNumber);

            Console.Write("Enter Account Holder Name: ");
            accountHolderName = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            int.TryParse(Console.ReadLine(), out age);

            Console.Write("Enter Gender (M/F): ");
            string genderInput = Console.ReadLine() ?? "M";
            gender = genderInput.Length > 0 ? genderInput[0] : 'M';

            Console.WriteLine("\nSelect Account Type:");
            Console.WriteLine("1. Savings Account");
            Console.WriteLine("2. Current Account");
            Console.WriteLine("3. Salary Account");

            Console.Write("Enter Choice: ");
            int.TryParse(Console.ReadLine(), out int choice);

            switch (choice)
            {
                case 1:
                    accountType = "Savings";
                    break;

                case 2:
                    accountType = "Current";
                    break;

                case 3:
                    accountType = "Salary";
                    break;

                default:
                    accountType = "Savings";
                    Console.WriteLine("Invalid choice. Savings Account selected.");
                    break;
            }

            Console.Write("Enter Initial Deposit: ");
            decimal.TryParse(Console.ReadLine(), out decimal amount);

            if (amount >= MINIMUM_BALANCE)
            {
                balance = amount;
                isActive = true;
                totalAccounts++;

                int id = GenerateTransactionId();
                AddTransaction(id, "Initial Deposit", amount, DateTime.Now);

                Console.WriteLine("Account Created Successfully!");
            }
            else
            {
                Console.WriteLine("Minimum deposit must be Rs. 500.");
                isActive = false;
            }
        }

        // Display Account Details
        public void DisplayAccountDetails()
        {
            Console.WriteLine("\n========== BANK ACCOUNT DETAILS ==========");

            if (isActive)
            {
                Console.WriteLine("Bank Name      : " + bankName);
                Console.WriteLine("Account Number : " + accountNumber);
                Console.WriteLine("Account Holder : " + accountHolderName);
                Console.WriteLine("Age            : " + age);
                Console.WriteLine("Gender         : " + gender);
                Console.WriteLine("Account Type   : " + accountType);
                Console.WriteLine("Balance        : Rs. " + balance);
                Console.WriteLine("Account Status : Active");
                Console.WriteLine("Created Date   : " + accountCreatedDate);
                Console.WriteLine("Customer Type  : " + GetCustomerCategory());
            }
            else
            {
                Console.WriteLine("Account is inactive.");
            }
        }

        // Get Customer Category
        public string GetCustomerCategory()
        {
            if (balance >= 100000)
                return "Platinum";
            else if (balance >= 50000)
                return "Gold";
            else if (balance >= 10000)
                return "Silver";
            else
                return "Regular";
        }

        // Deposit
        public void Deposit(decimal amount)
        {
            if (!isActive)
            {
                Console.WriteLine("Account is inactive.");
                return;
            }

            if (amount > 0)
            {
                balance += amount;

                int id = GenerateTransactionId();
                AddTransaction(id, "Deposit", amount, DateTime.Now);

                Console.WriteLine("Deposit Successful!");
                Console.WriteLine("Updated Balance: Rs. " + balance);
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        // Withdraw
        public void Withdraw(decimal amount)
        {
            if (!isActive)
            {
                Console.WriteLine("Account is inactive.");
                return;
            }

            if (amount > 0)
            {
                if (amount <= MAXIMUM_WITHDRAWAL)
                {
                    if (balance - amount >= MINIMUM_BALANCE)
                    {
                        balance -= amount;

                        int id = GenerateTransactionId();
                        AddTransaction(id, "Withdrawal", amount, DateTime.Now);

                        Console.WriteLine("Withdrawal Successful!");
                        Console.WriteLine("Remaining Balance: Rs. " + balance);
                    }
                    else
                    {
                        Console.WriteLine("Insufficient Balance.");
                    }
                }
                else
                {
                    Console.WriteLine("Maximum withdrawal limit is Rs. 25000.");
                }
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount.");
            }
        }

        // Check Balance
        public decimal CheckBalance()
        {
            if (isActive)
            {
                Console.WriteLine("Current Balance: Rs. " + balance);
                return balance;
            }

            Console.WriteLine("Account is inactive.");
            return 0;
        }

        // Display Transactions
        public void DisplayTransactions()
        {
            Console.WriteLine("\n========== TRANSACTION HISTORY ==========");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions available.");
            }
            else
            {
                foreach (string transaction in transactions)
                {
                    Console.WriteLine("-----------------------------------------");
                    Console.WriteLine(transaction);
                }
            }
        }

        // Calculate Interest
        public decimal CalculateInterest()
        {
            decimal interestRate = accountType switch
            {
                "Savings" => 4.0m,
                "Current" => 0.0m,
                "Salary" => 3.5m,
                _ => 0.0m
            };

            decimal interest = balance * interestRate / 100;

            Console.WriteLine("\nInterest Rate: " + interestRate + "%");
            Console.WriteLine("Annual Interest: Rs. " + interest);

            return interest;
        }

        // Transfer Amount
        public void TransferAmount(BankAccount receiver, decimal amount)
        {
            if (!isActive || !receiver.isActive)
            {
                Console.WriteLine("Both accounts must be active.");
                return;
            }

            if (ReferenceEquals(this, receiver))
            {
                Console.WriteLine("Cannot transfer to the same account.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Invalid transfer amount.");
                return;
            }

            if (balance - amount >= MINIMUM_BALANCE)
            {
                balance -= amount;
                receiver.balance += amount;

                int id = GenerateTransactionId();
                DateTime date = DateTime.Now;

                AddTransaction(id, "Transfer Sent", amount, date);
                receiver.AddTransaction(id, "Transfer Received", amount, date);

                Console.WriteLine("Transfer Successful!");
                Console.WriteLine("Sender Balance: Rs. " + balance);
                Console.WriteLine("Receiver Balance: Rs. " + receiver.balance);
            }
            else
            {
                Console.WriteLine("Insufficient Balance.");
                Console.WriteLine("Minimum Rs. 500 must be maintained.");
            }
        }

        // Pass by Value
        public static decimal CalculateAnnualInterest(
            decimal balance, decimal interestRate)
        {
            decimal interest = balance * interestRate / 100;

            Console.WriteLine("\nOriginal Balance: Rs. " + balance);
            Console.WriteLine("Interest Rate: " + interestRate + "%");
            Console.WriteLine("Interest Amount: Rs. " + interest);

            return interest;
        }

        // Ref Parameter
        public static void UpdateBalance(ref decimal balance, decimal amount)
        {
            balance += amount;
        }

        // Out Parameters
        public static void CalculateLoanDetails(
            decimal loanAmount,
            decimal interestRate,
            int years,
            out decimal totalInterest,
            out decimal totalRepayment,
            out decimal monthlyInstallment)
        {
            totalInterest = (loanAmount * interestRate * years) / 100;
            totalRepayment = loanAmount + totalInterest;
            monthlyInstallment = totalRepayment / (years * 12);
        }
    }
}
