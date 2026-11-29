using System;
using System.Collections.Generic;
using ATM_Project.Models;

namespace ATM_Project.Services;

class ATM
{
    Bank bank;
    Client currentClient;

    List<Transaction> transactions = new List<Transaction>();

    public ATM(Bank bank)
    {
        this.bank = bank;
    }

    public void Start()
    {
        while (true)
        {
            Console.Write("\nPIN kod daxil edin: ");
            string pin = Console.ReadLine();

            currentClient = bank.FindByPin(pin);

            if (currentClient == null)
            {
                Console.WriteLine("Bu PIN koda aid kart tapilmadi!");
                continue;
            }

            Console.WriteLine($"\n{currentClient.Name} {currentClient.Surname} xos gelmisiniz!");

            MainMenu();
        }
    }

    public void MainMenu()
    {
        while (true)
        {
            Console.WriteLine("\n========= ATM MENU =========");
            Console.WriteLine("1. Balans");
            Console.WriteLine("2. Nagd pul");
            Console.WriteLine("3. Emeliyyatlarin siyahisi");
            Console.WriteLine("4. Kartdan karta kocurme");
            Console.WriteLine("5. Cixis");

            Console.Write("Seciminiz: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowBalance();
                    break;

                case "2":
                    WithdrawMenu();
                    break;

                case "3":
                    ShowTransactions();
                    break;

                case "4":
                    Transfer();
                    break;

                case "5":
                    Console.WriteLine("Kartinizi goturun!");
                    return;

                default:
                    Console.WriteLine("Yanlis secim!");
                    break;
            }
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine($"\nCari balans: {currentClient.Card.Balance} AZN");
    }

    public void WithdrawMenu()
    {
        Console.WriteLine("\n1. 10 AZN");
        Console.WriteLine("2. 20 AZN");
        Console.WriteLine("3. 50 AZN");
        Console.WriteLine("4. 100 AZN");
        Console.WriteLine("5. Diger mebleg");

        Console.Write("Seciminiz: ");

        string choice = Console.ReadLine();

        decimal amount = 0;

        switch (choice)
        {
            case "1":
                amount = 10;
                break;

            case "2":
                amount = 20;
                break;

            case "3":
                amount = 50;
                break;

            case "4":
                amount = 100;
                break;

            case "5":
                Console.Write("Meblegi daxil edin: ");

                if (!decimal.TryParse(Console.ReadLine(), out amount))
                {
                    Console.WriteLine("Yanlis mebleg!");
                    return;
                }

                break;

            default:
                Console.WriteLine("Yanlis secim!");
                return;
        }

        try
        {
            Withdraw(amount);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new Exception("Mebleg 0-dan boyuk olmalidir!");
        }

        if (currentClient.Card.Balance < amount)
        {
            throw new Exception("Balansda yeterli qeder mebleg yoxdur!");
        }

        currentClient.Card.Balance -= amount;

        transactions.Add(new Transaction(
            $"{amount} AZN nagd pul cixarildi"));

        Console.WriteLine($"{amount} AZN ugurla cixarildi!");
        Console.WriteLine($"Yeni balans: {currentClient.Card.Balance} AZN");
    }

    public void ShowTransactions()
    {
        Console.WriteLine("\n1. Son 1 gun");
        Console.WriteLine("2. Son 5 gun");
        Console.WriteLine("3. Son 10 gun");

        Console.Write("Seciminiz: ");

        string choice = Console.ReadLine();

        int days = 0;

        switch (choice)
        {
            case "1":
                days = 1;
                break;

            case "2":
                days = 5;
                break;

            case "3":
                days = 10;
                break;

            default:
                Console.WriteLine("Yanlis secim!");
                return;
        }

        Console.WriteLine("\n====== EMELIYYATLAR ======");

        bool found = false;

        foreach (var transaction in transactions)
        {
            if (transaction.Date >= DateTime.Now.AddDays(-days))
            {
                Console.WriteLine(
                    $"{transaction.Description} | {transaction.Date}");

                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Bu muddet erzinde emeliyyat yoxdur.");
        }
    }

    public void Transfer()
    {
        Console.Write("\nPul kocurulecek kartin PAN kodunu daxil edin: ");

        string pan = Console.ReadLine();

        Client receiver = bank.FindByPan(pan);

        if (receiver == null)
        {
            Console.WriteLine("Bu PAN koduna aid kart tapilmadi!");
            return;
        }

        Console.Write("Kocurulecek meblegi daxil edin: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
        {
            Console.WriteLine("Yanlis mebleg!");
            return;
        }

        try
        {
            if (amount <= 0)
            {
                throw new Exception("Mebleg 0-dan boyuk olmalidir!");
            }

            if (currentClient.Card.Balance < amount)
            {
                throw new Exception("Balansda yeterli qeder mebleg yoxdur!");
            }

            if (receiver == currentClient)
            {
                throw new Exception("Oz kartiniza pul kocure bilmezsiniz!");
            }

            currentClient.Card.Balance -= amount;
            receiver.Card.Balance += amount;

            transactions.Add(new Transaction(
                $"{receiver.Name} {receiver.Surname} adli sexse {amount} AZN kocuruldu"));

            Console.WriteLine("Kocurme ugurla yerine yetirildi!");
            Console.WriteLine($"Yeni balans: {currentClient.Card.Balance} AZN");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}