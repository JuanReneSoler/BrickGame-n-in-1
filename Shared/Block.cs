
public class Block
{
  public int I { get; set; }
  public int J { get; set; }
  public char Charter { get; set; }

  private Block(int I, int J, char Charter)
  {
    this.I = I;
    this.J = J;
    this.Charter = Charter;
  }

  public static Block Create(int i, int j, char charter)
  {
    return new Block(i, j, charter);
  }
}
