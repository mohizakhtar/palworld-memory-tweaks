using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PalTweaks.Infrastructure;

public sealed class ProcessAttachService : IDisposable
{
    private const uint PROCESS_ALL_ACCESS = 0x1F0FFF;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    private readonly string _processName;
    private readonly string _moduleName;
    private IntPtr _handle = IntPtr.Zero;
    public int Pid { get; private set; }

    public ProcessAttachService(string processName, string moduleName)
    {
        _processName = processName;
        _moduleName = moduleName;
    }

    public bool TryAttach(out IntPtr handle)
    {
        var procs = Process.GetProcessesByName(_processName);
        if (procs.Length == 0)
        {
            handle = IntPtr.Zero;
            return false;
        }
        Pid = procs[0].Id;
        _handle = OpenProcess(PROCESS_ALL_ACCESS, false, Pid);
        handle = _handle;
        return _handle != IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_handle != IntPtr.Zero)
        {
            CloseHandle(_handle);
            _handle = IntPtr.Zero;
        }
    }
}