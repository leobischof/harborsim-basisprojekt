# Lösung zu Aufgabe 13 – Keine leere Simulation

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen ist nur
`Program/Program.Simulation.cs`.

## Lösungsablauf, Teil 1 – Neue statische Methode „CountAvailable“

In `Program.Simulation.cs`, gleich nach `IsAvailable`:

```csharp
// Zählt, wie viele Einträge auf verfügbar (true) stehen.
private static int CountAvailable(Dictionary<string, bool> available)
{
    int count = 0;
    foreach (bool isAvailable in available.Values)
    {
        if (isAvailable)
        {
            count++;
        }
    }

    return count;
}
```

Die Namen (Schlüssel) werden zum Zählen nicht gebraucht, deshalb läuft die Schleife nur über
`Values`. `private`, weil nur `Program` selbst die Methode braucht. Eine Methode für Schiffe und
Mitarbeiter reicht, weil beide Dictionaries denselben Typ haben.

Python: `sum(1 for v in d.values() if v)` oder ausgeschrieben mit `for` und `count += 1`.

## Lösungsablauf, Teil 2 – Abfrage am Anfang von „RunSimulation()“

Ganz oben in `RunSimulation()`, noch bevor die Listen gebaut werden:

```csharp
// Ohne Schiffe oder ohne Mitarbeiter gibt es nichts zu simulieren
int shipCount = CountAvailable(_shipAvailable);
int workerCount = CountAvailable(_workerAvailable);
if (shipCount == 0 || workerCount == 0)
{
    Console.WriteLine();
    Console.WriteLine($"Simulation nicht gestartet: {shipCount} Schiffe und {workerCount} Mitarbeiter verfügbar.");
    return;
}
```

Die Abfrage steht als Guard Clause ganz oben: Wenn nichts zu tun ist, endet die Methode sofort, der
restliche Code bleibt unverändert. Das Hauptmenü läuft danach von selbst weiter, weil
`RunSimulation()` nur aus der Menüschleife aufgerufen wird.

Python: `if ship_count == 0 or worker_count == 0: print(...); return`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 2-mittel/13-keine-leere-simulation
```
