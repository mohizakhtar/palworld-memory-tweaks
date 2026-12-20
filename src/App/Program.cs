using System;
using System.Windows;
using PalTweaks.Core.Services;
using PalTweaks.Infrastructure;

namespace PalTweaks.App;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var bootstrap = new BootstrapService();
        var config = bootstrap.LoadSettings("appsettings.json");

        var target = new ProcessAttachService(config.ProcessName, config.ModuleName);
        if (!target.TryAttach(out var handle))
        {
            Console.Error.WriteLine($"[!] could not attach to {config.ProcessName}. run as admin and start Palworld first.");
            return 1;
        }

        using (target)
        {
            var reader = new MemoryReaderService(handle, config.Memory.ReadBatchSize);
            var session = new CheatSession(config, reader, new PointerCache());
            session.Start();

            var app = new Application();
            app.Run(new MainWindow(session));
            session.Stop();
        }

        return 0;
    }
}