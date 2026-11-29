using ATM_Project.Models;
using ATM_Project.Services;

class Program
{
    static void Main()
    {
        Bank bank = new Bank();

        BankCard card1 = new BankCard(
            "Kapital Bank",
            "Huseyn",
            "4169731234567890",
            "1234"
        );

        BankCard card2 = new BankCard(
            "ABB",
            "Ali",
            "4169739876543210",
            "5678"
        );

        Client client1 = new Client(
            1, "Huseyn", "Memmedzade", 18, 1500, card1
        );

        Client client2 = new Client(
            2, "Ali", "Aliyev", 22, 2000, card2
        );

        bank.Clients.Add(client1);
        bank.Clients.Add(client2);

        ATM atm = new ATM(bank);

        atm.Start();
    }
}