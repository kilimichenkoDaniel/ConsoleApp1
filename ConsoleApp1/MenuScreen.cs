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

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _selected = (_selected == 0) ? _items.Count - 1 : _selected - 1;
                    break;
                
                case ConsoleKey.DownArrow:
                    _selected = (_selected  + 1) % _items.Count;
                break;

                case ConsoleKey.Enter:
                    screenManager.Navigate(_targets[_selected]);
                    return;

                case ConsoleKey.Escape:
                    return;
            }

        } while (true);
    }

    private void Draw()
    {
        Console.Clear();
        Console.WriteLine("Меню (ESC - назад)\n");

        for (int i = 0; i < _items.Count; i++)
        {
            if (i == _selected)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($">{_items[i]}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($" {_items[i]}");
            }
        }
    }
}
