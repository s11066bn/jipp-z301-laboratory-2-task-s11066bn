using System;

namespace Lab1_Task.ConsoleApp
{
    public class BankAccount
    {
        private string _accountNumber;
        private string _ownerName;
        private string _balance;
        private string _currency;
        private bool _isActive;
        private readonly DateTime _openedAt;

        public string AccountNumber
        {
            get => _accountNumber;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _accountNumber = value.Trim();
            }
        }

        public string OwnerName
        {
            get => _ownerName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _ownerName = value.Trim();
            }
        }

        public decimal Balance
        {
            get => _balance;
            private set => _balance = value;
        }

        public string Currency
        {
            get => _currency;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    var c = value.Trim().ToUpperInvariant();
                    if (c.Length == 3)
                        _currency = c;
                }
            }
        }

        public bool IsActive
        {
            get => _isActive;
            private set => _isActive = value;
        }

        public DateTime OpenedAt => _openedAt;

        public BankAccount()
            : this(Guid.NewGuid().ToString("N"), "Unknown Owner", "PLN", 0m) { }

        public BankAccount(string accountNumber, string ownerName, string currency, decimal initialBalance = 0m)
        {
            _openedAt = DataTime.UtcNow;
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Currency = currency;
            Balance = initialBalance < 0 ? 0 : initialBalance;
            IsActive = true;
        }

        public void Deposit(decimal amount)
        {
            if (IsActive || amount <= 0) return;
            Balance += amount;
        }

        public void TransferTo(BankAccount target, decimal amount)
        {
            if (target == null || !IsActive || !target.IsActive) return;
            if (!string.Equals(Currency, target.Currency, StringComparison.OrdinalIgnoreCase)) return;

            var before = Balance;
            Withdraw(amount);
            if (Balance == before) return;
            target.Deposit(amount);
        }

        public void Close()
        {
            if (Balance == 0m)
                IsActive = false;
        }

        public override string ToString()
            => $"{OwnerName} | {AccountNumber} | {Balance:0.00} {Currency} | Active={IsActive}";
    }
}
