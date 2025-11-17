namespace modul9_hw9.Composite;

class Program
{
    static void Main()
    {
        File file1 = new File("Документ.txt", 120);
        File file2 = new File("Фото.jpg", 2048);
        File file3 = new File("Видео.mp4", 10240);
        File file4 = new File("Музыка.mp3", 5120);
        
        Directory root = new Directory("Корневая");
        Directory documents = new Directory("Документы");
        Directory media = new Directory("Медиа");
        Directory music = new Directory("Музыка");
        
        root.Add(documents);
        root.Add(media);

        documents.Add(file1);
        media.Add(file2);
        media.Add(file3);
        media.Add(music);
        music.Add(file4);
        
        root.Display();
        
        Console.WriteLine($"\nОбщий размер корневой папки: {root.GetSize()} KB");
    }
}
