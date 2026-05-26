using System;
using System.Collections.Generic;

namespace banking_app_final
{
    class BankAccount
    {
     
        public string BankName { get; set; }
        public string AccountHolder { get; set; }
        public string AccountNumber { get; set; }


        public decimal Balance { get; private set; }

      
        private List<string> transactions = new List<string>();

        
        public BankAccount(string bankName,
                           string accountHolder,
                           string accountNumber,
                           decimal balance)
        {
            BankName = bankName;
            AccountHolder = accountHolder;
            AccountNumber = accountNumber;
            Balance = balance;
        }

       
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;

                transactions.Add("Deposited: " +
                                 amount.ToString("F2"));

                Console.WriteLine("Deposit successful!");
                Console.WriteLine("New Balance: " +
                                  Balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }
        }

        
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;

                transactions.Add("Withdrawn: " +
                                 amount.ToString("F2"));

                Console.WriteLine("Withdrawal successful!");
                Console.WriteLine("New Balance is: " +
                                  Balance.ToString("F2"));

                return true;
            }
            else
            {
                Console.WriteLine("Insufficient balance or invalid amount!");
                return false;
            }
        }

        public void ShowAccountDetails()
        {
            Console.WriteLine("==========ACCOUNT DETAILS ========");
            Console.WriteLine("Bank Name      : " + BankName);
            Console.WriteLine("Account Holder : " + AccountHolder);
            Console.WriteLine("Account Number : " + AccountNumber);
            Console.WriteLine("Balance        : " +
                              Balance.ToString("F2"));
        }

        public void ShowTransactions()
        {
            Console.WriteLine("\n===== TRANSACTION HISTORY =====");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
            }
            else
            {
                foreach (string item in transactions)
                {
                    Console.WriteLine(item);
                }
            }
        }
    }

    
    internal class Program
    {
        
        static void ShowWelcome(string name)
        {
            Console.WriteLine("\nWelcome " + name);
        }

        
        static void ShowMenu()
        {
            Console.WriteLine("\n=============== MENU ===============");
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Transaction History");
            Console.WriteLine("6. Exit");
        }

        
        static void Main(string[] args)
        {
            string bankName = "HNB Bank";
            string accountHolder;
            string accountNumber = "12345678";
            decimal balance;

            
            Console.Write("Enter your name: ");
            accountHolder = Console.ReadLine();

            Console.Write("Enter opening balance: ");

            
            while (!decimal.TryParse(Console.ReadLine(), out balance)
                   || balance < 0)
            {
                Console.Write("Invalid amount! Enter again: ");
            }

            
            BankAccount account = new BankAccount(
                bankName,
                accountHolder,
                accountNumber,
                balance
            );

            
            ShowWelcome(accountHolder);

            bool running = true;

            while (running)
            {
                Console.Clear();

                account.ShowAccountDetails();

              
                ShowMenu();

                Console.Write("\nChoose option: ");

                int option;

                
                if (!int.TryParse(Console.ReadLine(), out option))
                {
                    Console.WriteLine("Invalid menu option!");

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1:

                        
                        Console.WriteLine(
                            "\n===== ACCOUNT INFORMATION =====");

                        account.ShowAccountDetails();
                        break;

                    case 2:

                      
                        Console.WriteLine(
                            "\nCurrent Balance: " +
                            account.Balance.ToString("F2"));

                        break;

                    case 3:

                        
                        Console.Write(
                            "\nEnter deposit amount: ");

                        decimal deposit;

                        if (decimal.TryParse(Console.ReadLine(),
                                             out deposit))
                        {
                            account.Deposit(deposit);
                        }
                        else
                        {
                            Console.WriteLine(
                                "Invalid money value!");
                        }

                        break;

                    case 4:

                        
                        Console.Write(
                            "\nEnter withdrawal amount: ");

                        decimal withdraw;

                        if (decimal.TryParse(Console.ReadLine(),
                                             out withdraw))
                        {
                            account.Withdraw(withdraw);
                        }
                        else
                        {
                            Console.WriteLine(
                                "Invalid money value!");
                        }

                        break;

                    case 5:

                        account.ShowTransactions();

                        break;

                    case 6:

                        
                        Console.WriteLine(
                            "Thank you for using the Banking App.");

                        running = false;
                        break;

                    default:

                        
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                
                if (running)
                {
                    Console.WriteLine(
                        "\nPress any key to continue...");

                    Console.ReadKey();
                }
            }
        }
    }
}