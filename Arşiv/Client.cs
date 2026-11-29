using System;

namespace ATM_Project.Models;

class Client
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public BankCard Card { get; set; }

    public Client(int id, string name, string surname,
        int age, decimal salary, BankCard card)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Age = age;
        Salary = salary;
        Card = card;
    }
}