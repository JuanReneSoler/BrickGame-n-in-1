var _isRunning = true;
Console.CursorVisible = false;
Console.Clear();
ConsoleKey _key = ConsoleKey.None;
var index = 0;
var games = new Dictionary<int, Action>
{
  {0, Snake.Run},
  {1, GameOfLife.Run},
  {2, ()=>{_isRunning = false;}}
};
var totalGames = games.Count - 1;
try
{
  while (_isRunning)
  {
    Console.SetCursorPosition(0, 0);
    Console.Write(@$"
      BrickGame
      {calculateIndex(0)}Snake Game
      {calculateIndex(1)}Game of Life 
      {calculateIndex(2)}Quit
      ");
    if (Console.KeyAvailable)
      _key = Console.ReadKey(true).Key;
    switch (_key)
    {
      case ConsoleKey.UpArrow or ConsoleKey.K:
        _key = ConsoleKey.None;
        if (index > 0) index--;
        else index = 0;
        break;
      case ConsoleKey.DownArrow or ConsoleKey.J:
        _key = ConsoleKey.None;
        if (index < totalGames) index++;
        else index = totalGames;
        break;
      case ConsoleKey.Enter or ConsoleKey.Spacebar:
        _key = ConsoleKey.None;
        games[index]();
        break;
    }
    Thread.Sleep(100);
  }
}
catch (Exception ex)
{
  Console.Write(ex);
  Console.ReadKey(true);
}
finally
{
  Console.CursorVisible = true;
  Console.Clear();
}
string calculateIndex(int position) => position == index ? "=>" : "  ";
