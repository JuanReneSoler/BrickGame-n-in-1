class GameOfLife
{
  public static void Run()
  {
    ConsoleKey _key = ConsoleKey.None;
    while (_key != ConsoleKey.Q)
    {
      if (Console.KeyAvailable)
        _key = Console.ReadKey(true).Key;
    }
  }
}
