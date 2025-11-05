using Npgsql;

namespace HseBank.Utils
{
    public static class DbUtils
    {
        public static async Task WaitForPostgresAsync(int timeoutSeconds, string connectionString)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.Elapsed.TotalSeconds < timeoutSeconds)
            {
                try
                {
                    using var conn = new NpgsqlConnection(connectionString);
                    await conn.OpenAsync();
                    Console.WriteLine("PostgreSQL доступен!");
                    conn.Close();
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ожидание PostgreSQL... ({ex.Message})");
                    await Task.Delay(1000);
                }
            }
            throw new Exception("PostgreSQL не доступен после ожидания.");
        }
    }
}
