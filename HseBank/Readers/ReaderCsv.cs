using System.Globalization;
using CsvHelper;
using HseBank.Interfaces;
using HseBank.Models;
using HseBank.CsvMaps;

namespace HseBank.Readers
{
    public class ReaderCsv : ReaderFileTemplate
    {
        protected override void ParseAccs(string data, IAccManager manager)
        {
            var sections = SplitSections(data);
            if (!sections.TryGetValue("accounts", out var lines))
            {
                throw new InvalidOperationException("No #accounts section found in CSV.");
            }

            using var reader = new StringReader(string.Join("\n", lines));
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<BankAccountMap>();

            var records = csv.GetRecords<BankAccount>().ToList();
            foreach (var acc in records)
            {
                manager.Add(acc);
            }
        }

        protected override void ParseCategories(string data, ICategoryManager manager)
        {
            var sections = SplitSections(data);
            if (!sections.TryGetValue("categories", out var lines))
            {
                throw new InvalidOperationException("No #categories section found in CSV.");
            }

            using var reader = new StringReader(string.Join("\n", lines));
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<CategoryMap>();

            var catRecords = csv.GetRecords<Category>().ToList();
            foreach (var cat in catRecords)
            {
                manager.Add(cat);
            }
        }

        protected override void ParseOperations(string data, IOperationManager manager)
        {
            var sections = SplitSections(data);
            if (!sections.TryGetValue("operations", out var lines))
            {
                throw new InvalidOperationException("No #operations section found in CSV.");
            }

            using var reader = new StringReader(string.Join("\n", lines));
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<OperationMap>();

            var opRecords = csv.GetRecords<Operation>().ToList();
            foreach (var op in opRecords)
            {
                manager.Add(op);
            }
        }

        private Dictionary<string, List<string>> SplitSections(string text)
        {
            var result = new Dictionary<string, List<string>>();
            string? current = null;
            var buffer = new List<string>();

            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("#"))
                {
                    if (current != null && buffer.Count > 0)
                    {
                        result[current] = new List<string>(buffer);
                    }

                    current = trimmed.TrimStart('#').Trim().ToLower();
                    buffer.Clear();
                }
                else if (current != null)
                {
                    buffer.Add(trimmed);
                }
            }

            if (current != null && buffer.Count > 0)
            {
                result[current] = buffer;
            }

            return result;
        }
    }
}
