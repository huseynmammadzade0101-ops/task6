using ATM_Project.Models;

namespace ATM_Project.Services;

class Bank
{
    public Client[] Clients = new Client[10];

    public int Count = 0;

    public void AddClient(Client client)
    {
        Clients[Count] = client;
        Count++;
    }

    public Client ShowTce(string pin, string pan)
    {
        for (int i = 0; i < Count; i++)
        {
            if (Clients[i].Card.PIN == pin &&
                Clients[i].Card.PAN == pan)
            {
                return Clients[i];
            }
        }

        return null;
    }

    public Client FindByPin(string pin)
    {
        for (int i = 0; i < Count; i++)
        {
            if (Clients[i].Card.PIN == pin)
            {
                return Clients[i];
            }
        }

        return null;
    }

    public Client FindByPan(string pan)
    {
        for (int i = 0; i < Count; i++)
        {
            if (Clients[i].Card.PAN == pan)
            {
                return Clients[i];
            }
        }

        return null;
    }
}