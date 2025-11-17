namespace modul9_hw9.Facade;

public class AudioSystem
{
    public void On() => Console.WriteLine("Аудиосистема включена");
    public void Off() => Console.WriteLine("Аудиосистема выключена");
    public void SetVolume(int level) => Console.WriteLine($"Громкость установлена на {level}");
    public void SetInput(string source) => Console.WriteLine($"Аудиосистема установлена на источник {source}");
}