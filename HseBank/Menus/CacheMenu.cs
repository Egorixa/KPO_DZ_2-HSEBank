using HseBank.DBWork;
using HseBank.Interfaces;
using HseBank.Models;
using HseBank.Utils;
using Spectre.Console;

namespace HseBank.Menus;

public class CacheMenu
{
    private readonly CacheProxy _proxy;
    private readonly IAdapter _adapter;
    private readonly IAccManager _accManager;
    private readonly ICategoryManager _catManager;
    private readonly IOperationManager _opManager;

    public CacheMenu(CacheProxy proxy, IAdapter adapter,
                     IAccManager accManager, ICategoryManager catManager, IOperationManager opManager)
    {
        _proxy = proxy;
        _adapter = adapter;
        _accManager = accManager;
        _catManager = catManager;
        _opManager = opManager;
    }

    public void Run()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold cyan]Работа с кэшем[/]")
                        .AddChoices(
                            "Импорт из файла",
                            "Очистка кэша",
                            "Просмотр содержимого",
                            "Добавление записей",
                            "Редактирование записей",
                            "Удаление записей",  
                            "Назад"
                        ));


            switch (choice)
            {
                case "Импорт из файла":
                    ImportFromFile();
                    break;

                case "Очистка кэша":
                    _proxy.Clear();
                    AnsiConsole.MarkupLine("[yellow]Кэш очищен.[/]");
                    break;

                case "Просмотр содержимого":
                    PrintUtils.PrintCache(_proxy);
                    break;

                case "Добавление записей":
                    AddMenu();
                    break;

                case "Редактирование записей":
                    EditMenu();
                    break;

                case "Удаление записей":
                    DeleteMenu();
                    break;

                case "Назад":
                    return;
            }
        }
    }

    private void ImportFromFile()
    {
        var path = AnsiConsole.Ask<string>("Введите путь к файлу:");
        try
        {
            _proxy.Clear();
            var (accs, cats, ops) = _adapter.Load(path);
            foreach (var a in accs.GetAll()) _proxy.AddAccount(a);
            foreach (var c in cats.GetAll()) _proxy.AddCategory(c);
            foreach (var o in ops.GetAll()) _proxy.AddOperation(o);

            AnsiConsole.MarkupLine($"[green]Загружено:[/] {accs.Count()} счетов, {cats.Count()} категорий, {ops.Count()} операций.");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка при импорте:[/] {ex.Message}");
        }
    }

    private void AddMenu()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Добавление записей в кэш[/]")
                    .AddChoices("Счёт", "Категория", "Операция", "Назад"));

            switch (choice)
            {
                case "Счёт":
                    var acc = EditUtils.AddAccount(_accManager);
                    _proxy.AddAccount(acc);
                    AnsiConsole.MarkupLine("[green]Счёт добавлен.[/]");
                    break;

                case "Категория":
                    var cat = EditUtils.AddCategory(_catManager);
                    _proxy.AddCategory(cat);
                    AnsiConsole.MarkupLine("[green]Категория добавлена.[/]");
                    break;

                case "Операция":
                    var op = EditUtils.AddOperation(_opManager);
                    _proxy.AddOperation(op);
                    AnsiConsole.MarkupLine("[green]Операция добавлена.[/]");
                    break;

                case "Назад":
                    return;
            }
        }
    }

    private void EditMenu()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Редактирование записей[/]")
                    .AddChoices("Счёт", "Категория", "Операция", "Назад"));

            switch (choice)
            {
                case "Счёт":
                    EditAccountMenu();
                    break;

                case "Категория":
                    EditCategoryMenu();
                    break;

                case "Операция":
                    EditOperationMenu();
                    break;

                case "Назад":
                    return;
            }
        }
    }

    private void EditAccountMenu()
    {
        var accounts = _proxy.GetAccounts().ToList();
        if (!accounts.Any())
        {
            AnsiConsole.MarkupLine("[yellow]Нет счетов для редактирования.[/]");
            return;
        }

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<BankAccount>()
                .Title("Выберите счёт для редактирования:")
                .UseConverter(a => $"{a.Id}: {a.Name} ({a.Balance:F2})")
                .AddChoices(accounts));

        EditUtils.EditAccount(selected);
        AnsiConsole.MarkupLine("[green]Счёт обновлён.[/]");
    }

    private void EditCategoryMenu()
    {
        var cats = _proxy.GetCategories().ToList();
        if (!cats.Any())
        {
            AnsiConsole.MarkupLine("[yellow]Нет категорий для редактирования.[/]");
            return;
        }

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<Category>()
                .Title("Выберите категорию для редактирования:")
                .UseConverter(c => $"{c.Id}: {c.Name} ({c.Type})")
                .AddChoices(cats));

        EditUtils.EditCategory(selected);
        AnsiConsole.MarkupLine("[green]Категория обновлена.[/]");
    }

    private void EditOperationMenu()
    {
        var ops = _proxy.GetOperations().ToList();
        if (!ops.Any())
        {
            AnsiConsole.MarkupLine("[yellow]Нет операций для редактирования.[/]");
            return;
        }

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<Operation>()
                .Title("Выберите операцию для редактирования:")
                .UseConverter(o => $"{o.Id}: {o.Type} {o.Amount:F2} ({o.Date:yyyy-MM-dd}) — {o.Description}")
                .AddChoices(ops));

        EditUtils.EditOperation(selected);
        AnsiConsole.MarkupLine("[green]Операция обновлена.[/]");
    }

    private void DeleteMenu()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold red]Удаление записей из кэша[/]")
                    .AddChoices("Счёт", "Категория", "Операция", "Назад"));

            switch (choice)
            {
                case "Счёт":
                    var accounts = _proxy.GetAccounts().ToList();
                    if (!accounts.Any())
                    {
                        AnsiConsole.MarkupLine("[yellow]Нет счетов для удаления.[/]");
                        break;
                    }
                    var accToDelete = AnsiConsole.Prompt(
                        new SelectionPrompt<BankAccount>()
                            .Title("Выберите счёт для удаления:")
                            .UseConverter(a => $"{a.Id}: {a.Name} ({a.Balance:F2})")
                            .AddChoices(accounts));

                    _accManager.Remove(accToDelete);
                    _proxy.GetAccounts().ToList().Remove(accToDelete);
                    AnsiConsole.MarkupLine("[green]Счёт удалён.[/]");
                    break;

                case "Категория":
                    var cats = _proxy.GetCategories().ToList();
                    if (!cats.Any())
                    {
                        AnsiConsole.MarkupLine("[yellow]Нет категорий для удаления.[/]");
                        break;
                    }
                    var catToDelete = AnsiConsole.Prompt(
                        new SelectionPrompt<Category>()
                            .Title("Выберите категорию для удаления:")
                            .UseConverter(c => $"{c.Id}: {c.Name} ({c.Type})")
                            .AddChoices(cats));

                    _catManager.Remove(catToDelete);
                    _proxy.GetCategories().ToList().Remove(catToDelete);
                    AnsiConsole.MarkupLine("[green]Категория удалена.[/]");
                    break;

                case "Операция":
                    var ops = _proxy.GetOperations().ToList();
                    if (!ops.Any())
                    {
                        AnsiConsole.MarkupLine("[yellow]Нет операций для удаления.[/]");
                        break;
                    }
                    var opToDelete = AnsiConsole.Prompt(
                        new SelectionPrompt<Operation>()
                            .Title("Выберите операцию для удаления:")
                            .UseConverter(o => $"{o.Id}: {o.Type} {o.Amount:F2} ({o.Date:yyyy-MM-dd}) — {o.Description}")
                            .AddChoices(ops));

                    _opManager.Remove(opToDelete);
                    _proxy.GetOperations().ToList().Remove(opToDelete);
                    AnsiConsole.MarkupLine("[green]Операция удалена.[/]");
                    break;

                case "Назад":
                    return;
            }
        }
    }

}
