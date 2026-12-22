using System.Text;

class GameOfLife
{
  public static void Run()
  {
    ConsoleKey _key = ConsoleKey.None;
    int _width = Console.BufferWidth - 1;
    int _height = Console.BufferHeight - 1;
    var _grid = CreateGrid();
    Console.CursorVisible = false;
    try
    {
      while (_key != ConsoleKey.Q)
      {
        Console.SetCursorPosition(0, 0);
        Console.Write(GridToString(_grid));
        if (Console.KeyAvailable)
          _key = Console.ReadKey(true).Key;
        _grid = RecalculateGrid(_grid);
        Thread.Sleep(300);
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

    //
    bool[,] RecalculateGrid(bool[,] grid)
    {
      var newGrid = CreateGrid();
      for (var j = 0; j < _height; j++)
        for (var i = 0; i < _width; i++)
        {
          try
          {
            newGrid[i, j] = neigbordsCalc(grid[i, j], [
                grid[i-1,j-1],grid[i,j-1],grid[i+1,j-1],
                grid[i-1,j], grid[i+1,j],
                grid[i-1,j+1],grid[i,j+1],grid[i+1,j+1]
            ]);
          }
          catch
          {
            newGrid[i, j] = grid[i, j];
          }
        }
      return newGrid;
    }

    //
    bool neigbordsCalc(bool isAlive, params bool[] neigbords)
    {
      var _neigbordsCalc = neigbords.Count(x => x);
      return (isAlive, _neigbordsCalc) switch
      {
        (true, 2 or 3) => true,
        (false, 3) => true,
        _ => false,
      };
    }
    //
    string GridToString(bool[,] grid)
    {
      var strBuilder = new StringBuilder();
      for (var j = 0; j < _height; j++)
      {
        for (var i = 0; i < _width; i++)
          strBuilder.Append(grid[i, j] ? '#' : ' ');
        strBuilder.AppendLine();
      }
      return strBuilder.ToString();
    }

    //
    bool[,] CreateGrid()
    {
      var grid = new bool[_width, _height];
      for (var j = 0; j < _height; j++)
        for (var i = 0; i < _width; i++)
          grid[i, j] = Random.Shared.Next(100) < 30;
      return grid;
    }
  }
}
