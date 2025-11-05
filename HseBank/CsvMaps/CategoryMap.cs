using CsvHelper.Configuration;
using HseBank.Models;
namespace HseBank.CsvMaps;

public sealed class CategoryMap : ClassMap<Category>
{
    public CategoryMap()
    {
        Map(m => m.Id).Name("Id");
        Map(m => m.Name).Name("Name");
        Map(m => m.Type).Name("Type");
    }
}