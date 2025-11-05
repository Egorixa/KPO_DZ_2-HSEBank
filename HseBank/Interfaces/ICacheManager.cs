using HseBank.Models;

namespace HseBank.Interfaces
{
    public interface ICacheManager
    {
        void AddAccount(BankAccount acc);
        void AddCategory(Category cat);
        void AddOperation(Operation op);

        bool IsEmpty();
        bool IsDirty();

        IEnumerable<BankAccount> GetAccounts();
        IEnumerable<Category> GetCategories();
        IEnumerable<Operation> GetOperations();

        void Clear();
    }
}
