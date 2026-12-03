using System.Windows;

namespace DefaultPrinter;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow
{
    public MainWindow()
    {
        InitializeComponent();

        var printers = PrinterService.GetPrinters();

        Printers.ItemsSource = printers.Select(p => p.Name).ToList();
        Printers.SelectedValue = printers.FirstOrDefault(p => p.IsDefault)?.Name;
        Valider.Click += ValidateOnClick;
    }

    private void ValidateOnClick(object sender, RoutedEventArgs e)
    {
        PrinterService.SetDefaultPrinter(Printers.SelectedValue.ToString() ?? "");
        Application.Current.Shutdown();
    }
}
