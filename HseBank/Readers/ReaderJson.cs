using System.Text.Json;
using HseBank.Interfaces;
using HseBank.Models;

namespace HseBank.Readers
{
    public class ReaderJson : ReaderFileTemplate
    {
        private static TypeOperation ParseType(JsonElement elem)
        {
            if (elem.ValueKind == JsonValueKind.String)
            {
                return Enum.Parse<TypeOperation>(elem.GetString()!, ignoreCase: true);
            }
            if (elem.ValueKind == JsonValueKind.Number)
            {
                return (TypeOperation)elem.GetInt32();
            }
            throw new InvalidDataException($"Некорректный формат поля Type: {elem}");
        }

        protected override void ParseAccs(string data, IAccManager manager)
        {
            var root = JsonDocument.Parse(data).RootElement;
            if (root.TryGetProperty("accounts", out var accounts))
            {
                foreach (var elem in accounts.EnumerateArray())
                {
                    manager.Add(new BankAccount
                    {
                        Id = elem.GetProperty("Id").GetInt32(),
                        Name = elem.GetProperty("Name").GetString()!,
                        Balance = elem.GetProperty("Balance").GetDecimal()
                    });
                }
            }
        }

        protected override void ParseCategories(string data, ICategoryManager manager)
        {
            var root = JsonDocument.Parse(data).RootElement;
            if (root.TryGetProperty("categories", out var categories))
            {
                foreach (var elem in categories.EnumerateArray())
                {
                    manager.Add(new Category
                    {
                        Id = elem.GetProperty("Id").GetInt32(),
                        Name = elem.GetProperty("Name").GetString()!,
                        Type = ParseType(elem.GetProperty("Type"))
                    });
                }
            }
        }

        protected override void ParseOperations(string data, IOperationManager manager)
        {
            var root = JsonDocument.Parse(data).RootElement;
            if (root.TryGetProperty("operations", out var operations))
            {
                foreach (var elem in operations.EnumerateArray())
                {
                    manager.Add(new Operation
                    {
                        Id = elem.GetProperty("Id").GetInt32(),
                        BankAccountId = elem.GetProperty("BankAccountId").GetInt32(),
                        CategoryId = elem.GetProperty("CategoryId").GetInt32(),
                        Type = ParseType(elem.GetProperty("Type")),
                        Amount = elem.GetProperty("Amount").GetDecimal(),
                        Date = elem.GetProperty("Date").GetDateTime(),
                        Description = elem.TryGetProperty("Description", out var desc) ? desc.GetString() : null
                    });
                }
            }
        }
    }
}