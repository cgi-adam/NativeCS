using Game.PokemonSimulator.Monsters;
using Tools.Collections;

namespace Game.PokemonSimulator.Player;

internal unsafe struct PartyPokemon
{
    NativeList<Pokemon> party;

    internal void InitList()
    {
        party = new NativeList<Pokemon>(6);
    }

    internal void FillMembers()
    {
        if (party.Count == 0)
        {
            InitList();
        }

        party.Add(*PokemonPool._instance._myPkmn);
    }
}
