# Lösung zu Aufgabe 8 – Docks mit Wassertiefe

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind `Ships/Ship/Ship.cs` (neue Methode
`GetDraft`) und die Klasse `Harbor` im Ordner `Simulation/Harbor/`: `Harbor.cs`,
`Harbor.Docks.cs`, `Harbor.Start.cs` und `Harbor.Output.cs`.

## Lösungsablauf, Teil 1 – Wassertiefen und passendes Dock

`Ship` bekommt `GetDraft()`, das nur `_draft` zurückgibt. In `Harbor.cs` stehen die Zahlen als
Konstanten, daneben das neue Array mit demselben Index wie `_dockedShips`. Der Konstruktor füllt es:

```csharp
private const double FirstDockDepth = 6.0;
private const double DockDepthStep = 2.5;
private double[] _dockDepths;

// im Konstruktor:
_dockDepths = new double[dockCount];
for (int i = 0; i < dockCount; i++)
{
    _dockDepths[i] = FirstDockDepth + i * DockDepthStep;
}
```

In `Harbor.Docks.cs` sagt `FitsDock(ship, index)`, ob `ship.GetDraft() < _dockDepths[index]` ist,
und `FitsAnyDock(ship)` prüft das für alle Docks. Die Regel „welches Dock“ steht in genau einer
Methode:

```csharp
// Index des ersten freien Docks, das tief genug ist, sonst -1.
private int FindFreeDock(Ship ship)
{
    for (int i = 0; i < _dockedShips.Length; i++)
    {
        if (_dockedShips[i] == null && FitsDock(ship, i))
        {
            return i;
        }
    }

    return -1;
}
```

`-1` heißt „kein Dock“, weil ein gültiger Index nie negativ ist.

Python: `self._dock_depths = [6.0 + i * 2.5 for i in range(dock_count)]` und bei
`find_free_dock` `return None` statt `-1`.

## Lösungsablauf, Teil 2 – Bestehende Methoden umstellen

`HasFreeDock` bleibt, braucht jetzt aber das Schiff und fragt `FindFreeDock`:

```csharp
private bool HasFreeDock(Ship ship)
{
    return FindFreeDock(ship) >= 0;
}
```

`CanStartTask` in `Harbor.Start.cs` ruft deshalb `!HasFreeDock(ship)` statt `!HasFreeDock()` auf.
`AddShipToDock` holt sich den Index ebenfalls von `FindFreeDock(ship)`, setzt das Schiff dort ein
und wirft bei `index < 0` `Kein passendes freies Dock für <Name>.`. So prüfen Start und Andocken
garantiert dieselbe Regel.

In `PrintOverview` werden die Tiefen in einer Schleife zu `6 m, 8,5 m, 11 m` zusammengebaut (vor
jedem Eintrag außer dem ersten ein `", "`). Nach der Schiffsliste kommt eine Zeile für jedes Schiff,
für das `FitsAnyDock` `false` liefert. Für diese Schiffe braucht die Simulation keinen Sonderfall:
Ihr Docking-Task startet nie, also endet sie mit der vorhandenen Blockiert-Meldung.

Python: `", ".join(f"{d} m" for d in depths)` statt der Schleife.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 3-schwer/08-docks-wassertiefe
```
