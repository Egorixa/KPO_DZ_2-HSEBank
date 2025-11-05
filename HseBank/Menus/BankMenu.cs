using HseBank.BankLogic;
using HseBank.DBWork;
using HseBank.Interfaces;
using HseBank.Models;
using Spectre.Console;

namespace HseBank.Menus;

public class BankMenu
{
    private readonly AnalyseService _service;
    private readonly CacheProxy _proxy;
    private readonly IAdapter _adapter;

    public BankMenu(AnalyseService service, CacheProxy proxy, IAdapter adapter)
    {
        _service = service;
        _proxy = proxy;
        _adapter = adapter;
    }

    public void Run()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Банковская логика[/]")
                    .AddChoices(
                        "Доходы/расходы по аккаунту за период",
                        "Группировка по категориям",
                        "Пересчёт балансов (сохранить в кэш)",
                        "Анализ из файла",
                        "Назад"));

            switch (choice)
            {
                case "Доходы/расходы по аккаунту за период":
                    BalanceByPeriod();
                    break;
                case "Группировка по категориям":
                    GroupByCategory();
                    break;
                case "Пересчёт балансов (сохранить в кэш)":
                    RecalculateBalances();
                    break;
                case "Анализ из файла":
                    AnalyseFromFile();
                    break;
                case "Назад":
                    return;
            }
        }
    }

    private void BalanceByPeriod()
    {
        var accounts = _proxy.GetAccounts().ToList();
        if (!accounts.Any())
        {
            AnsiConsole.MarkupLine("[yellow]Нет доступных аккаунтов.[/]");
            return;
        }

        var selectedAcc = AnsiConsole.Prompt(
            new SelectionPrompt<BankAccount>()
                .Title("Выберите аккаунт:")
                .UseConverter(a => $"{a.Id}: {a.Name} ({a.Balance:F2})")
                .AddChoices(accounts)
        );

        var start = AnsiConsole.Ask<DateTime>("Дата начала (yyyy-MM-dd):");
        var end = AnsiConsole.Ask<DateTime>("Дата конца (yyyy-MM-dd):");

        var diff = _service.GetDiffAcc(selectedAcc.Id, start, end);
        AnsiConsole.MarkupLine($"[bold green]Расчёт за период:[/] {diff:F2}");
    }

    private void GroupByCategory()
    {
        var accounts = _proxy.GetAccounts().ToList();
        if (!accounts.Any())
        {
            AnsiConsole.MarkupLine("[yellow]Нет доступных аккаунтов.[/]");
            return;
        }

        var selectedAcc = AnsiConsole.Prompt(
            new SelectionPrompt<BankAccount>()
                .Title("Выберите аккаунт:")
                .UseConverter(a => $"{a.Id}: {a.Name} ({a.Balance:F2})")
                .AddChoices(accounts)
        );

        var grouped = _service.GroupByCategoryAccFromCache(_proxy, selectedAcc.Id);
        if (!grouped.Any())
        {
            AnsiConsole.MarkupLine("[yellow]Нет операций для выбранного аккаунта.[/]");
            return;
        }

        foreach (var kv in grouped)
        {
            var table = new Table()
                .Title($"[bold green]{kv.Key.Name}[/] ({kv.Key.Type})")
                .Border(TableBorder.Rounded)
                .AddColumn("Дата")
                .AddColumn("Тип")
                .AddColumn("Сумма")
                .AddColumn("Описание");

            foreach (var op in kv.Value)
            {
                table.AddRow(
                    op.Date.ToString("yyyy-MM-dd"),
                    op.Type.ToString(),
                    $"{op.Amount:F2}",
                    op.Description ?? "-"
                );
            }

            AnsiConsole.Write(table);
        }
    }



    private void RecalculateBalances()
    {
        if (_proxy.IsEmpty())
        {
            AnsiConsole.MarkupLine("[yellow]Нет доступного кэша.[/]");
            return;
        }
        var date = AnsiConsole.Ask<DateTime>("Введите дату для пересчёта:");
        var newBalances = _service.GetBalancesAtDate(date);

        foreach (var kv in newBalances)
        {
            var acc = kv.Key;
            acc.Balance = kv.Value;
        }

        AnsiConsole.MarkupLine("[green]Баланс обновлён во всех аккаунтах (кэш сохранён).[/]");
    }

    private void AnalyseFromFile()
    {
        var path = AnsiConsole.Ask<string>("Введите путь к файлу:");
        var (a, c, o) = _adapter.LoadInTempManagers(path);
        var temp = new AnalyseService(a, c, o);
        foreach (var acc in a.GetAll())
        {
            var diff = temp.GetDiffAcc(acc.Id, DateTime.MinValue, DateTime.MaxValue);
            AnsiConsole.MarkupLine($"[bold]{acc.Name}[/]: {diff:F2}");
        }
    }
}
