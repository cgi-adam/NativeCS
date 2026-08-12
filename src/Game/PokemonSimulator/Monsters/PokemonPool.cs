using System.Runtime.InteropServices;

namespace Game.PokemonSimulator.Monsters;

internal unsafe struct PokemonPool
{
    internal static PokemonPool _instance;

    internal Pokemon* _myPkmn;
    internal Pokemon* _enemyPkmn;

    internal void ConstructPokemon()
    {
        /* --- MY POKEMON --- */
        {
            /*
            Pokemon myPkmnData = new("Pikachu"u8,
                hp: 80,
                atk: 30,
                def: 18,
                spd: 20
            );
            */
            Pokemon myPkmnData = new("Bulbasaur"u8,
                hp: 90,
                atk: 20,
                def: 26,
                spd: 12
            );

            _myPkmn = (Pokemon*)NativeMemory.Alloc(
                (nuint)sizeof(Pokemon)
            );
            *_myPkmn = myPkmnData;
        }

        /* --- ENEMY POKEMON --- */
        {
            Pokemon enemyPkmnData = new("Aerodactyl"u8,
                hp: 100,
                atk: 30,
                def: 7,
                spd: 25
            );
            _enemyPkmn = (Pokemon*)NativeMemory.Alloc(
                (nuint)sizeof(Pokemon)
            );
            *_enemyPkmn = enemyPkmnData;
        }
    }
}
