using System.Text.Json;
using HseBank.Models;
using HseBank.Interfaces;
using HseBank.BankLogic;
namespace HseBank.Exporters;

public class ExporterJson : IVisitor
{
    private readonly List<BankAccount> _accounts = [];
    private readonly List<Category> _categories = [];
    private readonly List<Operation> _operations = [];

    public void Visit(BankAccount account)
    {
        _accounts.Add(account);
    }

    public void Visit(Category category)
    {
        _categories.Add(category);
    }

    public void Visit(Operation operation)
    {
        _operations.Add(operation);
    }

    public string GetResult()
    {
        var obj = new
        {
            accounts = _accounts,
            categories = _categories,
            operations = _operations
        };

        return JsonSerializer.Serialize(obj, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
    public void Export(AccManager accManager, CategoryManager categoryManager, OperationManager operationManager, string outputPath)
    {
        foreach (var acc in accManager.GetAll())
            acc.Accept(this);

        foreach (var cat in categoryManager.GetAll())
            cat.Accept(this);

        foreach (var op in operationManager.GetAll())
            op.Accept(this);

        File.WriteAllText(outputPath, GetResult());
    }
}