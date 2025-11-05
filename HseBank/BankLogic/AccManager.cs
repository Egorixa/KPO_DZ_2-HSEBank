using HseBank.Models;
using HseBank.Interfaces;

namespace HseBank.BankLogic
{
    public class AccManager : IAccManager
    {
        private readonly List<BankAccount> _repo;

        public AccManager()
        {
            _repo = [];
        }
        public void Add(BankAccount item) => _repo.Add(item);

        public void Change(BankAccount oldItem, BankAccount newItem)
        {
            var idx = _repo.IndexOf(oldItem);
            _repo[idx] = newItem;
        }
        public void Remove(BankAccount item) => _repo.Remove(item);
        public void Clear() => _repo.Clear();
        public int Count() => _repo.Count;
        public IEnumerable<BankAccount> GetAll() => _repo.ToList();
    }
}