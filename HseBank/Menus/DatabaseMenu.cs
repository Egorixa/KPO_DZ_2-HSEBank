using HseBank.DBwork;
using HseBank.DBWork;
using HseBank.Exporters;
using Spectre.Console;

namespace HseBank.Menus;

public class DatabaseMenu
{
    private readonly CacheProxy _proxy;
    private readonly DatabaseMaintenance _maintenance;

    public DatabaseMenu(CacheProxy proxy, DatabaseMaintenance maintenance)
    {
        _proxy = proxy;
        _maintenance = maintenance;
    }

    public void Run()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Работа с БД[/]")
                    .AddChoices("Очистка", "Просмотр", "Синхронизация", "Выгрузка БД в файл", "Назад"));

            switch (choice)
            {
                case "Очистка":
                    _maintenance.ClearAllTables();
                    AnsiConsole.MarkupLine("[yellow]База данных очищена.[/]");
                    break;

                case "Просмотр":
                    _maintenance.PrintAllTables();
                    break;

                case "Синхронизация":
                    _proxy.SyncToDatabaseAsync().Wait();
                    AnsiConsole.MarkupLine("[green]Кэш выгружен в БД.[/]");
                    break;

                case "Выгрузка БД в файл":
                    var exportPath = AnsiConsole.Ask<string>("Введите путь для сохранения:");
                    var accounts = _maintenance.GetAccountsFromDb();
                    var categories = _maintenance.GetCategoriesFromDb();
                    var operations = _maintenance.GetOperationsFromDb();

                    new ExportBuilder()
                        .SetAccounts(accounts)
                        .SetCategories(categories)
                        .SetOperations(operations)
                        .SetOutputPath(exportPath)
                        .SetFormat(exportPath.EndsWith(".json") ? ExportFormat.Json : ExportFormat.Csv)
                        .BuildAndExport();

                    AnsiConsole.MarkupLine("[green]Экспорт БД завершён.[/]");
                    break;


                case "Назад":
                    return;
            }
        }
    }
}
