using HseBank.Interfaces;
using Npgsql;

namespace HseBank.DBwork
{
    public class DatabaseSyncService : IDatabaseSyncService
    {
        private readonly NpgsqlConnection _db;

        public DatabaseSyncService()
        {
            _db = DBSingleton.Instance.Connection.GetConnection();
        }

        public async Task SyncAsync(ICacheManager cache)
        {
            if (!cache.IsDirty() || cache.IsEmpty()) return;

            await Task.Run(() =>
            {
                using var tx = _db.BeginTransaction();
                using var cmd = new NpgsqlCommand { Connection = _db, Transaction = tx };

                try
                {
                    foreach (var acc in cache.GetAccounts())
                    {
                        cmd.CommandText = """
                        INSERT INTO accounts (id, name, balance)
                        VALUES (@id, @name, @balance)
                        ON CONFLICT (id) DO UPDATE SET name=@name, balance=@balance;
                        """;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("id", acc.Id);
                        cmd.Parameters.AddWithValue("name", acc.Name);
                        cmd.Parameters.AddWithValue("balance", acc.Balance);
                        cmd.ExecuteNonQuery();
                    }

                    foreach (var cat in cache.GetCategories())
                    {
                        cmd.CommandText = """
                        INSERT INTO categories (id, name, type)
                        VALUES (@id, @name, @type)
                        ON CONFLICT (id) DO UPDATE SET name=@name, type=@type;
                        """;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("id", cat.Id);
                        cmd.Parameters.AddWithValue("name", cat.Name);
                        cmd.Parameters.AddWithValue("type", cat.Type.ToString());
                        cmd.ExecuteNonQuery();
                    }

                    foreach (var op in cache.GetOperations())
                    {
                        cmd.CommandText = """
                        INSERT INTO operations (id, type, bank_account_id, category_id, amount, date, description)
                        VALUES (@id, @type, @acc, @cat, @amount, @date, @desc)
                        ON CONFLICT (id) DO UPDATE 
                          SET type=@type, bank_account_id=@acc, category_id=@cat,
                              amount=@amount, date=@date, description=@desc;
                        """;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("id", op.Id);
                        cmd.Parameters.AddWithValue("type", op.Type.ToString());
                        cmd.Parameters.AddWithValue("acc", op.BankAccountId);
                        cmd.Parameters.AddWithValue("cat", op.CategoryId);
                        cmd.Parameters.AddWithValue("amount", op.Amount);
                        cmd.Parameters.AddWithValue("date", op.Date);
                        cmd.Parameters.AddWithValue("desc", (object?)op.Description ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            });
        }
    }

}
