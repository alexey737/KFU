using System;
using System.Collections.Generic;
using System.Text;


namespace d;

public class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set; }
    public BankAccount(string owner, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(owner))
            throw new ArgumentException("Владелец не может быть без имени");
        if (initialBalance < 0)
            throw new ArgumentException("Начальный баланс должен быть не меньше 0");
        Owner = owner;
        Balance = initialBalance;
    }
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть положительной");
        Balance += amount;
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма снятия должна быть положительной");
        if (amount > Balance)
            throw new InsufficientFundsException(amount, Balance);
        Balance -= amount;
    }
    public void TransferTo(BankAccount target, decimal amount)
    {
        if (target == null)
            throw new ArgumentNullException(nameof(target));
        Withdraw(amount);
        target.Deposit(amount);
    }

    public override string ToString()
    {
        return $"Счет владельца {Owner}: баланс {Balance}";
    }

}