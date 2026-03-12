using System.Text;
using FileSystemComposite;
using File = FileSystemComposite.File;

namespace FileSystemAdapter
{
    public class FileSystemAdapter : IFileSystem
    {
        private FileSystemItem _root;

        public FileSystemAdapter(FileSystemItem root)
        {
            _root = root;
        }

        public List<string> ListItems(string path)
        {
            var items = new List<string>();
            var item = FindItem(path);

            if (item is Folder folder)
            {
               
                for (int i = 0; i < folder.GetChildrenCount(); i++)
                {
                    var child = folder.GetChild(i);
                    if (child != null)
                        items.Add(child.Name);
                }
            }

            return items;
        }

        public byte[] ReadFile(string path)
        {
            var item = FindItem(path);
            if (item is File file)
            {
                string content = $"Содержимое файла {file.Name} размером {file.GetSize()} байт";
                return Encoding.UTF8.GetBytes(content);
            }
            return new byte[0];
        }

        public void WriteFile(string path, byte[] data)
        {
            Console.WriteLine($"Запись {data.Length} байт в {path}");
        }

        public void DeleteItem(string path)
        {
            var item = FindItem(path);
            if (item != null)
            {
                if (item is Folder folder)
                {
                    while (folder.GetChildrenCount() > 0)
                    {
                        var child = folder.GetChild(0);
                        if (child != null)
                        {
                            if (child is Folder childFolder)
                            {
                                DeleteItem(path + "/" + child.Name);
                            }
                            folder.Remove(child);
                        }
                    }
                }
                item.Delete();
            }
        }

        private FileSystemItem? FindItem(string path)
        {
            if (string.IsNullOrEmpty(path) || path == "/" || path == "\\")
                return _root;

            string cleanPath = path.TrimStart('/', '\\').TrimEnd('/', '\\');
            string[] parts = cleanPath.Split(new char[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);

            FileSystemItem current = _root;

            foreach (string part in parts)
            {
                if (current is Folder folder)
                {
                    bool found = false;
                    for (int i = 0; i < folder.GetChildrenCount(); i++)
                    {
                        var child = folder.GetChild(i);
                        if (child != null && child.Name.Equals(part, StringComparison.OrdinalIgnoreCase))
                        {
                            current = child;
                            found = true;
                            break;
                        }
                    }
                    if (!found) return null;
                }
                else
                {
                    return null;
                }
            }
            return current;
        }
    }
}