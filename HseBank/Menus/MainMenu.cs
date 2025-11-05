using Spectre.Console;

namespace HseBank.Menus;

public class MainMenu
{
    private readonly CacheMenu _cacheMenu;
    private readonly DatabaseMenu _dbMenu;
    private readonly FileMenu _fileMenu;
    private readonly BankMenu _bankMenu;

    public MainMenu(CacheMenu cacheMenu, DatabaseMenu dbMenu, FileMenu fileMenu, BankMenu bankMenu)
    {
        _cacheMenu = cacheMenu;
        _dbMenu = dbMenu;
        _fileMenu = fileMenu;
        _bankMenu = bankMenu;
    }

    public void Run()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Главное меню[/]")
                    .AddChoices("Работа с кэшем", "Работа с БД", "Работа с файлами", "Аналитика", "Выход")
            );
            try
            {
                switch (choice)
                {
                    case "Работа с кэшем":
                        _cacheMenu.Run();
                        break;
                    case "Работа с БД":
                        _dbMenu.Run();
                        break;
                    case "Работа с файлами":
                        _fileMenu.Run();
                        break;
                    case "Аналитика":
                        _bankMenu.Run();
                        break;
                    case "Выход":
                        return;
                }
            }
            catch (Exception e) { 
                AnsiConsole.MarkupLine($"[red]{e.Message}[/]");
            }
        }
    }
}
