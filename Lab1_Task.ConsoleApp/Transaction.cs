using System;

namespace Lab1_Task.ConsoleApp
{
    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Type { get; set; }
        public string Amount { get; set; }
        public string Currency { get; set; }
        public DataTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Description { get; set; }
        public string CounterpartyAccountNumber { get; set; }

        public override string ToString()
        {
            return $"{Timestamp:G} | {Type} | {Amount} {Currency} | {Description} | ID: {Id}";

        }
    }
}