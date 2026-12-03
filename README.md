# Sélecteur d'imprimante par défaut

Cette application WPF permet de sélectionner et définir l'imprimante par défaut sur un système Windows. Elle liste toutes les imprimantes disponibles et permet à l'utilisateur de choisir laquelle sera définie comme imprimante par défaut.

![Fenêtre principale du sélecteur d'imprimante par défaut](docs/capture.png)

## Utilisation

1. Lancez `DefaultPrinter.exe` : l'imprimante par défaut actuelle est présélectionnée.
2. Choisissez une imprimante dans la liste déroulante.
3. Cliquez sur **Valider** : l'imprimante est définie par défaut et l'application se ferme.

## Prérequis

- Windows
- [Runtime .NET 8 Desktop](https://dotnet.microsoft.com/download/dotnet/8.0) pour exécuter l'application
- SDK .NET 8 (ou plus récent) pour la compiler

## Compilation

```powershell
dotnet build DefaultPrinter.csproj -c Release
```

Pour générer un exécutable en un seul fichier :

```powershell
dotnet publish DefaultPrinter.csproj -r win-x64 -p:PublishSingleFile=true --self-contained false -o ./publish
```

## Publication

Pousser un tag Git déclenche le workflow [GitHub Actions](.github/workflows/main.yml), qui compile l'application et attache l'exécutable à une release GitHub.
