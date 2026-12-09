# Lösung zu Aufgabe 4 – CSV aus dem österreichischen Excel

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen ist nur `Program/Program.CsvFile.cs`.

## Lösungsablauf, Teil 1 – Neue statische Methode „ConvertExcelLines“

Die Excel-Zeilen werden gleich nach dem Einlesen ins normale Format umgebaut:

```csharp
private static string[] ConvertExcelLines(string[] lines)
{
    if (lines.Length == 0 || !lines[0].Contains(";"))
    {
        return lines;
    }

    for (int i = 0; i < lines.Length; i++)
    {
        lines[i] = lines[i].Replace(',', '.').Replace(';', ',');
    }

    return lines;
}
```

Ohne `;` in der Kopfzeile (oder bei einer leeren Datei) bleibt alles, wie es ist. Sonst zuerst
`,` → `.` (aus `16,2` wird `16.2`), erst dann `;` → `,`. Andersherum würden die neuen Trennzeichen
gleich wieder zu Punkten. Grenze der Lösung: Ein Komma im Namen würde zum Punkt, in den Daten kommt
das nicht vor.

Python: `lines[i] = lines[i].replace(",", ".").replace(";", ",")`.

## Lösungsablauf, Teil 2 – Aufruf in „ReadLines“

In `ReadLines` wird das Ergebnis von `File.ReadAllLines` durch die neue Methode geschickt:

```csharp
return ConvertExcelLines(File.ReadAllLines(path));
```

Diese eine Stelle deckt beide Dateien ab. Der ganze Rest (Kopfzeile, doppelte Namen, Parsen,
Fehlermeldungen) bleibt unverändert und funktioniert automatisch auch für Excel-Dateien. Das
Trennzeichen durch `FirstDataLine`, `CheckUniqueName`, `ParseShip` und `ParseWorker`
durchzureichen, würde vier Methoden ändern.

Python: `return convert_excel_lines(open(path).read().splitlines())`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 2-mittel/04-excel-csv
```
