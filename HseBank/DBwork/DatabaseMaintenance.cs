using HseBank.Interfaces;
using HseBank.Models;
using Npgsql;
using Spectre.Console;

namespace HseBank.DBwork
{
    public class DatabaseMaintenance
    {
        private readonly IDatabaseConnection _connection;
        private readonly DatabaseReader _dbReader;

        public DatabaseMaintenance(IDatabaseConnection connection, DatabaseReader dbReader)
        {
            _connection = connection;
            _dbReader = dbReader;
        }

        public IEnumerable<BankAccount> GetAccountsFromDb() => _dbReader.GetAccounts();
        public IEnumerable<Category> GetCategoriesFromDb() => _dbReader.GetCategories();
        public IEnumerable<Operation> GetOperationsFromDb() => _dbReader.GetOperations();

        public void ClearAllTables()
        {
            using var conn = _connection.GetConnection();
            using var tx = conn.BeginTransaction();
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;

            try
            {
                foreach (var table in new[] { "operations", "accounts", "categories" })
                {
                    cmd.CommandText = $"TRUNCATE TABLE {table} RESTART IDENTITY CASCADE;";
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void PrintAllTables()
        {
            var tables = new Dictionary<string, string[]>
            {
                ["accounts"] = ["id", "name", "balance"],
                ["categories"] = ["id", "name", "type"],
                ["operations"] = ["id", "type", "bank_account_id", "category_id", "amount", "date", "description"]
            };

            using var conn = _connection.GetConnection();
            foreach (var (name, columns) in tables)
                PrintTable(conn, name, columns);
        }

        private static void PrintTable(NpgsqlConnection conn, string tableName, string[] columns)
        {
            using var cmd = new NpgsqlCommand($"SELECT * FROM {tableName}", conn);
            using var reader = cmd.ExecuteReader();

            var table = new Table()
                .Title($"[bold cyan]{tableName}[/]")
                .BorderColor(Color.Grey);

            foreach (var col in columns)
                table.AddColumn(col);

            while (reader.Read())
            {
                var values = columns.Select(c => reader[c]?.ToString() ?? "").ToArray();
                table.AddRow(values);
            }

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }
    }
}
