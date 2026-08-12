using Game.PokemonSimulator.Monsters;
using Tools.IO;

namespace Game.PokemonSimulator.Battling;

internal unsafe struct BattlingSimulator
{
    private static u8 _turnCount = 1;

    internal void RenderBattleScreen()
    {
        i32 consoleBuffer = 60;
        NativeStringBuffer buffer = new(stackalloc byte[256]);

        NativeConsole.WriteLine(
            "---------------------------------- [BATTLE] ----------------------------------"u8
        );

        /* Line 1 : Names  */
        buffer.Append("| "u8);
        buffer.Append(PokemonPool._instance._myPkmn->_name);
        buffer.PadTo(consoleBuffer);
        buffer.Append(PokemonPool._instance._enemyPkmn->_name);
        NativeConsole.WriteLine(buffer.AsSpan());
        buffer.ResetLength();

        /* Line 2 HP */
        buffer.Append("| HP: "u8);
        buffer.Append(PokemonPool._instance._myPkmn->_hpCurrent);
        buffer.Append("/"u8);
        buffer.Append(PokemonPool._instance._myPkmn->_hpMax);
        buffer.PadTo(consoleBuffer);
        buffer.Append("HP: "u8);
        buffer.Append(PokemonPool._instance._enemyPkmn->_hpCurrent);
        buffer.Append("/"u8);
        buffer.Append(PokemonPool._instance._enemyPkmn->_hpMax);
        NativeConsole.WriteLine(buffer.AsSpan());
        buffer.ResetLength();

        /* Line 3 Condition */
        buffer.Append("| Condition: "u8);
        buffer.Append("None"u8);
        buffer.PadTo(consoleBuffer);
        buffer.Append("Condition: "u8);
        buffer.Append("None"u8);
        NativeConsole.WriteLine(buffer.AsSpan());
        buffer.ResetLength();

        /* Line 4 Weather */
        buffer.Append("| Weather: "u8);
        buffer.Append("Clear"u8);
        buffer.PadTo(consoleBuffer);
        NativeConsole.WriteLine(buffer.AsSpan());
        buffer.ResetLength();

        /* Line 5 Turn */
        NativeConsole.WriteLine("|"u8);
        buffer.Append("| Turn: "u8);
        buffer.Append(_turnCount);
        buffer.PadTo(consoleBuffer);
        NativeConsole.WriteLine(buffer.AsSpan());
        buffer.ResetLength();

        NativeConsole.WriteLine(
            "------------------------------------------------------------------------------"u8
        );
    }

    internal void Victory()
    {
        TypeWriter.Print(PokemonPool._instance._enemyPkmn->_name);
        TypeWriter.PrintLine(" fainted."u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
        TypeWriter.Print("Pokémon Trainer Red has been defeated."u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
    }

    internal void Defeat()
    {
        TypeWriter.Print(PokemonPool._instance._myPkmn->_name);
        TypeWriter.PrintLine(" fainted."u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
        TypeWriter.Print("You have been defeated."u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
    }

    internal static void IncreaseTurnCounter()
    {
        _turnCount++;
    }
}
