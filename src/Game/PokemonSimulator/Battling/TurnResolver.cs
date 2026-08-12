using Game.PokemonSimulator.Monsters;
using Tools.IO;

namespace Game.PokemonSimulator.Battling;

internal unsafe struct TurnResolver
{
    internal void ResolveTurn(TurnAction pAction, TurnAction eAction)
    {
        if (pAction.type == ActionType.Item && eAction.type == ActionType.Attack)
        {
            ExecuteItem(PokemonPool._instance._myPkmn);
            ExecuteAttack(PokemonPool._instance._enemyPkmn, PokemonPool._instance._myPkmn);
        }
        else if (pAction.type == ActionType.Attack && eAction.type == ActionType.Attack)
        {
            /* --- IF PLAYER IS FASTER --- */
            if (PokemonPool._instance._myPkmn->_spd >= PokemonPool._instance._enemyPkmn->_spd)
            {
                ExecuteAttack(PokemonPool._instance._myPkmn, PokemonPool._instance._enemyPkmn);
                GameManager._instance.VerifyHealth();

                if (GameManager._instance._status == GameStatus.Active)
                {
                    ExecuteAttack(PokemonPool._instance._enemyPkmn, PokemonPool._instance._myPkmn);
                    GameManager._instance.VerifyHealth();
                }
            }

            /* --- IF ENEMY IS FASTER --- */
            else
            {
                ExecuteAttack(PokemonPool._instance._enemyPkmn, PokemonPool._instance._myPkmn);
                GameManager._instance.VerifyHealth();

                if (GameManager._instance._status == GameStatus.Active)
                {
                    ExecuteAttack(PokemonPool._instance._myPkmn, PokemonPool._instance._enemyPkmn);
                    GameManager._instance.VerifyHealth();
                }
            }
        }
    }

    private void ExecuteAttack(Pokemon* attacker, Pokemon* defender)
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

    private void ExecuteItem(Pokemon* target)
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
    }
}
