using HseBank.Models;
using HseBank.Interfaces;

namespace HseBank.BankLogic
{
    public class OperationManager : IOperationManager
    {
        private readonly List<Operation> _repo;

        public OperationManager()
        {
            _repo = [];
        }
        public void Add(Operation item) => _repo.Add(item);

        public void Change(Operation oldItem, Operation newItem)
        {
            var idx = _repo.IndexOf(oldItem);
            _repo[idx] = newItem;
        }
        public void Remove(Operation item) => _repo.Remove(item);
        public void Clear() => _repo.Clear();
        public int Count() => _repo.Count;
        public IEnumerable<Operation> GetAll() => _repo.ToList();
    }
}