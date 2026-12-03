# Sélecteur d'imprimante par défaut

Cette application WPF permet de sélectionner et définir l'imprimante par défaut sur un système Windows. Elle liste toutes les imprimantes disponibles et permet à l'utilisateur de choisir laquelle sera définie comme imprimante par défaut.

![Fenêtre principale du sélecteur d'imprimante par défaut](docs/capture.png)

## Utilisation

1. Lancez `DefaultPrinter.exe` : l'imprimante par défaut actuelle est présélectionnée.
2. Choisissez une imprimante dans la liste déroulante.
3. Cliquez sur **Valider** : l'imprimante est définie par défaut et l'application se ferme.

## Ligne de commande

Sans argument, l'application ouvre sa fenêtre. Avec un argument, elle s'exécute sans interface.

| Argument | Effet |
|---|---|
| `--list`, `-l` | Liste les imprimantes, celle par défaut étant marquée d'un `*` |
| `--set "Nom"`, `-s "Nom"` | Définit l'imprimante par défaut (nom complet, casse indifférente) |
| `--help`, `-h`, `/?` | Affiche l'aide |

Codes de retour : `0` succès, `1` échec, `2` arguments invalides.

`DefaultPrinter.exe` étant une application graphique, le terminal n'attend pas sa fin par défaut. Pour que l'affichage et le code de retour soient corrects :

```powershell
# PowerShell
.\DefaultPrinter.exe --list | Out-Host
.\DefaultPrinter.exe --set "Microsoft Print to PDF" | Out-Host
$LASTEXITCODE
```

```bat
:: Invite de commandes, affichage à l'écran
start /wait DefaultPrinter.exe --list

:: Dans un script .bat, l'attente est automatique (forme à utiliser pour rediriger vers un fichier)
DefaultPrinter.exe --list > imprimantes.txt
```

## Prérequis

- Pour exécuter l'application : Windows avec .NET Framework 4.8 ou plus récent, installé par défaut depuis Windows 10 version 1903 et sur Windows 11
- Pour la compiler : SDK .NET 8 (ou plus récent)

## Compilation

```powershell
dotnet build DefaultPrinter.csproj -c Release -o ./publish
```

L'application se résume à un seul fichier, `publish/DefaultPrinter.exe`, sans runtime à installer ni DLL à distribuer.

## Publication

Pousser un tag Git déclenche le workflow [GitHub Actions](.github/workflows/main.yml), qui compile l'application et attache l'exécutable à une release GitHub.
