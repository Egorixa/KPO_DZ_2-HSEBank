using Npgsql;

namespace HseBank.Interfaces
{
    public interface IDatabaseConnection
    {
        NpgsqlConnection GetConnection();
    }
}
