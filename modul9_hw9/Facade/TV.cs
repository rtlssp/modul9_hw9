namespace modul9_hw9.Facade;

public class TV
{
    public void On() => Console.WriteLine("TV включен");
    public void Off() => Console.WriteLine("TV выключен");
    public void SetChannel(string channel) => Console.WriteLine($"TV переключен на канал {channel}");
}