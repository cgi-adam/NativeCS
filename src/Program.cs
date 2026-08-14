using Tools;
using Tools.Collections;
using Tools.IO;

NativeConsole.Clear();


// Game.PokemonSimulator.Boot pkmnSim = new Game.PokemonSimulator.Boot();
// pkmnSim.StartGame();

NativeList<i32> numbers = new NativeList<i32>(20);
for (int i = 0; i <= numbers.Count; i++)
{
    numbers[i] = NativeRandom.GenerateRandomInt(1, 2);
    NativeConsole.WriteLine(numbers[i]);
}
NativeConsole.WriteLine("Ole"u8);
NativeConsole.WriteLine((i32)numbers.Count);

/*
Console.WriteLine("Danger lies here");

NativeList<i32> list = new NativeList<i32>(4);

list.Add(1);
list.Add(2);
list.Add(3);
list.Add(4);

Console.WriteLine($"{list[0]}, {list[1]}, {list[2]}, {list[3]}");

list.Dispose();
*/
