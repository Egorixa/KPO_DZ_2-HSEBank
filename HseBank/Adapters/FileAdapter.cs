using HseBank.Readers;
using HseBank.Interfaces;
using HseBank.BankLogic;

namespace HseBank.Adapters
{
    public class FileAdapter : IAdapter
    {
        private readonly IAccManager _accManager;
        private readonly ICategoryManager _categoryManager;
        private readonly IOperationManager _operationManager;

        public FileAdapter(IAccManager accManager, ICategoryManager categoryManager, IOperationManager operationManager)
        {
            _accManager = accManager;
            _categoryManager = categoryManager;
            _operationManager = operationManager;
        }
        public (IAccManager, ICategoryManager, IOperationManager) Load(string path)
        {
            new ReaderFacade().Read(path, _accManager, _categoryManager, _operationManager);
            return (_accManager, _categoryManager, _operationManager);
        }
        public (IAccManager, ICategoryManager, IOperationManager) LoadInTempManagers(string path)
        {
            var tempAccManager = new AccManager();
            var tempCatManager = new CategoryManager();
            var tempOpManager = new OperationManager();

            new ReaderFacade().Read(path, tempAccManager, tempCatManager, tempOpManager);
            return (tempAccManager, tempCatManager, tempOpManager);
        }
    }
}
