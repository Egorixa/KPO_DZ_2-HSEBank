using System.Diagnostics;

namespace HseBank.DBWork;
public static class DBStart
{
    public static void StartPostgres()
    {
        try
        {
            Console.WriteLine("Запуск контейнера PostgreSQL...");
            var psi = new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = "compose up -d",
                WorkingDirectory = Environment.CurrentDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var process = Process.Start(psi)!;
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode == 0)
                Console.WriteLine("PostgreSQL успешно запущен.");
            else
                Console.WriteLine($"Ошибка запуска: {error}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при запуске Docker: {ex.Message}");
        }
    }

    public static void StopPostgres()
    {
        try
        {
            Console.WriteLine("Остановка контейнера PostgreSQL...");
            var psi = new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = "compose down",
                WorkingDirectory = Environment.CurrentDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            var process = Process.Start(psi)!;
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            Console.WriteLine("PostgreSQL остановлен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при остановке Docker: {ex.Message}");
        }
    }
}