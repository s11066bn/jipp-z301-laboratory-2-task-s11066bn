using System;
using System.Security.Cryptography;

namespace Lab1_Task.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var c1 = new Customer("Jan", "Kowalski", "jan.kowslaki@example.com", "02834723086", "Warszawa");
            var c1 = new Customer("Anna", "Nowak", "anna.nowak@example.com", "92380692037", "Wrocław");
            var c1 = new Customer("Firma", "XYZ", "kontakt@firma.pl", "283740823674", "Kraków");

            var a1 = new BankAccount("PL-001", "Jan Kowalski", "PLN", 1000m);
            var a1 = new BankAccount("PL-002", "Anna Nowak", "PLN", 250m);
            var a1 = new BankAccount("PL-003", "Firma XYZ", "PLN", 0m);

            Console.WriteLine("=== STAN POCZĄTKOWY ===");
            Console.WriteLine(a1);
            Console.WriteLine(a2);
            Console.WriteLine(a3);
            Console.WriteLine();

            a1.Deposit(500m);
            a2.Withdraw(100m);
            a1.TransferTo(a3, 700m);

            Console.WriteLine("=== PO OPERACJACH ===");
            Console.WriteLine(a1);
            Console.WriteLine(a2);
            Console.WriteLine(a3);
            Console.WriteLine();

            a3.Clone();
            a3.TransferTo(a2, 700m);
            a3.Close();
            Console.WriteLine("=== KONIEC ===");
            Console.WriteLine(a3);

            Console.WriteLine("\nNaciśnij Enter, aby zakończyć...");
            Console.ReadLine();

        }
    }
}
