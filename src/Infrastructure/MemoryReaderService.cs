using System.Runtime.InteropServices;
using System.Text;
using PalTweaks.Core.Services;

namespace PalTweaks.Infrastructure;

public sealed class MemoryReaderService : IMemoryReader, IDisposable
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, byte[] buf, int size, out IntPtr read);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteProcessMemory(IntPtr h, IntPtr addr, byte[] buf, int size, out IntPtr written);

    private readonly IntPtr _handle;
    private readonly int _batchSize;

    public MemoryReaderService(IntPtr handle, int batchSize)
    {
        _handle = handle;
        _batchSize = batchSize;
    }

    public ulong ReadPointer(ulong address) => BitConverter.ToUInt64(ReadBytes(address, 8), 0);

    public float ReadFloat(ulong address) => BitConverter.ToSingle(ReadBytes(address, 4), 0);

    public System.Numerics.Vector3 ReadVector3(ulong address)
    {
        var b = ReadBytes(address, 12);
        return new System.Numerics.Vector3(
            BitConverter.ToSingle(b, 0),
            BitConverter.ToSingle(b, 4),
            BitConverter.ToSingle(b, 8));
    }

    public string ReadName(ulong address)
    {
        var b = ReadBytes(address, 64);
        var len = Array.IndexOf(b, (byte)0);
        return Encoding.UTF8.GetString(b, 0, len < 0 ? b.Length : len);
    }

    public void WriteFloat(ulong address, float value)
    {
        if (address == 0) return;
        var b = BitConverter.GetBytes(value);
        WriteProcessMemory(_handle, (IntPtr)(long)address, b, 4, out _);
    }

    private byte[] ReadBytes(ulong address, int size)
    {
        var buf = new byte[size];
        ReadProcessMemory(_handle, (IntPtr)(long)address, buf, size, out _);
        return buf;
    }

    public void Dispose() => _handle.ToString();
}