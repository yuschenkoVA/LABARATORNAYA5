
namespace FileSystemComposite
{
    public class FileSystemDemo
    {
        public void Run()
        {
            Console.WriteLine(" COMPOSITE PATTERN D\n");

            Folder root = new Folder("Root");
            Folder docs = new Folder("Documents");
            Folder pics = new Folder("Pictures");
            Folder work = new Folder("Work");

            File resume = new File("resume.docx", 1024);
            File notes = new File("notes.txt", 215);
            File photo1 = new File("vacation.jpg", 3580);
            File photo2 = new File("family.png", 4210);
            File report = new File("report.pdf", 5120);
            File config = new File("config.ini", 50);

            docs.Add(resume);
            docs.Add(notes);

            pics.Add(photo1);
            pics.Add(photo2);

            work.Add(report);
            work.Add(config);
            docs.Add(work);

            root.Add(docs);
            root.Add(pics);

            Console.WriteLine("File System Structure:");
            root.PrintStructure();

            Console.WriteLine($"\nRoot size: {root.GetSize()} bytes");
            Console.WriteLine($"Documents size: {docs.GetSize()} bytes");
            Console.WriteLine($"Pictures size: {pics.GetSize()} bytes");

            Console.WriteLine($"\nFirst item in root: {root.GetChild(0)?.Name}");

            Console.WriteLine($"\nDeleting Documents folder...");
            docs.Delete();

            Console.WriteLine($"\nFinal structure:");
            root.PrintStructure();
        }
    }
}
