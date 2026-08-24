namespace ConsoleApp1.Shared.ShallowModel;

public class ShallowEnemy
{
    public int Id { get; set; }
    public int Hp{get; set;}
    public string Name { get; set; } = null!;
    public char Symbol { get; set; }
    public Position Pos { get; set; } = null!;
}