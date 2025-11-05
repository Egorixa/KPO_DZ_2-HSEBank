using HseBank.Interfaces;
using HseBank.Models;
using Npgsql;

namespace HseBank.DBwork
{
    public class DatabaseReader
    {
        private readonly IDatabaseConnection _connection;

        public DatabaseReader(IDatabaseConnection connection)
        {
            _connection = connection;
        }
        public IEnumerable<BankAccount> GetAccounts()
        {
            var list = new List<BankAccount>();
            foreach (var row in SelectAll("accounts"))
            {
                list.Add(new BankAccount
                {
                    Id = int.Parse(row[0]),
                    Name = row[1],
                    Balance = decimal.Parse(row[2])
                });
            }
            return list;
        }

        public IEnumerable<Category> GetCategories()
        {
            var list = new List<Category>();
            foreach (var row in SelectAll("categories"))
            {
                list.Add(new Category
                {
                    Id = int.Parse(row[0]),
                    Name = row[1],
                    Type = row[2] == "Income" ? TypeOperation.Income : TypeOperation.Expense
                });
            }
            return list;
        }

        public IEnumerable<Operation> GetOperations()
        {
            var list = new List<Operation>();
            foreach (var row in SelectAll("operations"))
            {
                list.Add(new Operation
                {
                    Id = int.Parse(row[0]),
                    Type = row[1] == "Income" ? TypeOperation.Income : TypeOperation.Expense,
                    BankAccountId = int.Parse(row[2]),
                    CategoryId = int.Parse(row[3]),
                    Amount = decimal.Parse(row[4]),
                    Date = DateTime.Parse(row[5]),
                    Description = row[6]
                });
            }
            return list;
        }

        public IEnumerable<string[]> SelectAll(string tableName)
        {
            var result = new List<string[]>();

            using var conn = _connection.GetConnection();
            using var cmd = new NpgsqlCommand($"SELECT * FROM {tableName}", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var row = new string[reader.FieldCount];
                for (int i = 0; i < reader.FieldCount; i++)
                    row[i] = reader[i]?.ToString() ?? "NULL";

                result.Add(row);
            }

            return result;
        }
    }
}
