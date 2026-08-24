using ConsoleApp1.LoopState;
using ConsoleApp1.Server.Model;
using ConsoleApp1.Server.Model.Hero;

namespace ConsoleApp1.Server.Controller.GameCommand.ExplorationCommands;

public class AbstractExplorationCommand
{
    public int Id { get; set; }
    protected GameContext GameContext = null!;
    
    public bool CanExecute()
    {
        Hero? hero = null;
        foreach (var temp in GameContext.Map.heroes)
        {
            if (temp != null && temp.Id == Id)
            {
                hero = temp;
                break;
            }
        }

        if (hero == null) return false;
        hero.HeroStateContext.Update(hero.Position, GameContext.Map);

        if (hero.HeroStateContext.ActionState is ExplorationState) return true;
        return false;
    }
}