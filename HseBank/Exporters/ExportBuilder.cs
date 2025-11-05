using HseBank.Interfaces;
using HseBank.Models;

namespace HseBank.Exporters
{
    public class ExportBuilder
    {
        private IEnumerable<BankAccount>? _accounts;
        private IEnumerable<Category>? _categories;
        private IEnumerable<Operation>? _operations;
        private string _outputPath = "export.csv";
        private ExportFormat _format = ExportFormat.Csv;

        public ExportBuilder SetAccounts(IEnumerable<BankAccount> accounts)
        {
            _accounts = accounts;
            return this;
        }

        public ExportBuilder SetCategories(IEnumerable<Category> categories)
        {
            _categories = categories;
            return this;
        }

        public ExportBuilder SetOperations(IEnumerable<Operation> operations)
        {
            _operations = operations;
            return this;
        }

        public ExportBuilder SetOutputPath(string path)
        {
            _outputPath = path;
            return this;
        }

        public ExportBuilder SetFormat(ExportFormat format)
        {
            _format = format;
            return this;
        }

        public void BuildAndExport()
        {
            IVisitor visitor;

            switch (_format)
            {
                case ExportFormat.Json:
                    visitor = new ExporterJson();
                    break;
                default:
                    visitor = new ExporterCsv();
                    break;
            }

            if (_accounts != null)
            {
                foreach (var acc in _accounts)
                {
                    acc.Accept(visitor);
                }
            }

            if (_categories != null)
            {
                foreach (var cat in _categories)
                {
                    cat.Accept(visitor);
                }
            }

            if (_operations != null)
            {
                foreach (var op in _operations)
                {
                    op.Accept(visitor);
                }
            }

            File.WriteAllText(_outputPath, visitor.GetResult());
        }
    }
}
