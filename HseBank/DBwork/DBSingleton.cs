namespace HseBank.DBwork
{
    public sealed class DBSingleton
    {
        private static readonly Lazy<DBSingleton> _instance = new(
            () => new DBSingleton("Host=localhost;Username=postgres;Password=1234;Database=hsebank"));
        public static DBSingleton Instance => _instance.Value;

        public DatabaseConnection Connection { get; }
        public DatabaseReader Reader { get; }
        public DatabaseMaintenance Maintenance { get; }

        private DBSingleton(string connStr)
        {
            var connection = new DatabaseConnection(connStr);
            Connection = connection;
            Reader = new DatabaseReader(connection);
            Maintenance = new DatabaseMaintenance(connection, Reader);
        }
    }
}
