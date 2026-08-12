using System.Threading;

namespace Tools.IO;

internal unsafe ref struct TypeWriter
{
    internal static PrintSpeed _printSpeed = PrintSpeed.Mid;

    internal static void Print(u8* argPtr)
    {
        PrintDefinition(argPtr);
    }

    internal static void Print(i32 arg)
    {
        PrintDefinition(arg);
    }

    internal static void Print(ReadOnlySpan<u8> arg)
    {
        PrintDefinition(arg);
    }

    internal static void PrintLine(u8* argPtr)
    {
        PrintLineDefinition(argPtr);
    }

    internal static void PrintLine(i32 arg)
    {
        PrintLineDefinition(arg);
    }

    internal static void PrintLine(ReadOnlySpan<u8> arg)
    {
        PrintLineDefinition(arg);
    }

    internal static void ConfigurePrintSpeedSetting(PrintSpeed arg) => _printSpeed = arg;

    private static void PrintLineDefinition(u8* argPtr)
    {
        PrintDefinition(argPtr);
        NativeConsole.Write("\n"u8 /* writes a new line */);
    }

    private static void PrintLineDefinition(i32 arg)
    {
        PrintDefinition(arg);
        NativeConsole.Write("\n"u8 /* writes a new line */);
    }

    private static void PrintLineDefinition(ReadOnlySpan<u8> arg)
    {
        PrintDefinition(arg);
        NativeConsole.Write("\n"u8 /* writes a new line */);
    }

    private static void PrintDefinition(ReadOnlySpan<u8> arg)
    {
        for (i32 i = 0; i < arg.Length; i++)
        {
            ReadOnlySpan<u8> singleByte = arg.Slice(i, 1);
            NativeConsole.Write(singleByte);
            Thread.Sleep((u8)_printSpeed);
        }
    }

    private static void PrintDefinition(i32 arg)
    {
        NativeConsole.Write(arg);
        Thread.Sleep((u8)_printSpeed);
    }

    private static void PrintDefinition(u8* argPtr)
    {
        while (*argPtr != 0)
        {
            u8 value = *argPtr;
            u8* pValue = &value;
            NativeConsole.Write(pValue, 1);
            argPtr++;
            Thread.Sleep((u8)_printSpeed);
        }
    }
}
