using System.Text;
using HseBank.BankLogic;
using HseBank.Interfaces;
using HseBank.Models;

namespace HseBank.Exporters;

public class ExporterCsv : IVisitor
{
    private readonly StringBuilder _sb = new();
    private bool _accountsHeader;
    private bool _categoriesHeader;
    private bool _operationsHeader;

    public void Visit(BankAccount account)
    {
        if (!_accountsHeader)
        {
            _sb.AppendLine("#accounts");
            _sb.AppendLine("Id,Name,Balance");
            _accountsHeader = true;
        }
        _sb.AppendLine($"{account.Id},{account.Name},{account.Balance}");
    }

    public void Visit(Category category)
    {
        if (!_categoriesHeader)
        {
            _sb.AppendLine("#categories");
            _sb.AppendLine("Id,Name,Type");
            _categoriesHeader = true;
        }
        _sb.AppendLine($"{category.Id},{category.Name},{category.Type}");
    }

    public void Visit(Operation operation)
    {
        if (!_operationsHeader)
        {
            _sb.AppendLine("#operations");
            _sb.AppendLine("Id,Type,BankAccountId,CategoryId,Amount,Date,Description");
            _operationsHeader = true;
        }
        _sb.AppendLine($"{operation.Id},{operation.Type},{operation.BankAccountId},{operation.CategoryId},{operation.Amount},{operation.Date:yyyy-MM-dd},{operation.Description}");
    }

    public string GetResult() => _sb.ToString();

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