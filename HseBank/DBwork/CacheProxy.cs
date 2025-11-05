using HseBank.Interfaces;
using HseBank.Models;

namespace HseBank.DBWork;

public class CacheProxy
{
    private readonly ICacheManager _cache;
    private readonly IDatabaseSyncService _dbSync;

    public CacheProxy(ICacheManager cache, IDatabaseSyncService dbSync)
    {
        _cache = cache;
        _dbSync = dbSync;
    }

    public void AddAccount(BankAccount acc) => _cache.AddAccount(acc);
    public void AddCategory(Category cat) => _cache.AddCategory(cat);
    public void AddOperation(Operation op) => _cache.AddOperation(op);
    public bool IsEmpty() => _cache.IsEmpty();
    public IEnumerable<BankAccount> GetAccounts() => _cache.GetAccounts();
    public IEnumerable<Category> GetCategories() => _cache.GetCategories();
    public IEnumerable<Operation> GetOperations() => _cache.GetOperations();
    public void Clear() => _cache.Clear();
    public Task SyncToDatabaseAsync() => _dbSync.SyncAsync(_cache);
}
