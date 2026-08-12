using System;
using System.Runtime.InteropServices;

namespace Tools.IO;

internal unsafe ref struct NativeConsole
{
    #region Windows APIs
    private const i32 STD_INPUT_HANDLE = -10;
    private const i32 STD_OUTPUT_HANDLE = -11;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteFile(
        IntPtr hFile,
        u8* lpBuffer,
        u32 nNumberOfu8sToWrite,
        out u32 lpNumberOfu8sWritten,
        IntPtr lpOverlapped
    );

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadFile(
        IntPtr hFile,
        u8* lpBuffer,
        u32 nNumberOfu8sToRead,
        out u32 lpNumberOfu8sRead,
        IntPtr lpOverlapped
    );
    #endregion

    #region Linux/Mac APIs
    private const i32 STDIN_FILENO = 0;
    private const i32 STDOUT_FILENO = 1;

    [DllImport("libc", EntryPoint = "write", SetLastError = true)]
    private static extern nint PosixWrite(
        i32 fd,
        u8* buffer,
        nuint count
    );

    [DllImport("libc", EntryPoint = "read", SetLastError = true)]
    private static extern nint PosixRead(
        i32 fd,
        u8* buffer,
        nuint count
    );
    #endregion

    internal static void Write(u8* ptr, u32 length)
    {
        if (length == 0)
        {
            return;
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            IntPtr handle = GetStdHandle(STD_OUTPUT_HANDLE);
            WriteFile(handle, ptr, length, out _, IntPtr.Zero);
        }

        else
        {
            PosixWrite(STDOUT_FILENO, ptr, length);
        }
    }

    internal static void Write(u8* arg)
    {
        u32 length = 0;
        while (arg[length] != 0)
        {
            length++;
        }
        Write(arg, length);
    }

    internal static void Write(ReadOnlySpan<u8> arg)
    {
        fixed (u8* ptr = arg)
        {
            Write(ptr, (u32)arg.Length);
        }
    }

    internal static void Write(i32 value)
    {
        if (value == 0)
        {
            Write("0"u8);
            return;
        }

        Span<u8> buffer = stackalloc u8[16];

        i32 index = 15;
        bool isNegative = value < 0;

        u32 unsignedValue = (u32)(isNegative ? -value : value);

        while (unsignedValue > 0)
        {
            buffer[index] = (u8)('0' + (unsignedValue % 10));
            unsignedValue /= 10;
            index--;
        }

        if (isNegative)
        {
            buffer[index] = (u8)'-';
            index--;
        }

        ReadOnlySpan<u8> finalOutput = buffer.Slice(index + 1);
        Write(finalOutput);
    }

    internal static void WriteLine(i32 value)
    {
        Write(value);
        Write("\n"u8);
    }

    internal static void WriteLine(ReadOnlySpan<u8> arg)
    {
        Write(arg);
        Write("\n"u8);
    }

    internal static void WriteLine(u8* arg)
    {
        Write(arg);
        Write("\n"u8);
    }

    internal static u32 ReadLine(Span<u8> buffer)
    {
        fixed (u8* ptr = buffer)
        {
            u32 bytesRead = 0;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                IntPtr handle = GetStdHandle(STD_INPUT_HANDLE);
                ReadFile(handle, ptr, (u32)buffer.Length, out bytesRead, IntPtr.Zero);
            }
            else
            {
                nint result = PosixRead(STDIN_FILENO, ptr, (nuint)buffer.Length);
                if (result > 0)
                {
                    bytesRead = (u32)result;
                }
            }

            while (bytesRead > 0 && (ptr[bytesRead - 1] == '\n' || ptr[bytesRead - 1] == '\r'))
            {
                bytesRead--;
            }

            if (bytesRead < buffer.Length)
            {
                ptr[bytesRead] = 0;
            }

            return bytesRead;
        }
    }

    internal static i32 ReadInt()
    {
        Span<u8> buffer = stackalloc u8[32];
        u32 bytesRead = ReadLine(buffer);

        if (bytesRead == 0)
        {
            return 0;
        }

        i32 result = 0;
        bool isNegative = false;
        i32 startIndex = 0;

        if (buffer[0] == '-')
        {
            isNegative = true;
            startIndex = 1;
        }

        for (i32 i = startIndex; i < bytesRead; i++)
        {
            u8 c = buffer[i];

            if (c >= '0' && c <= '9')
            {
                result = (result * 10) + (c - '0');
            }
            else
            {
                break;
            }
        }

        return isNegative ? -result : result;
    }

    internal static void Clear()
    {
        Write("\x1b[2J\x1b[H"u8);
    }

    internal static void Freeze(i16 timeInMilliSeconds)
    {
        Thread.Sleep(timeInMilliSeconds);
    }

    internal static void CreateGapLines(u8 linesToCreate = 0)
    {
        for (int i = -1; i < linesToCreate; i++)
        {
            Write("\n"u8);
        }
    }
}
