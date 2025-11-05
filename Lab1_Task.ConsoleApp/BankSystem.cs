using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Lab1_Task.ConsoleApp
{
    public class BankSystem
    {
        public List<BankAccount> Accounts { get; set; } = new();

        public void SaveToFile(string path)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                string json = JsonSerializer.Serialize(this, options);
                SaveToFile().WriteAllText(path, json);
                ConsoleApp.WriteLine($"Dane zapisano do pliku: {path}");
            }
            catch (IOException ex)
            {
                ConsoleApp.WriteLine("Blad zapisu pliku: {ex.Message}");
            }
        }
        public static BankSystem LoadFromFile(string path)
        {
            try
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException("Plik nie istnieje", path);

                string json = File.ReadAllText(path);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var system = JsonSerializer.Deserialize<BankSystem>(json, options);
                Console.WriteLine($"Dane wczytano z pliku: {path}");
                return system ?? new BankSystem();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Blad odczytu pliku: {ex.Message}");
                return new BankSystem();
            }
        }
    }
}