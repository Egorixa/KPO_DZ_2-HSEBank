using HseBank.DBWork;
using HseBank.Exporters;
using HseBank.Interfaces;
using HseBank.Utils;
using Spectre.Console;

namespace HseBank.Menus;

public class FileMenu
{
    private readonly CacheProxy _proxy;
    private readonly IAdapter _adapter;

    public FileMenu(CacheProxy proxy, IAdapter adapter)
    {
        _proxy = proxy;
        _adapter = adapter;
    }

    public void Run()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Работа с файлами[/]")
                    .AddChoices("Просмотр файла", "Очистка файла", "Выгрузка кэша", "Назад"));

            switch (choice)
            {
                case "Просмотр файла":
                    var path = AnsiConsole.Ask<string>("Введите путь к файлу:");
                    if (!IsValidFileFormat(path))
                    {
                        AnsiConsole.MarkupLine("[red]Недопустимый формат файла. Поддерживаются только .json и .csv[/]");
                        break;
                    }
                    var (a, c, o) = _adapter.LoadInTempManagers(path);
                    PrintUtils.PrintCollections(a.GetAll(), c.GetAll(), o.GetAll());
                    break;

                case "Очистка файла":
                    var file = AnsiConsole.Ask<string>("Введите путь к файлу:");
                    if (!IsValidFileFormat(file))
                    {
                        AnsiConsole.MarkupLine("[red]Недопустимый формат файла. Поддерживаются только .json и .csv[/]");
                        break;
                    }
                    File.WriteAllText(file, string.Empty);
                    AnsiConsole.MarkupLine($"[yellow]Файл очищен: {file}[/]");
                    break;

                case "Выгрузка кэша":
                    var exportPath = AnsiConsole.Ask<string>("Введите путь для сохранения:");
                    if (!IsValidFileFormat(exportPath))
                    {
                        AnsiConsole.MarkupLine("[red]Недопустимый формат файла. Поддерживаются только .json и .csv[/]");
                        break;
                    }
                    new ExportBuilder()
                        .SetAccounts(_proxy.GetAccounts())
                        .SetCategories(_proxy.GetCategories())
                        .SetOperations(_proxy.GetOperations())
                        .SetOutputPath(exportPath)
                        .SetFormat(exportPath.EndsWith(".json") ? ExportFormat.Json : ExportFormat.Csv)
                        .BuildAndExport();
                    AnsiConsole.MarkupLine("[green]Файл успешно сохранён.[/]");
                    break;

                case "Назад":
                    return;
            }
        }
    }

    private bool IsValidFileFormat(string path)
    {
        return path.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ||
               path.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);
    }

}
