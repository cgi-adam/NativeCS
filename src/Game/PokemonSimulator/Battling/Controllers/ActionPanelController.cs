using Tools.IO;

namespace Game.PokemonSimulator.Battling.Controllers;

internal unsafe struct ActionPanelController
{
    internal void Render()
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

        switch (choice)
        {
            case 1:
                GameManager._instance.SetBattleMode(BattleMode.Fight);
                break;
            case 2:
                GameManager._instance.SetBattleMode(BattleMode.Items);
                break;
            case 3:
                GameManager._instance.SetBattleMode(BattleMode.Switch);
                break;
            default:
                GameManager._instance.Quit();
                break;
        }
    }
}
