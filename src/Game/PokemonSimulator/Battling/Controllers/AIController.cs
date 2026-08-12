using Tools.IO;

namespace Game.PokemonSimulator.Battling.Controllers;

internal unsafe struct AIController
{
    internal static TurnAction GetChoice()
    {
        TurnAction action = new TurnAction();
        action.type = ActionType.Attack;

        return action;
    }
}
