namespace FileSystemComposite
{
    public class File : FileSystemItem
    {
        private long _size;

        public File(string name, long size) : base(name)
        {
            _size = size;
        }

        public override long GetSize()
        {
            return _size;
        }

        public override void Delete()
        {
            Console.WriteLine($"Удален файл: {Name} ({_size} байт)");
        }
    }
}
