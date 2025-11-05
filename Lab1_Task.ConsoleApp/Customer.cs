using System;

namespace Lab1_Task.ConsoleApp
{
    public class Customer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Pesel { get; set; }
        public string Address { get; set; }

        public Customer(string firstName, string lastName, string email, string pesel, string address)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Imie i nazwisko sa wymagane.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email jest wymagany.");

            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Pesel = pesel;
            Address = address;
        }
        public override string ToString()
        {
            return $"{FirstName} {LastName} ({Email})";
        }
    }
}