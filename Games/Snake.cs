using System.Text;

public class Snake
{
  ///Action tu run snake game.
  public static void Run()
  {
    ConsoleKey _key = ConsoleKey.None;//teclas presionadas por teclado
    bool _isRunning = true;
    var width = Console.BufferWidth - 1;
    var height = Console.BufferHeight - 1;
    char[,] _matrix = CreateGrid();//matrix de elementos en pantalla.
    var x = width / 2;
    var y = height / 2;
    var snake = new Block[]{
      Block.Create(x,y,'>'),
      Block.Create(x-1,y,'0'),
      Block.Create(x-2,y,'0'),
      Block.Create(x-3,y,'0'),
      Block.Create(x-4,y,'0'),
      Block.Create(x-5,y,'0'),
      Block.Create(x-6,y,'0'),
      Block.Create(x-7,y,'0'),
      Block.Create(x-8,y,'0'),
      Block.Create(x-9,y,'0'),
    };
    var fruit = Block.Create(Random.Shared.Next(0, width), Random.Shared.Next(0, height), '@');
    var sleep = 100;
    Console.CursorVisible = false;
    try
    {
      while (_isRunning)
      {
        string str = GridToString(_matrix);//convierto la matrix en algo visible en pantalla.
        Console.SetCursorPosition(0, 0);
        Console.Write(str);
        if (Console.KeyAvailable)// si se presiona una tecla el programa la captura;
          _key = Console.ReadKey(true).Key;
        //insertando componentes al amatrix
        var _newMatrix = CreateGrid();
        Array.ForEach(snake, block => { _newMatrix[block.I, block.J] = block.Charter; });
        _newMatrix[fruit.I, fruit.J] = fruit.Charter;
        //
        snake = _key switch
        {
          ConsoleKey.UpArrow or ConsoleKey.K => Up(snake)
          ,
          ConsoleKey.DownArrow or ConsoleKey.J => Down(snake)
          ,
          ConsoleKey.RightArrow or ConsoleKey.L => Rigth(snake)
          ,
          ConsoleKey.LeftArrow or ConsoleKey.H => Left(snake)
          ,
          ConsoleKey.Q => stop()
          ,
          ConsoleKey.Enter => snake
          ,
          _ => snake
        };
        Block[] stop()
        {
          _isRunning = false;
          return snake;
        }
        //haciendo que snake cresca y la se genere una nueva fruta.
        if (snake[0].I == fruit.I && snake[0].J == fruit.J)
        {
          snake = Eat(snake, fruit);
          fruit = Block.Create(Random.Shared.Next(0, width), Random.Shared.Next(0, height), '@');
        }
        _matrix = _newMatrix;
        Thread.Sleep(sleep);
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine(ex);
      Console.ReadKey(true);
    }
    finally
    {
      //de limpia la consola ala terminar
      Console.CursorVisible = true;
      Console.Clear();
    }

    //
    Block[] Up(Block[] snake)
    {
      snake[0].Charter = '0';
      var newPosition = (i: snake[0].I, j: snake[0].J - 1);
      Array.Copy(snake, 0, snake, 1, snake.Length - 1);
      snake[0] = Block.Create(newPosition.i, newPosition.j, '^');
      return snake;
    }

    //
    Block[] Down(Block[] snake)
    {
      var newPosition = (i: snake[0].I, j: snake[0].J + 1);
      snake[0].Charter = '0';
      Array.Copy(snake, 0, snake, 1, snake.Length - 1);
      snake[0] = Block.Create(newPosition.i, newPosition.j, 'v');
      return snake;
    }

    //
    Block[] Left(Block[] snake)
    {
      var newPosition = (i: snake[0].I - 1, j: snake[0].J);
      snake[0].Charter = '0';
      Array.Copy(snake, 0, snake, 1, snake.Length - 1);
      snake[0] = Block.Create(newPosition.i, newPosition.j, '<');
      return snake;
    }

    //
    Block[] Rigth(Block[] snake)
    {
      var newPosition = (i: snake[0].I + 1, j: snake[0].J);
      snake[0].Charter = '0';
      Array.Copy(snake, 0, snake, 1, snake.Length - 1);
      snake[0] = Block.Create(newPosition.i, newPosition.j, '>');
      return snake;
    }

    //
    Block[] Eat(Block[] snake, Block fruit)
    {
      fruit.Charter = snake[0].Charter;
      snake[0].Charter = '0';
      Block[] newSnake = [fruit, .. snake];
      return newSnake;
    }

    //
    string GridToString(char[,] grid)
    {
      //convierto la funcion en algo que se puede ver pon pantalla.
      var str = new StringBuilder();
      for (var j = 0; j < height; j++)
      {
        for (var i = 0; i < width; i++)
          str.Append(grid[i, j]);
        str.AppendLine();
      }
      return str.ToString();
    }

    // 
    char[,] CreateGrid()
    {
      var grid = new char[width, height];//se crea la matrix vacía
                                         //dimensiono la matrix con bloques neutros
      for (var j = 0; j < height; j++)
      {
        for (var i = 0; i < width; i++)
          grid[i, j] = ' ';
      }
      return grid;
    }
  }
}
