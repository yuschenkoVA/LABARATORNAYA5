using System;
using System.Collections.Generic;

namespace FileSystemAdapter
{
    public class SyncFacade
    {
        private IFileSystem _source;
        private IFileSystem _target;

        public SyncFacade(IFileSystem source, IFileSystem target)
        {
            _source = source;
            _target = target;
        }

        public void SyncFolder(string sourcePath, string targetPath)
        {
            Console.WriteLine($"\n Синхронизация {sourcePath} -> {targetPath} ---");

            var items = _source.ListItems(sourcePath);

            foreach (var item in items)
            {
                string sourceItemPath = $"{sourcePath}/{item}";
                string targetItemPath = $"{targetPath}/{item}";

                var data = _source.ReadFile(sourceItemPath);
                _target.WriteFile(targetItemPath, data);

                Console.WriteLine($"Синхронизирован: {item}");
            }

            Console.WriteLine("Синхронизация завершена");
        }

        public void Backup(string sourcePath, string backupPath)
        {
            Console.WriteLine($"\n Создание резервной копии {sourcePath} -> {backupPath} ---");

            try
            {
                var items = _source.ListItems(sourcePath);

                foreach (var item in items)
                {
                    string sourceItemPath = $"{sourcePath}/{item}";
                    string backupItemPath = $"{backupPath}/{item}";

                    var data = _source.ReadFile(sourceItemPath);
                    _target.WriteFile(backupItemPath, data);

                    Console.WriteLine($"Скопировано: {item}");
                }

                Console.WriteLine("Резервное копирование завершено");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при резервном копировании: {ex.Message}");
            }
        }
    }
}
