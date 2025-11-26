namespace ConsoleApp1;

public class MenuScreen : Screen
{
    private readonly List<string> _items;

    private readonly List<string> _targets;

    private int _selected;

    public MenuScreen(List<string> items, List<string> targets)
    {
        _items = items;
        _targets = targets;
    }


    // перевизначення метода з базового класа Screen
    public override void Show(ScreenManager screenManager)
    {
        ConsoleKey key;
        do
        {
            Draw();
            key = Console.ReadKey(true).Key;



        } while (true);
    }

    private void Draw()
    {

    }
}
