using System.ComponentModel;
using System.Runtime.InteropServices;

namespace DefaultPrinter;

/// <summary>
///     Mode ligne de commande, utilisé dès qu'un argument est fourni
/// </summary>
internal static class CommandLine
{
    private const int Success = 0;
    private const int Failure = 1;
    private const int UsageError = 2;

    private const int AttachParentProcess = -1;
    private const int StdOutputHandle = -11;
    private const int StdErrorHandle = -12;
    private const uint FileTypeDisk = 1;
    private const uint FileTypePipe = 3;

    private const string Usage = """
        Utilisation :
          DefaultPrinter.exe                  Ouvre la fenêtre de sélection
          DefaultPrinter.exe --list, -l       Liste les imprimantes (* = par défaut)
          DefaultPrinter.exe --set, -s "Nom"  Définit l'imprimante par défaut
          DefaultPrinter.exe --help, -h       Affiche cette aide

        Codes de retour : 0 succès, 1 échec, 2 arguments invalides
        """;

    public static int Run(string[] args)
    {
        AttachToParentConsole();

        try
        {
            switch (args[0].ToLowerInvariant())
            {
                case "--list" or "-l" when args.Length == 1:
                    return List();
                case "--set" or "-s" when args.Length == 2:
                    return Set(args[1]);
                case "--help" or "-h" or "/?" when args.Length == 1:
                    Console.WriteLine(Usage);
                    return Success;
                default:
                    Console.Error.WriteLine($"Arguments invalides : {string.Join(" ", args)}");
                    Console.Error.WriteLine(Usage);
                    return UsageError;
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Erreur : {e.Message}");
            return Failure;
        }
    }

    private static int List()
    {
        foreach (var printer in PrinterService.GetPrinters())
            Console.WriteLine($"{(printer.IsDefault ? "*" : " ")} {printer.Name}");

        return Success;
    }

    private static int Set(string requestedName)
    {
        var printer = PrinterService.GetPrinters()
            .FirstOrDefault(p => string.Equals(p.Name, requestedName, StringComparison.OrdinalIgnoreCase));

        if (printer is null)
        {
            Console.Error.WriteLine($"Imprimante introuvable : {requestedName}");
            Console.Error.WriteLine("Utilisez --list pour afficher les imprimantes disponibles.");
            return Failure;
        }

        if (!PrinterService.SetDefaultPrinter(printer.Name))
        {
            var error = new Win32Exception(Marshal.GetLastWin32Error());
            Console.Error.WriteLine($"Impossible de définir {printer.Name} par défaut : {error.Message}");
            return Failure;
        }

        Console.WriteLine($"Imprimante par défaut : {printer.Name}");
        return Success;
    }

    /// <summary>
    ///     Une application WinExe n'a pas de console : on se rattache à celle du processus parent,
    ///     ce qui fournit aussi la page de code du terminal, nécessaire pour les accents.
    ///     Le rattachement peut écraser les sorties redirigées, il faut donc les rétablir.
    /// </summary>
    private static void AttachToParentConsole()
    {
        var output = GetStdHandle(StdOutputHandle);
        var error = GetStdHandle(StdErrorHandle);

        AttachConsole(AttachParentProcess);

        RestoreRedirection(StdOutputHandle, output);
        RestoreRedirection(StdErrorHandle, error);
    }

    private static void RestoreRedirection(int stdHandle, IntPtr original)
    {
        if (GetFileType(original) is FileTypeDisk or FileTypePipe)
            SetStdHandle(stdHandle, original);
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int stdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetStdHandle(int stdHandle, IntPtr handle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint GetFileType(IntPtr handle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool AttachConsole(int processId);
}
