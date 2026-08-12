namespace Game.PokemonSimulator.Battling;

internal enum BattleMode : u8
{
    Start = 0b00,
    Fight = 0b01,
    Items = 0b10,
    Switch = 0b11
}
