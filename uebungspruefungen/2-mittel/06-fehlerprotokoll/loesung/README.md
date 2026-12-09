# Lösung zu Aufgabe 6 – Fehlerprotokoll in eine Datei

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen ist nur die Klasse `Program`: zwei neue
Felder und das Schreiben in `Program/Program.cs`, das Sammeln in `Program/Program.Csv.cs`.

## Lösungsablauf, Teil 1 – Meldungen sammeln

Zwei neue Felder in `Program.cs`:

```csharp
// Protokoll der übersprungenen Zeilen, liegt neben der .exe
private static readonly string ErrorLogPath = Path.Combine(AppContext.BaseDirectory, "fehler.log");
// Meldungen der übersprungenen Zeilen, für fehler.log gesammelt
private static List<string> _skippedLines = new List<string>();
```

`PrintSkippedLine` in `Program.Csv.cs` ist die eine Stelle, an der jede Meldung vorbeikommt. Dort
wird der Text einmal gebaut und an beide Ziele geschickt:

```csharp
string message = $"Zeile {index + 1} in {Path.GetFileName(path)} übersprungen: {reason}";
Console.WriteLine(message);
_skippedLines.Add(message);
```

Konsole und Datei bekommen denselben String, deshalb können sie nicht auseinanderlaufen.

Python: `skipped_lines = []` auf Modulebene und `skipped_lines.append(message)`.

## Lösungsablauf, Teil 2 – Datei einmal in „Main“ schreiben

In `Main`, gleich nach der Zeile `… eingelesen.`:

```csharp
File.WriteAllLines(ErrorLogPath, _skippedLines);
if (_skippedLines.Count > 0)
{
    Console.WriteLine($"{_skippedLines.Count} fehlerhafte Zeilen in fehler.log protokolliert.");
}
```

Die Simulation liest die CSV-Dateien erneut ein und ruft dabei wieder `PrintSkippedLine` auf, die
Liste wächst also weiter. Geschrieben wird aber nur einmal, gleich nach dem ersten Einlesen. Wer
die Datei erst am Programmende schreibt oder mit `File.AppendAllText` anhängt, hat nach einem
Simulationslauf jede Meldung doppelt. Das prüft `kaputte-daten-mit-lauf`. `WriteAllLines`
überschreibt immer und schreibt auch eine leere Liste, dafür braucht es keinen Sonderfall.

Python: `with open(path, "w") as f: f.write("\n".join(skipped_lines))`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 2-mittel/06-fehlerprotokoll
```
