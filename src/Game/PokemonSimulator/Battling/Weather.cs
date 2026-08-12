namespace Game.PokemonSimulator.Battling;

internal enum Weather : u8
{
    Clear = 0b00,
    Rainy = 0b01,
    Sunny = 0b10,
    Hail = 0b11,
    Sandstorm = 0b100,
}
