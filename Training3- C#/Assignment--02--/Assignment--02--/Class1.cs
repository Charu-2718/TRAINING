namespace BankSystem
{
    public interface IAccount
    {
        void Deposit(decimal amount, string description = "deposit");
        void Withdraw(decimal amount, string description = "withdraw");
        void TransferTo(BankAccount targetAccount, decimal amount);
        decimal CalculateInterest();
        void PrintStatement();
        void ShowTransactionHistory();
    }

    // New interface for multiple inheritance
    public interface ILoggable
    {
        void Log(string message);
    }

    public class Transaction
    {
        public string Description { get; }
        public decimal Amount { get; }

        public Transaction(string description, decimal amount)
        {
            Description = description;
            Amount = amount;
        }
    }

    public class BankAccount : IAccount, ILoggable 
    {
        public string AccountHolder { get; set; }
        public string AccountType { get; }
        public decimal Balance { get; private set; }
        private List<Transaction> transactions = new List<Transaction>();

        public BankAccount(string holder, string accountType)
        {
            AccountHolder = holder;
            AccountType = accountType;
            Balance = 0;
        }

        public void Deposit(decimal amount, string description = "deposit")
        {
            if (amount <= 0) return;

            Balance += amount;
            transactions.Add(new Transaction(description, amount));
        }

        public void Withdraw(decimal amount, string description = "withdraw")
        {
            if (amount <= 0 || amount > Balance) return;

            Balance -= amount;
            transactions.Add(new Transaction(description, amount));
        }

        public void TransferTo(BankAccount targetAccount, decimal amount)
        {
            if (amount <= 0 || amount > Balance) return;

            this.Withdraw(amount, $"transfer to {targetAccount.AccountHolder}");
            targetAccount.Deposit(amount, $"transfer from {this.AccountHolder}");
        }

        public decimal CalculateInterest()
        {
            decimal rate = (AccountType.ToLower() == "savings") ? 0.04m : 0.01m;
            decimal interest = Balance * rate;
            Deposit(interest, "interest");
            return interest;
        }

        public void PrintStatement()
        {
            Console.WriteLine($"\n--- Statement for {AccountHolder} ({AccountType}) ---");
            foreach (var t in transactions)
            {
                Console.WriteLine($"{t.Description} : {t.Amount}");
            }
            Console.WriteLine($"Current Balance: {Balance}");
        }

        public void ShowTransactionHistory()
        {
            Console.WriteLine($"\nTransaction History for {AccountHolder}:");
            foreach (var t in transactions)
            {
                Console.WriteLine($"{t.Description} : {t.Amount}");
            }
        }

        public void UpdateAccountHolderName(string newName)
        {
            if (!string.IsNullOrWhiteSpace(newName))
            {
                AccountHolder = newName;
            }
        }

        public void Log(string message)
        {
            Console.WriteLine($" {DateTime.Now}: {message}");
        }
    }
}
