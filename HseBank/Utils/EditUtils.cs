using HseBank.Interfaces;
using HseBank.Models;
using Spectre.Console;

namespace HseBank.Utils;

public static class EditUtils
{
    public static BankAccount AddAccount(IAccManager accManager)
    {
        int id;
        while (true)
        {
            id = AnsiConsole.Ask<int>("Введите [yellow]ID счёта[/]:");
            if (accManager.GetAll().Any(a => a.Id == id))
            {
                AnsiConsole.MarkupLine($"[red]Ошибка:[/] Счёт с ID {id} уже существует. Попробуйте другой ID.");
            }
            else
            {
                break;
            }
        }

        string name = AnsiConsole.Ask<string>("Введите [yellow]название счёта[/]:");
        decimal balance = AnsiConsole.Ask<decimal>("Введите [yellow]баланс[/]:");

        return new BankAccount { Id = id, Name = name, Balance = balance };
    }

    public static Category AddCategory(ICategoryManager categoryManager)
    {
        int id;
        while (true)
        {
            id = AnsiConsole.Ask<int>("Введите [yellow]ID категории[/]:");
            if (categoryManager.GetAll().Any(c => c.Id == id))
            {
                AnsiConsole.MarkupLine($"[red]Ошибка:[/] Категория с ID {id} уже существует. Попробуйте другой ID.");
            }
            else
            {
                break;
            }
        }

        string name = AnsiConsole.Ask<string>("Введите [yellow]название категории[/]:");
        string type = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Выберите [yellow]тип категории[/]:")
                .AddChoices("Income", "Expense")
        );

        return new Category
        {
            Id = id,
            Name = name,
            Type = type == "Income" ? TypeOperation.Income : TypeOperation.Expense
        };
    }

    public static Operation AddOperation(IOperationManager operationManager)
    {
        int id;
        while (true)
        {
            id = AnsiConsole.Ask<int>("Введите [yellow]ID операции[/]:");
            if (operationManager.GetAll().Any(o => o.Id == id))
            {
                AnsiConsole.MarkupLine($"[red]Ошибка:[/] Операция с ID {id} уже существует. Попробуйте другой ID.");
            }
            else
            {
                break;
            }
        }

        string type = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Выберите [yellow]тип операции[/]:")
                .AddChoices("Income", "Expense")
        );
        int accId = AnsiConsole.Ask<int>("Введите [yellow]ID счёта[/]:");
        int catId = AnsiConsole.Ask<int>("Введите [yellow]ID категории[/]:");
        decimal amount = AnsiConsole.Ask<decimal>("Введите [yellow]сумму[/]:");
        DateTime date = AnsiConsole.Ask<DateTime>("Введите [yellow]дату[/] (yyyy-MM-dd):");
        string desc = AnsiConsole.Ask<string>("Введите [yellow]описание[/]:");

        return new Operation
        {
            Id = id,
            Type = type == "Income" ? TypeOperation.Income : TypeOperation.Expense,
            BankAccountId = accId,
            CategoryId = catId,
            Amount = amount,
            Date = date,
            Description = desc
        };
    }

    public static void EditAccount(BankAccount acc)
    {
        acc.Name = AnsiConsole.Ask<string>($"Новое имя ([grey]{acc.Name}[/]):", acc.Name);
        acc.Balance = AnsiConsole.Ask<decimal>($"Новый баланс ([grey]{acc.Balance}[/]):", acc.Balance);
    }

    public static void EditCategory(Category cat)
    {
        cat.Name = AnsiConsole.Ask<string>($"Новое имя ([grey]{cat.Name}[/]):", cat.Name);
        string type = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"Текущий тип: [grey]{cat.Type}[/]. Новый тип:")
                .AddChoices("Income", "Expense")
        );
        cat.Type = type == "Income" ? TypeOperation.Income : TypeOperation.Expense;
    }

    public static void EditOperation(Operation op)
    {
        op.Amount = AnsiConsole.Ask<decimal>($"Новая сумма ([grey]{op.Amount}[/]):", op.Amount);
        op.Description = AnsiConsole.Ask<string>($"Новое описание ([grey]{op.Description ?? ""}[/]):", op.Description ?? "");
        op.Date = AnsiConsole.Ask<DateTime>($"Новая дата ([grey]{op.Date:yyyy-MM-dd}[/]):", op.Date);
    }
}