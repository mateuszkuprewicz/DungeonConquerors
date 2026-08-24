using System.Text.Json.Serialization;

namespace ConsoleApp1.Shared.ShallowModel;

public class ShallowMap
{
    public int PlayerId { get; set; }
    public TyleType[][] TyleTypes { get; init; } = null!;
    public ShallowItem?[][] Map {get; set;} = null!;
    public ShallowEnemy?[][] Enemies {get; set;} = null!;
    public List<ShallowHero> Heroes {get; set;} = null!;


    public ShallowMap(ShallowItem?[][] map, TyleType[][] types, ShallowEnemy?[][] enemies, List<ShallowHero> heroes)
    {
        Map = map;
        Enemies = enemies;
        Heroes = heroes;
        TyleTypes = types;
    } 
    
    [JsonConstructor] 
    public ShallowMap() { }
}

public enum TyleType
{
    Wall,
    Normal
}