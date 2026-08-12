using System;

namespace Tools.IO;

internal unsafe ref struct NativeStringBuffer
{
    private Span<u8> _buffer;
    public i32 Length;

    public NativeStringBuffer(Span<u8> buffer)
    {
        _buffer = buffer;
        Length = 0;
    }

    public void Append(ReadOnlySpan<u8> arg)
    {
        arg.CopyTo(_buffer.Slice(Length));
        Length += arg.Length;
    }

    public void Append(u8* arg)
    {
        i32 i = 0;
        while (arg[i] != 0)
        {
            _buffer[Length++] = arg[i++];
        }
    }

    public void Append(i32 arg)
    {
        if (arg == 0)
        {
            _buffer[Length++] = (u8)'0';
            return;
        }

        Span<u8> temporaryBuffer = stackalloc u8[10];
        i32 temporaryLength = 0;
        while (arg > 0)
        {
            temporaryBuffer[temporaryLength++] = (u8)('0' + (arg % 10));
            arg /= 10;
        }

        for (i32 i = temporaryLength - 1; i >= 0; i--)
        {
            _buffer[Length++] = temporaryBuffer[i];
        }
    }

    public void PadTo(i32 targetWidth)
    {
        while (Length < targetWidth)
        {
            _buffer[Length++] = (u8)' ';
        }
    }

    public void ResetLength()
    {
        Length = 0;
    }

    public ReadOnlySpan<u8> AsSpan()
    {
        return _buffer.Slice(0, Length);
    }
}
