namespace Game.PokemonSimulator.Battling;

internal enum GameStatus : u8
{
    Active = 0b00,
    Victory = 0b01,
    Defeated = 0b10,
    Forfeit = 0b11
}
