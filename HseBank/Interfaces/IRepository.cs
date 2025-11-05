namespace HseBank.Interfaces;

public interface IRepository<T>
{
    void Add(T item);
    void Change(T oldItem, T newItem);
    void Remove(T item);
    void Clear();
    int Count();
    IEnumerable<T> GetAll();
}