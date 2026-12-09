# Lösung zu Aufgabe 10 – Schichtende nach 8 Stunden

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind `Staff/Worker.cs`,
`Staff/StaffPool.cs`, `Simulation/Task.cs` sowie `Harbor.Start.cs` und `Harbor.Output.cs` im Ordner
`Simulation/Harbor/`.

## Lösungsablauf, Teil 1 – Arbeitszeit in „Worker“

Der Mitarbeiter kennt seine Arbeitszeit und seine Grenze:

```csharp
// Länger als eine Schicht (8 h) darf niemand arbeiten
private static readonly TimeSpan MaxWorkTime = TimeSpan.FromHours(8);

// Summe der Dauer aller Tasks, an denen der Mitarbeiter gearbeitet hat
private TimeSpan _workTime;          // im Konstruktor: _workTime = TimeSpan.Zero;


public TimeSpan GetWorkTime()
{
    return _workTime;
}


// Passt ein Task dieser Dauer noch in die Schicht?
public bool HasTimeFor(TimeSpan duration)
{
    return _workTime + duration <= MaxWorkTime;
}
```

`StartTask` bekommt die Dauer als Parameter und zählt sie nach `_isBusy = true;` mit
`_workTime += duration;` dazu. `Task.StartTask` ruft deshalb `worker.StartTask(GetDuration());` auf.

`static readonly` statt `const`, weil `TimeSpan.FromHours(8)` ein Methodenaufruf ist. `<=` statt
`<`, weil genau 8 h erlaubt sind: Mit `<` dürfte Anton im Szenario `genau-acht-stunden` die Lena
nicht mehr ablegen. Die Zeit zählt schon beim Start, damit die Auswahl vorher weiß, ob der ganze
Task noch in die Schicht passt. `HasTimeFor` ist die einzige Stelle, die die 8 h kennt.

Python: `self._work_time = timedelta(0)` und
`def has_time_for(self, d): return self._work_time + d <= MAX_WORK_TIME`.

## Lösungsablauf, Teil 2 – Auswahl und Ausgabe

`StaffPool.TrySelect` bekommt die Dauer als zusätzlichen Parameter und fragt bei jedem Mitarbeiter
auch nach der Restzeit:

```csharp
public bool TrySelect(SkillMatrix requirement, TimeSpan duration, out List<Worker> selected)
...
bool fits = !worker.GetIsBusy()
    && worker.GetSkillType() == skillType
    && worker.GetSkillLevel() >= skillLevel
    && !selected.Contains(worker)
    && worker.HasTimeFor(duration);
```

`Harbor.CanStartTask` ruft sie mit `ship.GetDuration(task.GetTaskType())` auf.

Für die Ausgabe baut eine neue Methode in `StaffPool` den Text, weil nur dort die Liste aller
Mitarbeiter ist (dasselbe Muster wie `GetDescription` für die Übersicht):

```csharp
public string GetWorkTimeReport()
{
    _workers.Sort();
    string report = "";
    foreach (Worker worker in _workers)
    {
        if (worker.GetWorkTime() == TimeSpan.Zero)
        {
            continue;
        }

        TimeSpan time = worker.GetWorkTime();
        report += $"  {worker.GetName()}: {(int)time.TotalHours} h {time.Minutes} min" + Environment.NewLine;
    }

    return report;
}
```

`PrintSummary` schreibt nach `Abgeschlossene Tasks` die Überschrift mit `Console.WriteLine` und
dann `Console.Write(_staffPool.GetWorkTimeReport());`. `Write`, weil der Bericht schon mit einem
Zeilenumbruch endet.

Python: `report += f"  {name}: {h} h {m} min\n"` in einer `for`-Schleife, `continue` gibt es dort
genauso.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 4-sehr-schwer/10-schichtende
```
