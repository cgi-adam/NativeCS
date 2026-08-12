using Tools.IO;
using Game.PokemonSimulator.Monsters;
using Game.PokemonSimulator.Battling;
using Game.PokemonSimulator.Battling.Controllers;

namespace Game.PokemonSimulator;

internal unsafe struct GameManager
{
    internal static GameManager _instance;
    internal GameStatus _status;
    private BattleMode _currentMode;

    private BattlingSimulator battlingSimulator;
    private ActionPanelController actionPanelController;
    private FightController fightController;
    private ItemController itemController;
    private SwitchController switchController;

    internal void Start()
    {
        _status = GameStatus.Active;
        _currentMode = BattleMode.Start;

        while (_status == GameStatus.Active)
        {
            battlingSimulator.RenderBattleScreen();

            switch (_currentMode)
            {
                case BattleMode.Start:
                    actionPanelController.Render();
                    break;
                case BattleMode.Fight:
                    fightController.Render();
                    break;
                case BattleMode.Items:
                    itemController.Render();
                    break;
                case BattleMode.Switch:
                    switchController.Render();
                    break;
            }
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

    internal void SetBattleMode(BattleMode modeToLoad)
    {
        _currentMode = modeToLoad;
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
