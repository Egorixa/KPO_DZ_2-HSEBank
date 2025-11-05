using HseBank.Adapters;
using HseBank.BankLogic;
using HseBank.DBwork;
using HseBank.DBWork;
using HseBank.Interfaces;
using HseBank.Menus;
using HseBank.Utils;
using Microsoft.Extensions.DependencyInjection;

// задержка для БД (для разных платформ по разному) и строка подключения
int DELAY_POSTGRES = 30;
string connStr = "Host=localhost;Username=postgres;Password=1234;Database=hsebank";

// DI
var services = new ServiceCollection();
var accManager = new AccManager();
var categoryManager = new CategoryManager();
var operationManager = new OperationManager();

// Менеджеры и адаптеры
services.AddSingleton<IAccManager>(accManager);
services.AddSingleton<ICategoryManager>(categoryManager);
services.AddSingleton<IOperationManager>(operationManager);
services.AddSingleton<AnalyseService>();
services.AddSingleton<IAdapter, FileAdapter>();

// Подключение через докер
DBStart.StartPostgres();
Console.WriteLine("Запуск PostgreSQL...");
await DbUtils.WaitForPostgresAsync(DELAY_POSTGRES, connStr);
Console.WriteLine("PostgreSQL готов к подключению.");

// БД
services.AddSingleton<IDatabaseConnection>(_ => new DatabaseConnection(connStr));
services.AddSingleton<DatabaseReader>();
services.AddSingleton<DatabaseMaintenance>(sp =>
    new DatabaseMaintenance(
        sp.GetRequiredService<IDatabaseConnection>(),
        sp.GetRequiredService<DatabaseReader>()
    )
);


// Кэш
services.AddSingleton<ICacheManager, CacheManager>();
services.AddSingleton<IDatabaseSyncService, DatabaseSyncService>();
services.AddSingleton<CacheProxy>();

// Менюшки
services.AddSingleton<CacheMenu>();
services.AddSingleton<DatabaseMenu>();
services.AddSingleton<FileMenu>();
services.AddSingleton<BankMenu>();
services.AddSingleton<MainMenu>();

// Сборка
var provider = services.BuildServiceProvider();

// Получение сервиса меню
var menu = provider.GetRequiredService<MainMenu>();


// Start!
menu.Run();
DBStart.StopPostgres();
