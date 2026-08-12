namespace Tools;

internal unsafe struct NativeRandom
{
    /* ? ENVIRONMENT IS A CLASS, MUST HAVE A NATIVE IMPLEMENTATION! */
    private static u32 _seed = (u32)Environment.TickCount;

    internal static u32 Next()
    {
        _seed = 1664525u * _seed + 1013904223u;
        return _seed;
    }

    internal static i32 GenerateRandomInt(i32 min, i32 max)
    {
        if (min >= max)
            return min;

        u32 range = (u32)(max - min);
        u32 randomValue = Next();

        i32 result = min + (i32)(randomValue % range);
        return result;
    }

    internal static f32 GenerateRandomFloat(f32 min, f32 max)
    {
        if (min >= max)
            return min;

        f32 normalized = Next() / 4294967296.0f;

        return min + normalized * (max - min);
    }

    internal static void ResetSeed()
    {
        /* ? ENVIRONMENT IS A CLASS, MUST HAVE A NATIVE IMPLEMENTATION! */
        _seed = (u32)Environment.TickCount;
    }
}
