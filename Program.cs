using System;

class BankAccount
{
    private string accountNumber;
    private double balance;

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
        }
    }

    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit successful: " + amount);
        }
        else
        {
            Console.WriteLine("Invalid deposit amount!");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful: " + amount);
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount!");
        }
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("ACC101", 5000);

        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

        account.Deposit(2000);
        account.Withdraw(1500);

        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}