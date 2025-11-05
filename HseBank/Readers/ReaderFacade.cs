using HseBank.Interfaces;

namespace HseBank.Readers
{
    public class ReaderFacade
    {
        private readonly Dictionary<string, ReaderFileTemplate> _readers;

        public ReaderFacade()
        {
            _readers = new Dictionary<string, ReaderFileTemplate>(StringComparer.OrdinalIgnoreCase)
            {
                [".json"] = new ReaderJson(),
                [".csv"] = new ReaderCsv()
            };
        }

        public void Read(
            string path,
            IAccManager accManager,
            ICategoryManager categoryManager,
            IOperationManager operationManager)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Файл не найден: {path}");
            }

            var ext = Path.GetExtension(path);
            if (!_readers.TryGetValue(ext, out var reader))
            {
                throw new NotSupportedException($"Неподдерживаемое расширение файла: {ext}");
            }

            reader.Read(path, accManager, categoryManager, operationManager);
        }

        public void RegisterReader(string extension, ReaderFileTemplate reader)
        {
            _readers[extension] = reader;
        }
    }
}