using HseBank.Models;
using HseBank.Interfaces;

namespace HseBank.BankLogic
{
    public class CategoryManager : ICategoryManager
    {
        private readonly List<Category> _repo;

        public CategoryManager()
        {
            _repo = [];
        }
        public void Add(Category item) => _repo.Add(item);

        public void Change(Category oldItem, Category newItem)
        {
            var idx = _repo.IndexOf(oldItem);
            _repo[idx] = newItem;
        }
        public void Remove(Category item) => _repo.Remove(item);
        public void Clear() => _repo.Clear();
        public int Count() => _repo.Count;
        public IEnumerable<Category> GetAll() => _repo.ToList();
    }
}