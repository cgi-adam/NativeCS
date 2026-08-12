using Game.PokemonSimulator.Monsters;
using Tools.IO;

namespace Game.PokemonSimulator.Battling.Controllers;

internal unsafe struct FightController
{
    internal readonly void Render()
    {
        Pokemon* firstAttacker = PokemonPool._instance._myPkmn;
        Pokemon* secondAttacker = PokemonPool._instance._enemyPkmn;

        if (PokemonPool._instance._enemyPkmn->_spd > PokemonPool._instance._myPkmn->_spd)
        {
            firstAttacker = PokemonPool._instance._enemyPkmn;
            secondAttacker = PokemonPool._instance._myPkmn;
        }

        ProcessAttack(firstAttacker, secondAttacker);
        GameManager._instance.VerifyHealth();

        if (GameManager._instance._status == GameStatus.Victory || GameManager._instance._status == GameStatus.Defeated)
        {
            GameManager._instance.SetBattleMode(BattleMode.Start);
            BattlingSimulator.IncreaseTurnCounter();
            return;
        }

        ProcessAttack(secondAttacker, firstAttacker);
        GameManager._instance.VerifyHealth();

        GameManager._instance.SetBattleMode(BattleMode.Start);
        BattlingSimulator.IncreaseTurnCounter();
    }

    private readonly void ProcessAttack(Pokemon* attacker, Pokemon* defender)
    {
        NativeConsole.Clear();
        attacker->Attack(defender);

        TypeWriter.Print(attacker->_name);
        TypeWriter.Print(" attacked "u8);
        TypeWriter.Print(defender->_name);
        TypeWriter.PrintLine("!"u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);

        TypeWriter.Print(defender->_name);
        TypeWriter.Print(" took "u8);
        TypeWriter.Print((i32)attacker->GetLastDamage());
        TypeWriter.PrintLine(" damage!"u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);

        if (attacker->_wasLastAttackCritical)
        {
            TypeWriter.PrintLine("Critical hit!"u8);
            NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
        }

        NativeConsole.Clear();
    }
}
