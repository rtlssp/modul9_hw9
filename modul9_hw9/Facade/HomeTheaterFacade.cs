namespace modul9_hw9.Facade;

public class HomeTheaterFacade
{
    private TV tv;
    private AudioSystem audio;
    private DVDPlayer dvd;
    private GameConsole console;

    public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole console)
    {
        this.tv = tv;
        this.audio = audio;
        this.dvd = dvd;
        this.console = console;
    }
    
    public void WatchMovie(string movie, string channel = "Netflix")
    {
        Console.WriteLine("\n--- Подготовка к просмотру фильма ---");
        tv.On();
        tv.SetChannel(channel);
        audio.On();
        audio.SetVolume(20);
        audio.SetInput("TV");
        dvd.Play(movie);
        Console.WriteLine("--- Система готова к просмотру ---\n");
    }
    
    public void EndMovie()
    {
        Console.WriteLine("\n--- Выключение системы ---");
        dvd.Stop();
        tv.Off();
        audio.Off();
        console.Off();
        Console.WriteLine("--- Система выключена ---\n");
    }
    
    public void PlayGame(string game)
    {
        Console.WriteLine("\n--- Подготовка к игре ---");
        console.On();
        tv.On();
        tv.SetChannel("Game Mode");
        audio.On();
        audio.SetVolume(15);
        audio.SetInput("Console");
        console.PlayGame(game);
        Console.WriteLine("--- Игра запущена ---\n");
    }
    
    public void ListenMusic(string source = "Radio")
    {
        Console.WriteLine("\n--- Включение музыки ---");
        tv.On();
        audio.On();
        audio.SetVolume(25);
        audio.SetInput(source);
        Console.WriteLine("--- Музыка играет ---\n");
    }
    
    public void SetVolume(int level)
    {
        audio.SetVolume(level);
    }
}
