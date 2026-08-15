using System;
using System.IO;
using System.Windows;

namespace EkranKayit;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            var baseAssets = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            IconCreator.Generate(baseAssets);

            var projectDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            var projectAssets = Path.Combine(projectDir, "Assets");
            if (Directory.Exists(projectAssets) || File.Exists(Path.Combine(projectDir, "EkranKayit.csproj")))
            {
                IconCreator.Generate(projectAssets);
            }
        }
        catch { }

        if (e.Args.Length > 0 && e.Args[0] == "--generate-icon-only")
        {
            Shutdown(0);
            return;
        }

        base.OnStartup(e);
    }
}
