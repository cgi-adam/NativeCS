using Game.PokemonSimulator.Monsters;
using Tools.IO;

namespace Game.PokemonSimulator.Battling.Controllers;

internal unsafe struct ItemController
{
    internal void Render()
    {
        NativeConsole.Clear();

        i16 superPotionHealAmount = 50;
        Pokemon* pkmnToHeal = PokemonPool._instance._myPkmn;
        pkmnToHeal->_hpCurrent += superPotionHealAmount;

        if (pkmnToHeal->_hpCurrent > pkmnToHeal->_hpMax)
        {
            pkmnToHeal->_hpCurrent = pkmnToHeal->_hpMax;
        }

        TypeWriter.Print("You used a Super Potion on "u8);
        TypeWriter.Print(PokemonPool._instance._myPkmn->_name);
        TypeWriter.Print("."u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
        NativeConsole.CreateGapLines();
        TypeWriter.Print("It healed 50 HP!"u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);

        NativeConsole.Clear();
        GameManager._instance.SetBattleMode(BattleMode.Start);
        BattlingSimulator.IncreaseTurnCounter();
    }
}
