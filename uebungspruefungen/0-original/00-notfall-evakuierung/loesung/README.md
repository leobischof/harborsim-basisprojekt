# Lösung zu Aufgabe 00 – Notfall-Evakuierung des Hafenpersonals

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind `Simulation/Task.cs` (neue Methode
`GetWorkers`) und `Simulation/Harbor/Harbor.cs` (neue Methode `EmergencyStopTasks`, Notfall-Abfrage
in `Run`).

## Lösungsablauf, Teil 1 – Neue statische Methode „EmergencyStopTasks“

Zuerst bekommt `Task` eine Get-Methode für die Mitarbeiter (in der Vorlage `task.Workers`):

```csharp
public List<Worker> GetWorkers()
{
    return _workers;
}
```

Dann die neue Methode in `Harbor.cs`, gleich nach `Run()`:

```csharp
public static int EmergencyStopTasks(List<Task> runningTasks)
{
    int evacuatedWorkers = 0;

    foreach (Task task in runningTasks)
    {
        task.EndTask();
        evacuatedWorkers += task.GetWorkers().Count;
    }

    runningTasks.Clear();

    return evacuatedWorkers;
}
```

`public static` heißt: aufrufbar ohne Harbor-Objekt und auch von außerhalb, als
`Harbor.EmergencyStopTasks(liste)`. Die Methode arbeitet nur mit dem Parameter, nicht mit den
Feldern. `Clear()` leert die übergebene Liste selbst, weil eine Liste als Referenz übergeben wird:
Nach dem Aufruf ist auch `_runningTasks` leer. `task.EndTask()` gibt die Mitarbeiter und das
Schiff wieder frei. Bei einem laufenden Loading meldet es dabei auch die Ladung als verladen,
so steht es in der Vorlage.

Python: `def emergency_stop_tasks(running_tasks):` als `@staticmethod`, mit `running_tasks.clear()`
am Schluss.

## Lösungsablauf, Teil 2 – Notfall-Abfrage in „Run()“

In der Schleife von `Run()`, direkt vor `StartPossibleTasks();`:

```csharp
// Notfall mit 1 % Wahrscheinlichkeit (NextDouble liefert 0.0 bis unter 1.0)
Random random = new Random();
double randomValue = random.NextDouble();

if (randomValue < 0.01)
{
    _pendingTasks.Clear();

    int evacuatedWorkers = EmergencyStopTasks(_runningTasks);

    Console.WriteLine();
    Console.WriteLine("NOTFALL! Sturmwarnung im Hafen.");
    Console.WriteLine($"{evacuatedWorkers} Mitarbeiter wurden in Sicherheit gebracht.");
    Console.WriteLine("Simulation wurde vorzeitig abgebrochen.");

    return;
}
```

`return` beendet `Run()` sofort, die Zusammenfassung (`PrintSummary`) fällt also weg. Innerhalb
der Klasse reicht `EmergencyStopTasks(...)` ohne `Harbor.` davor.

Die Musterlösung des Instituts prüft `randomValue < 0.05`, das wären 5 %. Hier steht `0.01`, weil
die Angabe 1 % verlangt.

Python: `if random.random() < 0.01:` mit `return` im `if`-Zweig.

## Den Notfall selbst ausprobieren

Das Testszenario löst den Notfall nie aus (siehe Angabe, „Wie getestet wird“). Zum Ausprobieren
die Bedingung kurz ändern und danach wieder zurückstellen:

- `if (randomValue < 1.0)`: Der Notfall kommt im ersten Durchlauf. Da läuft noch nichts, also
  `0 Mitarbeiter wurden in Sicherheit gebracht.`
- `if (_currentTime.Hour >= 9)`: Der Notfall kommt um 09:03. Mit den normalen Daten dockt da
  gerade die Seaside Spirit an (4 Mitarbeiter):

```
09:03  ENDE   Loading   | Coastal Breeze | 08:44-09:03 | Elias, Freya, Caleb, Ulrich
       -> Coastal Breeze: 160 Passagiere an Bord

NOTFALL! Sturmwarnung im Hafen.
4 Mitarbeiter wurden in Sicherheit gebracht.
Simulation wurde vorzeitig abgebrochen.
```

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 0-original/00-notfall-evakuierung
```
