namespace modul9_hw9.Facade;

public class DVDPlayer
{
    public void Play(string movie) => Console.WriteLine($"DVD воспроизводит фильм '{movie}'");
    public void Pause() => Console.WriteLine("DVD на паузе");
    public void Stop() => Console.WriteLine("DVD остановлен");
}