# Lösung zu Aufgabe 11 – Neuer Task Bunkern

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind `Simulation/TaskType.cs`,
`Simulation/Task.cs`, die Klasse `Ship` (Ordner `Ships/Ship/`) und die Klasse `Harbor` (Ordner
`Simulation/Harbor/`).

## Lösungsablauf, Teil 1 – Neuer Tasktyp und was das Schiff dafür weiß

In `TaskType.cs` kommt `Bunkering` zwischen `Loading` und `Undocking` dazu. Bedarf, Dauer und
Meldung gehören zum Schiff, dort stehen auch `GetDockingStaff`, `GetLoadingStaff` und
`GetDuration`:

```csharp
// Ship.Staff.cs – gleich für alle Schiffstypen, darum nicht virtual
public SkillMatrix GetBunkeringStaff()
{
    SkillMatrix staff = new SkillMatrix();
    AddStaffWithLeader(staff, SkillType.DockWorker, 2, SkillLevel.Qualified);
    return staff;
}

// Ship.cs, im switch von GetDuration
case TaskType.Bunkering:
    return TimeSpan.FromMinutes(40);

// Ship.State.cs
public void Bunker()
{
    Console.WriteLine($"       -> {_name}: Treibstoff gebunkert");
}
```

`Task.EndTask` ruft im neuen Zweig `else if (_type == TaskType.Bunkering)` die Methode
`_ship.Bunker()` auf, auf demselben Weg wie `Load()` beim Loading. `CanDoTask` muss nicht geändert
werden: Alles außer Docking geht nur im angedockten Zustand, das passt auch fürs Bunkern.

Python: ein neuer Wert in der `Enum`-Klasse und ein neuer `case` im `match` über den Tasktyp.

## Lösungsablauf, Teil 2 – Vier Tasks und die Reihenfolge-Regeln in „Harbor“

In `Harbor.cs` kommt zwischen Loading und Undocking
`_pendingTasks.Add(new Task(TaskType.Bunkering, ship));` dazu. In `Harbor.Start.cs` wird aus
`HasPendingLoadingTask(ship)` die allgemeinere Methode `HasPendingTask(ship, type)`, der Tasktyp ist
jetzt ein Parameter. Damit lauten die Regeln in `CanStartTask`:

```csharp
// Bunkern erst nach dem Beladen
if (task.GetTaskType() == TaskType.Bunkering && HasPendingTask(ship, TaskType.Loading))
{
    return false;
}

// Ablegen erst, wenn beladen und gebunkert ist
if (task.GetTaskType() == TaskType.Undocking
    && (HasPendingTask(ship, TaskType.Loading) || HasPendingTask(ship, TaskType.Bunkering)))
{
    return false;
}
```

Bei der Wahl des Personals kommt
`else if (task.GetTaskType() == TaskType.Bunkering) { requirement = ship.GetBunkeringStaff(); }`
dazu.

Es braucht beide Regeln. Ohne die Bunkern-Regel würde ein Schiff bunkern, bevor es beladen ist
(nach dem Beladen wird die Liste von vorne durchsucht). Ohne die Ablegen-Regel fällt der Fehler nur
auf, wenn das Bunkern gerade kein Personal bekommt, das Ablegen aber schon. Genau das prüft
`ein-qualifizierter`: Quirin bunkert noch die Ida, also müsste die Jola sonst ohne Treibstoff
ablegen.

Python: `def has_pending_task(self, ship, type):` statt einer eigenen Methode pro Tasktyp.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 4-sehr-schwer/11-bunkern
```
