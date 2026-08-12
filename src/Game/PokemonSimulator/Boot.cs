using Tools.IO;
using Game.PokemonSimulator.Battling;
using Game.PokemonSimulator.Monsters;

namespace Game.PokemonSimulator;

internal unsafe struct Boot
{
    private Configs configs;

    internal void StartGame()
    {
        Configs.configs.ConfigureSettings();
        InitialiseFight();
        GameManager._instance.Start();
    }

    readonly void InitialiseFight()
    {
        PokemonPool._instance.ConstructPokemon();
        TypeWriter.PrintLine("You are fighting against Pokémon Trainer Red!"u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
        TypeWriter.Print("Red sent out "u8);
        TypeWriter.Print(PokemonPool._instance._enemyPkmn->_name);
        TypeWriter.Print("."u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
        NativeConsole.Clear();
    }

    private ReadOnlySpan<u8> DisplayMenuText(BattleMode panel) => panel switch
    {
        BattleMode.Start => "[MENU]"u8,
        BattleMode.Fight => "[MENU] > [FIGHT]"u8,
        BattleMode.Items => "[MENU] > [ITEMS]"u8,
        BattleMode.Switch => "[MENU] > SWITCH [POKÉMON]"u8,
        _ => "[MENU]"u8,
    };
}
