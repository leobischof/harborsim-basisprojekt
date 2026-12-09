# Lösung zu Aufgabe 7 – Neuer Schiffstyp Tanker

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind die neue Datei `Ships/TankerShip.cs`
und in `Program/Program.Parse.cs` ein neuer `case` in `ParseShip`.

## Lösungsablauf, Teil 1 – Neue Klasse „TankerShip“

Ein neuer Schiffstyp ist eine neue Unterklasse von `Ship`, genau wie `CargoShip`. Konstruktor mit
Prüfung:

```csharp
public class TankerShip : Ship
{
    // Ladung in m³, kommt aus Val1 in ships.csv
    private int _cubicMeters;


    public TankerShip(string name, double length, double beam, double draft, int cubicMeters)
        : base(name, length, beam, draft)
    {
        if (cubicMeters < 0)
        {
            throw new ArgumentException($"{name}: Die Ladung darf nicht negativ sein.");
        }

        _cubicMeters = cubicMeters;
    }
```

Das Personal holt sich zuerst den normalen Bedarf und ergänzt die Schlauch-Arbeiter mit der
vorhandenen Hilfsmethode `AddStaffWithLeader`. `SkillMatrix.Add` zählt dazu, die 3 neuen
Hafenarbeiter kommen also zu den 4 nach Länge hinzu:

```csharp
SkillMatrix staff = base.GetLoadingStaff();
int count = (int)Math.Ceiling(_cubicMeters / 5000.0);
// leaderLevel: Beginner, über 10000 Qualified, über 20000 Expert
AddStaffWithLeader(staff, SkillType.DockWorker, count, leaderLevel);
return staff;
```

Die Dauer beim Beladen, sonst `base.GetDuration(taskType)`:

```csharp
return TimeSpan.FromMinutes(Math.Ceiling(20 + _cubicMeters / 200.0));
```

`200.0` statt `200`: `3500 / 200` ist in C# `17` (ganzzahlig), `3500 / 200.0` ist `17.5`. Mit `17`
käme Polarstern auf 37 statt 38 Minuten, genau das prüft `mit-tankern`. Dazu kommen
`GetDescription` (`base.GetDescription()` + Tanker-Text) und `Load` mit derselben
Angedockt-Prüfung wie in `CargoShip`. Die Exception im Konstruktor reicht: `LoadShips` fängt
`ArgumentException` schon ab und gibt `Zeile N in ships.csv übersprungen: <Grund>` aus.

Python: `class TankerShip(Ship):` mit `super().__init__(...)` und überschriebenen Methoden.

## Lösungsablauf, Teil 2 – Neuer Fall in „ParseShip“

Im `switch` von `ParseShip`:

```csharp
case "Tanker":
    return new TankerShip(name, length, beam, draft, val1);
```

Der Rest des Programms (Harbor, StaffPool, Übersicht) arbeitet nur mit `Ship` und muss nicht
angefasst werden. Er ruft `GetLoadingStaff`, `GetDuration`, `GetDescription` und `Load` auf, und
C# nimmt automatisch die Version des Tankers. Für die Schläuche reichen Hafenarbeiter, ein neuer
`SkillType` müsste auch in `workers.csv` und im `StaffPool` vorkommen.

Python: `case "Tanker": return TankerShip(name, length, beam, draft, val1)`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 3-schwer/07-tanker
```
