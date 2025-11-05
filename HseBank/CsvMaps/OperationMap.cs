using CsvHelper.Configuration;
using HseBank.Models;
namespace HseBank.CsvMaps;

public sealed class OperationMap : ClassMap<Operation>
{
    public OperationMap()
    {
        Map(m => m.Id).Name("Id");
        Map(m => m.Type).Name("Type");
        Map(m => m.BankAccountId).Name("BankAccountId");
        Map(m => m.CategoryId).Name("CategoryId");
        Map(m => m.Amount).Name("Amount");
        Map(m => m.Date).Name("Date");
        Map(m => m.Description).Name("Description");
    }
}