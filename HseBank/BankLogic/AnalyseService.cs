using HseBank.DBWork;
using HseBank.Interfaces;
using HseBank.Models;

namespace HseBank.BankLogic
{
    public class AnalyseService
    {
        private readonly IAccManager _accountManager;
        private readonly ICategoryManager _categoryManager;
        private readonly IOperationManager _operationManager;

        public AnalyseService(IAccManager accountManager, ICategoryManager categoryManager, IOperationManager operationManager)
        {
            _accountManager = accountManager;
            _categoryManager = categoryManager;
            _operationManager = operationManager;
        }

        public decimal GetDiffAcc(int idAcc, DateTime start, DateTime end)
        {
            var acc = _accountManager.GetAll().FirstOrDefault(a => a.Id == idAcc)
                      ?? throw new InvalidOperationException($"Аккаунт {idAcc} не найден");

            var operations = _operationManager.GetAll()
                .Where(x => x.BankAccountId == idAcc && x.Date >= start && x.Date <= end)
                .ToList();

            decimal diff = 0;
            foreach (var op in operations)
            {
                diff += op.Type == TypeOperation.Income ? op.Amount : -op.Amount;
            }
                
            return diff;
        }

        public Dictionary<Category, List<Operation>> GroupByCategoryAccFromCache(CacheProxy proxy, int accId)
        {
            var operations = proxy.GetOperations().Where(o => o.BankAccountId == accId).ToList();
            return operations
                .GroupBy(o => proxy.GetCategories().First(c => c.Id == o.CategoryId))
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        public Dictionary<BankAccount, decimal> GetBalancesAtDate(DateTime date)
        {
            var balances = new Dictionary<BankAccount, decimal>();

            foreach (var acc in _accountManager.GetAll())
            {
                var ops = _operationManager.GetAll()
                    .Where(o => o.BankAccountId == acc.Id && o.Date <= date)
                    .ToList();

                decimal balance = acc.Balance;
                decimal sumOps = ops.Sum(op => op.Type == TypeOperation.Income ? op.Amount : -op.Amount);
                balances[acc] = balance + sumOps;
            }

            return balances;
        }
    }
}
