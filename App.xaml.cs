using System.Windows;

namespace DefaultPrinter;

/// <summary>
///     Interaction logic for App.xaml
/// </summary>
public partial class App
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        if (e.Args.Length == 0)
            new MainWindow().Show();
        else
            Shutdown(CommandLine.Run(e.Args));
    }
}
