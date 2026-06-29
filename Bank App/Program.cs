namespace Bank_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Bank App!");
            Dictionary<int, BankAccount> Accounts = new Dictionary<int, BankAccount>();
            bool KeepRunning = true;

            while (KeepRunning)
            {
                Console.WriteLine("\n\nSelect an option:");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Exit");
                Console.WriteLine("--------------------");

                string Choose = Console.ReadLine();
                switch (Choose)
                {
                    case "1":
                        CreateAccount(Accounts);
                        break;

                    case "2":
                        Deposit(Accounts);
                        break;

                    case "3":
                        Withdraw(Accounts);
                        break;

                    case "4":
                        CheckBalance(Accounts);
                        break;

                    case "5":
                        KeepRunning = false;
                        Console.WriteLine("Thank you for using the Bank App!");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
        class BankAccount
        {
            public int AccountNumber { get; set; }
            public string Name { get; set; }
            public double Balance { get; set; }


            public BankAccount(int AccountNumber, string Name, double initialDeposit)
            {
                this.AccountNumber = AccountNumber;
                this.Name = Name;
                this.Balance = initialDeposit;
            }

            public void Deposit(double amount)
            {
                Balance += amount;
            }

            public bool Withdraw(double amount)
            {
                if (amount <= Balance)
                {
                    Balance -= amount;
                    return true;
                }
                return false;
            }

        }

        static double GetValidAmount()
        {
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double amount) && amount > 0)
                {
                    return amount;
                }
                else
                {
                    Console.WriteLine("Invalid amount. Please enter a positive number.");
                }
            }
        }

        static int GetValidAccountNumber(Dictionary<int, BankAccount> Accounts)
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int accountNumber) && Accounts.ContainsKey(accountNumber))
                {
                    return accountNumber;
                }
                else
                {
                    Console.WriteLine("Invalid account number. Please enter a valid account number.");
                }
            }
        }

        static void CreateAccount(Dictionary<int, BankAccount> Accounts)
        {
            Console.Write("Enter your Name: ");
            string Name = Console.ReadLine();
            Console.Write("Enter Your Initial Deposit: ");
            double initialDeposit = GetValidAmount();

            int AccountNumber = Accounts.Count + 1;
            Accounts[AccountNumber] = new BankAccount(AccountNumber, Name, initialDeposit);

            Console.WriteLine($"Account created successfully with Account Number: {AccountNumber}");
        }

        static void Deposit(Dictionary<int, BankAccount> Accounts)
        {
            Console.Write("Enter Account Number: ");
            int AccountNumber = GetValidAccountNumber(Accounts);

            Console.Write("Enter The Amount To Deposit: ");
            double amount = GetValidAmount();

            Accounts[AccountNumber].Deposit(amount);
            Console.WriteLine($"Deposit successful. New balance: {Accounts[AccountNumber].Balance}");
        }

        static void Withdraw(Dictionary<int, BankAccount> Accounts)
        {
            Console.Write("Enter Account Number: ");
            int AccountNumber = GetValidAccountNumber(Accounts);

            Console.Write("Enter The Amount To Withdraw: ");
            double amount = GetValidAmount();

            if (Accounts[AccountNumber].Withdraw(amount))
            {
                Console.WriteLine($"Withdrawal successful. New balance: {Accounts[AccountNumber].Balance}");
            }
            else
            {
                Console.WriteLine("Withdrawal failed. Insufficient funds.");
            }
        }

        static void CheckBalance(Dictionary<int, BankAccount> Accounts)
        {
            Console.Write("\nEnter Account Number: ");
            int AccountNumber = GetValidAccountNumber(Accounts);

            Console.WriteLine($"Account Holder {Accounts[AccountNumber].Name}");
            Console.WriteLine($"Account Balance: {Accounts[AccountNumber].Balance}");
        }
    }
}

