namespace HseBank.Interfaces;

public interface IAdapter
{
    (IAccManager, ICategoryManager, IOperationManager) Load(string path);
    public (IAccManager, ICategoryManager, IOperationManager) LoadInTempManagers(string path);
}
