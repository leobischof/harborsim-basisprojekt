# Lösung zu Aufgabe 9 – Passagierschiffe haben Vorrang

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind `Ships/Ship/Ship.cs`,
`Ships/PassengerShip.cs`, die neue Datei `Ships/DockingOrderComparer.cs` und
`Simulation/Harbor/Harbor.cs`.

## Lösungsablauf, Teil 1 – Vorrang und „DockingOrderComparer“

`Ship` bekommt `GetId()` (gibt nur `_id` zurück) und eine virtuelle Methode, `PassengerShip`
überschreibt sie:

```csharp
// Ship.cs
public virtual bool GetHasPriority()
{
    return false;
}

// PassengerShip.cs
public override bool GetHasPriority()
{
    return true;
}
```

Der Comparer liefert eine negative Zahl, wenn `x` zuerst kommt, und eine positive, wenn `y` zuerst
kommt:

```csharp
public int Compare(Ship x, Ship y)
{
    if (x.GetHasPriority() && !y.GetHasPriority())
    {
        return -1;
    }

    if (!x.GetHasPriority() && y.GetHasPriority())
    {
        return 1;
    }

    // Sort ist nicht stabil, deshalb entscheidet bei Gleichstand die Id
    return x.GetId().CompareTo(y.GetId());
}
```

Virtuelle Methode statt `if (ship is PassengerShip)`: Ein neuer Schiffstyp mit Vorrang überschreibt
einfach `GetHasPriority()`, `Harbor` bleibt gleich. Ohne den Id-Vergleich besteht `normale-daten`
(10 Schiffe) trotzdem, `viele-schiffe` (18 Schiffe) aber nicht: Bis 16 Elemente lässt .NET gleiche
Elemente in Ruhe, ab 17 nicht mehr sicher. Dort legt dann Nereus vor Helios an.

Python: Klassenattribut `has_priority = False` in `Ship`, `True` in `PassengerShip`, sortiert nach
dem Schlüssel `(not s.has_priority, s.id)`.

## Lösungsablauf, Teil 2 – Tasks in sortierter Reihenfolge anlegen

In `Harbor.cs`, wo die drei Tasks je Schiff angelegt werden, läuft die Schleife jetzt über eine
sortierte Kopie:

```csharp
// Eine Kopie sortieren, damit _ships in CSV-Reihenfolge bleibt.
List<Ship> taskOrder = new List<Ship>(_ships);
taskOrder.Sort(new DockingOrderComparer());
foreach (Ship ship in taskOrder)
{
    // drei Tasks wie bisher
}
```

Der Rest der Simulation bleibt, wie er ist: Sie geht `_pendingTasks` von vorne nach hinten durch
und startet alles, was gerade möglich ist. `_ships` bleibt in CSV-Reihenfolge, deshalb ändert sich
die Übersicht nicht.

Python: `task_order = list(ships)` und dann `task_order.sort(...)`, nicht `ships.sort(...)`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 3-schwer/09-passagiere-zuerst
```
