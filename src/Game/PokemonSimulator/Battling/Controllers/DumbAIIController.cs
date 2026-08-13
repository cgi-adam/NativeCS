using Tools;

namespace Game.PokemonSimulator.Battling.Controllers;

internal unsafe struct DumbAIController
{
    internal static TurnAction GetChoice()
    {
        TurnAction action = new TurnAction();
        i32 rndNumber = NativeRandom.GenerateRandomInt(1, 2);

        if (rndNumber == 1)
        {
            action.type = ActionType.Attack;
        }

        else if (rndNumber == 2)
        {
            action.type = ActionType.Item;
        }

        return action;
    }
}
