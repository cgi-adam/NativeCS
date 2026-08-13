using Tools.IO;
using Game.PokemonSimulator.Monsters;
using Game.PokemonSimulator.Battling;
using Game.PokemonSimulator.Battling.Controllers;

namespace Game.PokemonSimulator;

internal unsafe struct GameManager
{
    internal static GameManager _instance;
    internal GameStatus _status;

    internal TurnAction playerAction;
    internal TurnAction enemyAction;

    private TurnResolver turnResolver;
    private BattlingSimulator battlingSimulator;

    private delegate*<TurnAction> _p1Brain;
    private delegate*<TurnAction> _p2Brain;

    internal void Start()
    {
        _status = GameStatus.Active;

        _p1Brain = &HumanController.GetChoice;
        _p2Brain = &DumbAIController.GetChoice;

        while (_status == GameStatus.Active)
        {
            battlingSimulator.RenderBattleScreen();

            playerAction = _p1Brain();
            enemyAction = _p2Brain();

            turnResolver.ResolveTurn(playerAction, enemyAction);
            BattlingSimulator.IncreaseTurnCounter();
        }

        NativeConsole.Clear();

        if (_status == GameStatus.Victory)
        {
            battlingSimulator.Victory();
        }

        else if (_status == GameStatus.Defeated)
        {
            battlingSimulator.Defeat();
        }
    }

    internal void VerifyHealth()
    {
        if (PokemonPool._instance._myPkmn->_hpCurrent <= 0)
        {
            _status = GameStatus.Defeated;
        }

        if (PokemonPool._instance._enemyPkmn->_hpCurrent <= 0)
        {
            _status = GameStatus.Victory;
        }
    }

    internal void Quit()
    {
        _status = GameStatus.Forfeit;

        NativeConsole.Clear();
        TypeWriter.Print("You have forfeited the game."u8);
        NativeConsole.Freeze(Configs.TEXT_FREEZE_TIMER);
    }
}
