using System.Management;
using System.Runtime.InteropServices;

namespace DefaultPrinter;

internal sealed class Printer(string name, bool isDefault)
{
    public string Name { get; } = name;
    public bool IsDefault { get; } = isDefault;
}

/// <summary>
///     Accès aux imprimantes, partagé par la fenêtre et la ligne de commande
/// </summary>
internal static class PrinterService
{
    public static List<Printer> GetPrinters()
    {
        List<Printer> printers = [];
        using var printerQuery = new ManagementObjectSearcher("SELECT * from Win32_Printer");

        foreach (var printer in printerQuery.Get())
            printers.Add(new Printer(
                (string) printer.GetPropertyValue("Name"),
                (bool) printer.GetPropertyValue("Default")));

        return printers;
    }

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool SetDefaultPrinter(string printer);
}
