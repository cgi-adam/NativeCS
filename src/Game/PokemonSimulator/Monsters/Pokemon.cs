namespace Game.PokemonSimulator.Monsters;

internal unsafe struct Pokemon
{
    internal fixed u8 _name[12];
    internal i16 _hpCurrent;

    internal readonly i16 _hpMax;
    internal readonly u8 _atk;
    internal readonly u8 _def;
    internal readonly u8 _spd;

    internal f16 _lastDamage;
    internal bool _wasLastAttackCritical;
    internal static u8 _turnsWithoutCrit;

    public Pokemon(ReadOnlySpan<u8> name, u8 hp, u8 atk, u8 def, u8 spd)
    {
        fixed (u8* ptr = _name)
        {
            for (int i = 0; i < 12 && i < name.Length; i++)
            {
                ptr[i] = name[i];
            }
        }

        _hpCurrent = hp;
        _hpMax = hp;
        _atk = atk;
        _def = def;
        _spd = spd;

        _turnsWithoutCrit = 0;
    }

    internal void Attack(Pokemon* defendingPkmn)
    {
        f16 damage = (f16)(_atk + (_atk * 0.5) - defendingPkmn->_def);
        _wasLastAttackCritical = IsCriticalHit();

        damage = _wasLastAttackCritical
            ? damage *= (f16)1.5f
            : damage *= (f16)1f;

        damage *= RollRange();

        if (damage <= (f16)0f)
        {
            damage = (f16)1f;
        }

        _lastDamage = damage;
        defendingPkmn->_hpCurrent = (i16)(defendingPkmn->_hpCurrent - (i16)damage);

        if (defendingPkmn->_hpCurrent < 0)
        {
            defendingPkmn->_hpCurrent = 0;
        }
    }

    internal static f16 RollRange()
    {
        return (f16)Tools.NativeRandom.GenerateRandomFloat(0.85f, 1.15f);
    }

    internal static bool IsCriticalHit()
    {
        f32 num = Tools.NativeRandom.GenerateRandomFloat(0f, 1f);

        if (num <= CalculateCritChance())
        {
            _turnsWithoutCrit = 0;
            return true;
        }

        else
        {
            _turnsWithoutCrit++;
            return false;
        }
    }

    internal static f32 CalculateCritChance() => _turnsWithoutCrit switch
    {
        0 => 0.125f,
        1 => 0.125f,
        2 => 0.25f,
        3 => 0.25f,
        4 => 0.5f,
        _ => 0.5f
    };

    internal void PrintBytes()
    {
        fixed (u8* ptr = _name)
        {
            int length = 0;

            while (length < 12 && ptr[length] != '\0')
            {
                Console.Write((char)ptr[length]);
                length++;
            }
        }
    }

    internal readonly f16 GetLastDamage()
    {
        return _lastDamage;
    }
}
