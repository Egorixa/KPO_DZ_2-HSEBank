using HseBank.BankLogic;
using HseBank.Interfaces;

namespace HseBank.Readers
{
    public abstract class ReaderFileTemplate
    {
        public void Read(
            string path,
            IAccManager accManager,
            ICategoryManager categoryManager,
            IOperationManager operationManager)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"File not found: {path}");
            }

            string data = File.ReadAllText(path);

            ParseAccs(data, accManager);
            ParseCategories(data, categoryManager);
            ParseOperations(data, operationManager);
        }

        protected abstract void ParseAccs(string data, IAccManager manager);
        protected abstract void ParseCategories(string data, ICategoryManager manager);
        protected abstract void ParseOperations(string data, IOperationManager manager);
    }
}