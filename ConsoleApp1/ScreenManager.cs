namespace ConsoleApp1;

public class ScreenManager
{
    private readonly Dictionary<string, Screen> _screens = new();

    public void Register(string screenName, Screen screen) => _screens[screenName] = screen;

    public void Navigate(string screenName)
    {

        Console.Clear();
        if (_screens.TryGetValue(screenName, out var screen))
            screen.Show(this);
        else
            throw new ArgumentException($"Screen {screenName} not found");
    }
}
