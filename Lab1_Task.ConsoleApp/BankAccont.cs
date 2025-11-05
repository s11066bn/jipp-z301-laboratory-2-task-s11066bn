using System;
using System.Collections.Generic;

namespace Lab1_Task.ConsoleApp
{
    public class BankAccount
    {
        private decimal _balance;
        private bool _isActive;
        private decimal _withdrawnToday;
        private DateTime _withdrawnDate = DateTime.UtcNow.Date;

        public string AccountNumber { get; init; }
        public Customer Owner { get; init; }
        public decimal Balance
        {
            get => _balance;
            private set => _balance = value;
        }
        public string Currency { get; init; }
        public bool IsActive
        {
            get => _isActive;
            private set => _isActive = value;
        }

        public DateTime OpenedAt { get; init; } = DateTime.UtcNow;
        public decimal DailyWithdrawLimit { get; set; } = 5000m;
        public decimal OverdraftLimit { get; set; } = 0m;
        public List<Transaction> Transactions { get; } = new();

        public BankAccount(string accountNumber, Customer owner, string currency,
                           decimal initialBalance = 0m,
                           decimal dailyWithdrawLimit = 5000m,
                           decimal overdraftLimit = 0m)
        {
            if (string.IsNullOrWhiteSpace(accountNumber)) throw new ArgumentException("AccountNumber empty.");
            if (accountNumber.Trim().Length < 4) throw new ArgumentException("AccountNumber too short.");
            if (owner is null) throw new ArgumentNullException(nameof(owner));
            if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency empty.");
            if (initialBalance < 0) throw new ArgumentOutOfRangeException(nameof(initialBalance));
            if (dailyWithdrawLimit < 0) throw new ArgumentOutOfRangeException(nameof(dailyWithdrawLimit));
            if (overdraftLimit < 0) throw new ArgumentOutOfRangeException(nameof(overdraftLimit));

            AccountNumber = accountNumber.Trim();
            Owner = owner;
            Currency = currency.Trim().ToUpperInvariant();
            Balance = initialBalance;
            DailyWithdrawLimit = dailyWithdrawLimit;
            OverdraftLimit = overdraftLimit;
            IsActive = true;
        }

        private BankAccount() { }

        private void EnsureActive()
        {
            if (!IsActive) throw new InvalidOperationException("Account is inactive.");
        }

        private static void ValidateAmount(decimal amount)
        {
            if (amount <= 0m) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be > 0.");
        }

        private void TouchWithdrawWindow()
        {
            var today = DateTime.UtcNow.Date;
            if (today != _withdrawnDate)
            {
                _withdrawnDate = today;
                _withdrawnToday = 0m;
            }
        }

        public void Deposit(decimal amount) => Deposit(amount, description: null);

        public void Deposit(decimal amount, string description)
        {
            EnsureActive();
            ValidateAmount(amount);

            Balance += amount;

            Transactions.Add(new Transaction
            {
                Type = "Deposit",
                Amount = amount,
                Currency = Currency,
                Description = description
            });
        }

        public void Withdraw(decimal amount) => Withdraw(amount, force: false, description: null);

        public void Withdraw(decimal amount, bool force) => Withdraw(amount, force, description: null);

        public void Withdraw(decimal amount, bool force, string description)
        {
            EnsureActive();
            ValidateAmount(amount);

            TouchWithdrawWindow();

            if (!force && (_withdrawnToday + amount) > DailyWithdrawLimit)
                throw new InvalidOperationException("Daily withdraw limit exceeded.");

            var allowed = Balance + OverdraftLimit;
            if (amount > allowed)
                throw new InvalidOperationException("Insufficient funds (overdraft limit reached).");

            Balance -= amount;
            _withdrawnToday += amount;

            Transactions.Add(new Transaction
            {
                Type = "Withdraw",
                Amount = amount,
                Currency = Currency,
                Description = description
            });
        }

        public void TransferTo(BankAccount target, decimal amount)
            => TransferTo(target, amount, title: null);

        public void TransferTo(BankAccount target, decimal amount, string title)
        {
            EnsureActive();
            if (target is null) throw new ArgumentNullException(nameof(target));
            if (ReferenceEquals(this, target)) throw new InvalidOperationException("Cannot transfer to the same account.");
            ValidateAmount(amount);

            if (!string.Equals(Currency, target.Currency, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Currency mismatch.");

            Withdraw(amount, force: false, description: title);

            target.Deposit(amount, description: title);

            Transactions.Add(new Transaction
            {
                Type = "TransferOut",
                Amount = amount,
                Currency = Currency,
                Description = title,
                CounterpartyAccountNumber = target.AccountNumber
            });

            target.Transactions.Add(new Transaction
            {
                Type = "TransferIn",
                Amount = amount,
                Currency = target.Currency,
                Description = title,
                CounterpartyAccountNumber = this.AccountNumber
            });
        }

        public void Close()
        {
            if (Balance != 0m) throw new InvalidOperationException("Balance must be 0 to close.");
            IsActive = false;
        }

        public override string ToString()
            => $"{Owner} | {AccountNumber} | {Balance:0.00} {Currency} | Active={IsActive}";
    }
}
