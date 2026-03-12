
namespace FileSystemComposite
{
    public class Folder : FileSystemItem
    {
        private List<FileSystemItem> _items = new List<FileSystemItem>();

        public Folder(string name) : base(name) { }

        public override long GetSize()
        {
            long total = 0;
            foreach (var item in _items)
                total += item.GetSize();
            return total;
        }

        public override void Add(FileSystemItem item)
        {
            _items.Add(item);
        }

        public override void Remove(FileSystemItem item)
        {
            _items.Remove(item);
        }

        public override FileSystemItem? GetChild(int index)
        {
            if (index >= 0 && index < _items.Count)
                return _items[index];
            return null;
        }

        public override void Delete()
        {
            Console.WriteLine($"Удаление папки: {Name}");
            foreach (var item in _items)
                item.Delete();
            _items.Clear();
        }

        
        public int GetChildrenCount()
        {
            return _items.Count;
        }

        public void PrintStructure(string indent = "")
        {
            Console.WriteLine($"{indent}📁 {Name} ({GetSize()} байт)");
            foreach (var item in _items)
            {
                if (item is Folder f)
                    f.PrintStructure(indent + "  ");
                else
                    Console.WriteLine($"{indent}  📄 {item.Name} ({item.GetSize()} байт)");
            }
        }
    }
}
