using System;
using FileSystemComposite;
using FileSystemAdapter;
using File = FileSystemComposite.File;
using Adapter = FileSystemAdapter.FileSystemAdapter;

namespace FileSystemApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("COMPOSITE\n");
            new FileSystemComposite.FileSystemDemo().Run();

            Console.WriteLine("\nADAPTER\n");

            Folder root = new Folder("Root");
            Folder docs = new Folder("Documents");
            Folder pics = new Folder("Pictures");

            docs.Add(new File("resume.docx", 1024));
            docs.Add(new File("notes.txt", 215));
            pics.Add(new File("photo.jpg", 3580));
            pics.Add(new File("image.png", 4210));

            root.Add(docs);
            root.Add(pics);

            IFileSystem fs = new Adapter(root);

            Console.WriteLine("Содержимое корня:");
            foreach (var item in fs.ListItems("Root"))
                Console.WriteLine($"  - {item}");

            Console.WriteLine("\nFACADE\n");

            Folder backupRoot = new Folder("Backup");
            IFileSystem backupFs = new Adapter(backupRoot);

            var facade = new SyncFacade(fs, backupFs);

            facade.SyncFolder("Root/Documents", "Backup/Documents");
            facade.Backup("Root/Pictures", "Backup/Pictures");

            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
}