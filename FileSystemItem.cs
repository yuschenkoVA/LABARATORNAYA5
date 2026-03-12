using System;

namespace FileSystemComposite
{
    public abstract class FileSystemItem
    {
        public string Name { get; set; }

        protected FileSystemItem(string name)
        {
            Name = name;
        }

        public abstract long GetSize();

        public virtual void Add(FileSystemItem item)
        {
            throw new NotSupportedException();
        }

        public virtual void Remove(FileSystemItem item)
        {
            throw new NotSupportedException();
        }

        public virtual FileSystemItem? GetChild(int index)
        {
            throw new NotSupportedException();
        }

        public virtual void Delete()
        {
            Console.WriteLine($"Удален элемент: {Name}");
        }
    }
} 