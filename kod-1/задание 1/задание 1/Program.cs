BankAccount bank1 = new BankAccount("Иван", 0);
bank1.Deposit(1000);
bank1.PrintInfo();
BankAccount bank2 = new BankAccount("oleg", 100);
bank2.Withdraw(300);
bank2.PrintInfo();

class BankAccount
{
    public string Owner;
    public decimal Balance;
    public BankAccount(string owner, decimal balance)
    {
        Owner = owner;
        Balance = balance;
    }
    public void Deposit(decimal sum)
    {
        if (sum <= 0)
        {
            Console.WriteLine("Неверная сумма для пополнения.");
        }
        else
        {
            Balance += sum;
        }
    }
    public bool Withdraw(decimal sum)
    {
        if (Balance < sum)
        {
            Console.WriteLine("Недостаточно средств на счете.");
            return true;
        }
        else
        {
            Balance -= sum;
            return false;
        }
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Владелец счета: {Owner}, Баланс: {Balance}\n");
    }
}

