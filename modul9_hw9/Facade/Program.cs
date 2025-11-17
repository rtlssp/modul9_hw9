namespace modul9_hw9.Facade;


class Program
{
    static void Main()
    {
        TV tv = new TV();
        AudioSystem audio = new AudioSystem();
        DVDPlayer dvd = new DVDPlayer();
        GameConsole console = new GameConsole();

        HomeTheaterFacade homeTheater = new HomeTheaterFacade(tv, audio, dvd, console);

        homeTheater.WatchMovie("Интерстеллар"); 
        homeTheater.EndMovie();                   
        homeTheater.PlayGame("FIFA 25");        
        homeTheater.ListenMusic("Spotify");     
        homeTheater.SetVolume(30);               
    }
}

