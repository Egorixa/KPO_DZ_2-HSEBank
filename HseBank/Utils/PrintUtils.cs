using HseBank.Models;
using HseBank.DBWork;
using Spectre.Console;

namespace HseBank.Utils
{
    public static class PrintUtils
    {
        public static void PrintCache(CacheProxy proxy)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold cyan]=== Содержимое кэша ===[/]");
            PrintCollections(proxy.GetAccounts(), proxy.GetCategories(), proxy.GetOperations());
        }

        public static void PrintCollections(
            IEnumerable<BankAccount> accounts,
            IEnumerable<Category> categories,
            IEnumerable<Operation> operations)
        {
            PrintAccounts(accounts);
            PrintCategories(categories);
            PrintOperations(operations);
            AnsiConsole.WriteLine();
        }

        public static void PrintAccounts(IEnumerable<BankAccount> accounts)
        {
            if (!accounts.Any())
            {
                AnsiConsole.MarkupLine("[yellow]Нет данных по счетам.[/]");
                return;
            }

            var table = new Table().Title("[bold cyan]Счета[/]");
            table.AddColumns("ID", "Название", "Баланс");

            foreach (var a in accounts)
            {
                table.AddRow(a.Id.ToString(), a.Name, a.Balance.ToString("F2"));
            }

            AnsiConsole.Write(table);
        }

        public static void PrintCategories(IEnumerable<Category> categories)
        {
            if (!categories.Any())
            {
                AnsiConsole.MarkupLine("[yellow]Нет данных по категориям.[/]");
                return;
            }

            var table = new Table().Title("[bold cyan]Категории[/]");
            table.AddColumns("ID", "Название", "Тип");

            foreach (var c in categories)
            {
                table.AddRow(c.Id.ToString(), c.Name, c.Type.ToString());
            }

            AnsiConsole.Write(table);
        }

        public static void PrintOperations(IEnumerable<Operation> operations)
        {
            if (!operations.Any())
            {
                AnsiConsole.MarkupLine("[yellow]Нет данных по операциям.[/]");
                return;
            }

            var table = new Table().Title("[bold cyan]Операции[/]");
            table.AddColumns("ID", "Тип", "Счёт", "Категория", "Сумма", "Дата", "Описание");

            foreach (var o in operations)
            {
                table.AddRow(
                    o.Id.ToString(),
                    o.Type.ToString(),
                    o.BankAccountId.ToString(),
                    o.CategoryId.ToString(),
                    o.Amount.ToString("F2"),
                    o.Date.ToShortDateString(),
                    o.Description ?? string.Empty
                );
            }

            AnsiConsole.Write(table);
        }

        public static void PrintMessage(string text, string color = "green")
        {
            AnsiConsole.MarkupLine($"[{color}]{text}[/]");
        }
    }
}
