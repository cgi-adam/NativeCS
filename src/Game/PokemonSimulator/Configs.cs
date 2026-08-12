using Tools.IO;

namespace Game.PokemonSimulator;

internal unsafe struct Configs
{
    internal static Configs configs;
    internal const i16 TEXT_FREEZE_TIMER = 1100;

    internal void ConfigureSettings()
    {
        TypeWriter.ConfigurePrintSpeedSetting(PrintSpeed.Fast);
    }
}
