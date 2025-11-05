using CsvHelper.Configuration;
using HseBank.Models;
namespace HseBank.CsvMaps;

public sealed class BankAccountMap : ClassMap<BankAccount>
{
    public BankAccountMap()
    {
        Map(m => m.Id).Name("Id");
        Map(m => m.Name).Name("Name");
        Map(m => m.Balance).Name("Balance");
    }
}