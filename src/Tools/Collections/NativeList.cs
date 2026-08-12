using System.Runtime.InteropServices;

namespace Tools.Collections;

internal unsafe struct NativeList<T> where T : unmanaged
{
    private T* _data;
    private u32 _count, _capacity;

    public u32 Count => _count;

    public ref T this[int index]
    {
        get => ref _data[index];
    }

    public NativeList(u32 capacity)
    {
        _data = (T*)NativeMemory.Alloc(
            (nuint)(sizeof(T) * capacity)
        );

        _capacity = capacity;
        _count = 0;
    }

    public readonly void Dispose()
    {
        NativeMemory.Free(_data);
    }

    public void Add(T value)
    {
        /* CHECK IF FULL */
        if (_count >= _capacity)
            return;

        _data[_count] = value;
        _count++;
    }

    public void Remove(u32 index)
    {
        /* CHECK IF INDEX IS EQUAL TO OR LARGER THAN LENGTH */
        if (index >= _count)
            return;

        for (u32 i = index; i < _count - 1; i++)
            _data[i] = _data[i + 1];

        _count--;
    }

}
