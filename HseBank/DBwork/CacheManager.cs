using HseBank.Interfaces;
using HseBank.Models;

namespace HseBank.DBWork;

public class CacheManager : ICacheManager
{
    private readonly List<BankAccount> _accCache = new List<BankAccount>();
    private readonly List<Category> _catCache = new List<Category>();
    private readonly List<Operation> _opCache = new List<Operation>();
    private readonly object _lock = new object();

    public void AddAccount(BankAccount acc)
    {
        lock (_lock)
        {
            bool exists = _accCache.Any(a => a.Id == acc.Id);
            if (!exists)
            {
                _accCache.Add(acc);
            }
        }
    }

    public void AddCategory(Category cat)
    {
        lock (_lock)
        {
            bool exists = _catCache.Any(c => c.Id == cat.Id);
            if (!exists)
            {
                _catCache.Add(cat);
            }
        }
    }

    public void AddOperation(Operation op)
    {
        lock (_lock)
        {
            bool exists = _opCache.Any(o => o.Id == op.Id);
            if (!exists)
            {
                _opCache.Add(op);
            }
        }
    }

    public IEnumerable<BankAccount> GetAccounts()
    {
        lock (_lock)
        {
            return _accCache.ToList();
        }
    }

    public IEnumerable<Category> GetCategories()
    {
        lock (_lock)
        {
            return _catCache.ToList();
        }
    }

    public IEnumerable<Operation> GetOperations()
    {
        lock (_lock)
        {
            return _opCache.ToList();
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _accCache.Clear();
            _catCache.Clear();
            _opCache.Clear();
        }
    }

    public bool IsEmpty()
    {
        lock (_lock)
        {
            return !_accCache.Any() && !_catCache.Any() && !_opCache.Any();
        }
    }

    public bool IsDirty()
    {
        lock (_lock)
        {
            return _accCache.Any() || _catCache.Any() || _opCache.Any();
        }
    }
}
