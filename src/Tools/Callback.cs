namespace Tools;

public unsafe struct Callback
{
    public void* Context;
    public delegate*<void*, void> FuncPtr;
    public void Invoke() => FuncPtr(Context);
}
