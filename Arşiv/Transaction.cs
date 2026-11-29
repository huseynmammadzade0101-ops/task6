using System;

namespace ATM_Project.Models;

class Transaction
{
    public string Description { get; set; }
    public DateTime Date { get; set; }

    public Transaction(string description)
    {
        Description = description;
        Date = DateTime.Now;
    }
}