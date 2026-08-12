using Tools.IO;

namespace Game.PokemonSimulator.Battling.Controllers;

internal unsafe struct ActionPanelController
{
    internal TurnAction GetPlayerChoice()
    {
        TypeWriter.PrintLine("Choose an Action\n"u8);
        NativeConsole.Write("[1] "u8);
        TypeWriter.PrintLine("Fight"u8);
        NativeConsole.Write("[2] "u8);
        TypeWriter.PrintLine("Items"u8);
        NativeConsole.Write("[3] "u8);
        TypeWriter.PrintLine("Switch Pokémon"u8);
        NativeConsole.CreateGapLines();
        NativeConsole.Write("> "u8);

        i32 choice = NativeConsole.ReadInt();
        TurnAction action = new TurnAction();

        switch (choice)
        {
            case 1:
                action.type = ActionType.Attack;
                break;
            case 2:
                action.type = ActionType.Item;
                break;
            case 3:
                action.type = ActionType.Switch;
                break;
            default:
                GameManager._instance.Quit();
                break;
        }

        return action;
    }

    internal TurnAction GetEnemyChoice()
    {
        TurnAction action = new TurnAction();
        action.type = ActionType.Attack;

        return action;
    }
}
