# Lösung zu Aufgabe 12 – Arbeitszeit der Tasks

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind `Simulation/Task.cs` (neue Methode
`GetTotalDuration`) und `Simulation/Harbor/Harbor.Output.cs` (Ausgabe in `PrintSummary`).

## Lösungsablauf, Teil 1 – Neue statische Methode „GetTotalDuration“

In `Task.cs`, gleich nach `GetDuration()`:

```csharp
// Summe der Dauer aller übergebenen Tasks.
public static TimeSpan GetTotalDuration(List<Task> tasks)
{
    TimeSpan totalDuration = TimeSpan.Zero;
    foreach (Task task in tasks)
    {
        totalDuration += task.GetDuration();
    }

    return totalDuration;
}
```

Die Summe beginnt bei `TimeSpan.Zero`, bei einer leeren Liste kommt deshalb automatisch 0 heraus.
`GetDuration()` fragt wie bisher das Schiff, die Dauer muss also nicht neu berechnet werden.

Python: `total = timedelta(0)` und `total += task.get_duration()` in einer `for`-Schleife.

## Lösungsablauf, Teil 2 – Ausgabe in „PrintSummary()“

In `Harbor.Output.cs`, direkt nach der Zeile `Abgeschlossene Tasks`:

```csharp
TimeSpan workDuration = Task.GetTotalDuration(_finishedTasks);
Console.WriteLine($"Arbeitszeit der Tasks: {(int)workDuration.TotalHours} h {workDuration.Minutes} min");
```

Weil die Methode statisch ist, ruft man sie über den Klassennamen `Task` auf, nicht über ein
Task-Objekt. Das Format ist dasselbe wie bei `Dauer:` eine Zeile darüber.

Kontrolle von Hand mit den normalen Daten: 10 × Docking (30 min) + 9 × Undocking (20 min) +
9 × Loading (zusammen 547 min) = 1027 min = 17 h 7 min. Grand Meridian wird nicht beladen und legt
nicht ab.

Python: `work = Task.get_total_duration(self._finished_tasks)` und dann `print(f"...")`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 1-leicht/12-arbeitszeit-der-tasks
```
