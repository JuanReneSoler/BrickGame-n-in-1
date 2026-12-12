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
        Thread.Sleep(250);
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
    char[,] RecalculateGrid(char[,] grid)
    {
      var newGrid = CreateGrid();
      for (var j = 1; j < _height - 1; j++)
        for (var i = 1; i < _width - 1; i++)
        {
          var _isAlive = grid[i, j] == '#';
          newGrid[i, j] = (i, j) switch
          {
            //esquina superiro izquierda
            (1, 1) => neigbordsCalc(_isAlive, [grid[i + 1, j], grid[i, j + 1], grid[i + 1, j + 1]]),
            //border superior 
            (var x, 1) when x > 1 && x < _width - 1 => neigbordsCalc(_isAlive, [grid[i - 1, j], grid[i + 1, j], grid[i - 1, j + 1], grid[i, j + 1], grid[i + 1, j + 1]]),
            //esquina superiro derecha
            (var x, 1) when x == _width - 1 => neigbordsCalc(_isAlive, [grid[i - 1, j], grid[i - 1, j + 1], grid[i, j + 1]]),
            //borde izquierdo
            (1, var y) when y > 1 && y < _height - 1 => neigbordsCalc(_isAlive, [grid[i, j - 1], grid[i + 1, j - 1], grid[i + 1, j], grid[i, j + 1], grid[i + 1, j + 1]]),
            //centro
            (var x, var y) when x > 1 && x < _width - 1 && y > 1 && y < _height - 1 => neigbordsCalc(_isAlive, [grid[i - 1, j - 1], grid[i, j - 1], grid[i + 1, j - 1], grid[i - 1, j], grid[i + 1, j], grid[i - 1, j + 1], grid[i, j + 1], grid[i + 1, j + 1]]),
            //borde derecho
            (var x, var y) when x == _width - 1 && y > 1 && y < _height - 1 => neigbordsCalc(_isAlive, [grid[i - 1, j - 1], grid[i, j - 1], grid[i - 1, j], grid[i - 1, j + 1], grid[i, j + 1]]),
            //esquina inferior izquierda
            (0, var y) when j == _height - 1 => neigbordsCalc(_isAlive, [grid[i, j - 1], grid[i + 1, j - 1], grid[i + 1, j]]),
            //borde infiror
            (var x, var y) when x > 1 && x < _width - 1 && y == _height - 1 => neigbordsCalc(_isAlive, [grid[i - 1, j - 1], grid[i, j - 1], grid[i + 1, j - 1], grid[i - 1, j], grid[i + 1, j]]),
            //esquina inferior derecho
            (var x, var y) when x == _width - 1 && y == _height - 1 => neigbordsCalc(_isAlive, [grid[i - 1, j - 1], grid[i, j - 1], grid[i - 1, j]]),
            _ => ' '
          }
    ;
        }
      return newGrid;
    }

    //
    char neigbordsCalc(bool isAlive, params char[] neigbords)
    {
      var _neigbordsCalc = neigbords.Count(x => x == '#');
      return (isAlive, _neigbordsCalc) switch
      {
        (_, 3) => '#',
        (true, 2) => '#',
        _ => ' ',
      };
    }
    //
    string GridToString(char[,] grid)
    {
      var strBuilder = new StringBuilder();
      for (var j = 0; j < _height; j++)
      {
        for (var i = 0; i < _width; i++)
          strBuilder.Append(grid[i, j]);
        strBuilder.AppendLine();
      }
      return strBuilder.ToString();
    }

    //
    char[,] CreateGrid()
    {
      var grid = new char[_width, _height];
      for (var j = 0; j < _height; j++)
        for (var i = 0; i < _width; i++)
          grid[i, j] = (i + j) % 2 == 0 ? '#' : ' ';
      return grid;
    }
  }
}
