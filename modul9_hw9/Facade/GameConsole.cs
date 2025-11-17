namespace modul9_hw9.Facade;

public class GameConsole
{
    public void On() => Console.WriteLine("Игровая консоль включена");
    public void Off() => Console.WriteLine("Игровая консоль выключена");
    public void PlayGame(string game) => Console.WriteLine($"Запуск игры '{game}' на консоли");
}