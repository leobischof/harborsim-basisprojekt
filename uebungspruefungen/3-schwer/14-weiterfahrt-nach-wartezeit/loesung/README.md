# Lösung zu Aufgabe 14 – Weiterfahrt nach Wartezeit

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen ist nur `Simulation/Harbor/Harbor.cs`
(Konstante, neue Methode und Abfrage in `Run()`).

## Lösungsablauf, Teil 1 – Neue statische Methode „RemoveTasksOfShip“

Ganz oben in der Klasse die Konstante:

```csharp
// So lange wartet ein Schiff höchstens auf einen Liegeplatz
private const int MaxWaitingHours = 6;
```

Nach `Run()` die neue Methode:

```csharp
// Entfernt alle Tasks des Schiffs aus der Liste und liefert, wie viele es waren.
// Rückwärts, damit RemoveAt die noch nicht geprüften Indizes nicht verschiebt.
public static int RemoveTasksOfShip(List<Task> tasks, Ship ship)
{
    int removedTasks = 0;
    for (int i = tasks.Count - 1; i >= 0; i--)
    {
        if (tasks[i].GetShip() == ship)
        {
            tasks.RemoveAt(i);
            removedTasks++;
        }
    }

    return removedTasks;
}
```

Die Liste wird als Referenz übergeben: `RemoveAt` verändert also direkt `_pendingTasks` des
Hafens, obwohl die Methode statisch ist. `==` vergleicht hier, ob es dasselbe Schiff-Objekt ist.

Python: `for i in range(len(tasks) - 1, -1, -1):` und `del tasks[i]`.

## Lösungsablauf, Teil 2 – Abfrage in „Run()“

In der `while`-Schleife, vor `StartPossibleTasks();`:

```csharp
// Wartezeit abgelaufen: wer noch nicht angedockt hat, fährt weiter
if (_currentTime >= _startTime.AddHours(MaxWaitingHours))
{
    // Erst sammeln, dann löschen: während foreach darf sich die Liste nicht ändern
    List<Ship> waitingShips = new List<Ship>();
    foreach (Task task in _pendingTasks)
    {
        if (task.GetTaskType() == TaskType.Docking)
        {
            waitingShips.Add(task.GetShip());
        }
    }

    foreach (Ship ship in waitingShips)
    {
        int removedTasks = RemoveTasksOfShip(_pendingTasks, ship);
        Console.WriteLine($"{_currentTime:HH:mm}  {ship.GetName()} fährt weiter ({removedTasks} Tasks gestrichen)");
    }
}
```

Ein offener Docking-Task heißt: Das Schiff hat noch nicht angedockt. Angedockte Schiffe haben
keinen Docking-Task mehr in `_pendingTasks` und werden deshalb normal fertig abgefertigt. Nach dem
ersten Streichen findet die Abfrage in späteren Durchläufen keine Docking-Tasks mehr und gibt nichts
mehr aus.

Python: zuerst `waiting = [t.get_ship() for t in pending if t.get_type() == "Docking"]`, dann
`for ship in waiting: ...`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 3-schwer/14-weiterfahrt-nach-wartezeit
```
