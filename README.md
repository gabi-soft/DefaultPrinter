# Sélecteur d'imprimante par défaut

Cette application WPF permet de sélectionner et définir l'imprimante par défaut sur un système Windows. Elle liste toutes les imprimantes disponibles et permet à l'utilisateur de choisir laquelle sera définie comme imprimante par défaut.

![Fenêtre principale du sélecteur d'imprimante par défaut](docs/capture.png)

## Utilisation

1. Lancez `DefaultPrinter.exe` : l'imprimante par défaut actuelle est présélectionnée.
2. Choisissez une imprimante dans la liste déroulante.
3. Cliquez sur **Valider** : l'imprimante est définie par défaut et l'application se ferme.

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
