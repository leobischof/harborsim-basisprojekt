# Lösung zu Aufgabe 5 – Schiffe nach Name sortieren

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind die neue Datei
`Ships/ShipNameComparer.cs`, `Program/Program.Menu.cs` (neue Methode `PrintShipsByName`) und
`Program/Program.cs` (Menü).

## Lösungsablauf, Teil 1 – Neue Klasse „ShipNameComparer“

Die Sortierregel bekommt eine eigene Comparer-Klasse. Das Prinzip ist dasselbe wie bei
`Worker.CompareTo`, nur vergleicht hier eine fremde Klasse zwei Schiffe:

```csharp
public class ShipNameComparer : IComparer<Ship>
{
    // Rückgabe: < 0 -> x zuerst, 0 -> gleich, > 0 -> y zuerst
    public int Compare(Ship x, Ship y)
    {
        return string.Compare(x.GetName(), y.GetName(), StringComparison.Ordinal);
    }
}
```

Eigene Klasse statt `IComparable` in `Ship`: Ship bekommt so keine feste Sortierung eingebaut, und
eine weitere Sortierregel wäre einfach eine weitere Comparer-Klasse. `Ordinal` vergleicht Zeichen
für Zeichen, unabhängig von der Spracheinstellung des Rechners.

Python: `sorted(ships, key=...)` nach dem Namen. C# fragt stattdessen immer zwei Schiffe
gegeneinander ab.

## Lösungsablauf, Teil 2 – „PrintShipsByName“ und neuer Menüpunkt

In `Program.Menu.cs` sortiert die neue Methode eine Kopie der Liste:

```csharp
private static void PrintShipsByName()
{
    List<Ship> sorted = new List<Ship>(_menuShips);
    sorted.Sort(new ShipNameComparer());

    Console.WriteLine();
    Console.WriteLine("=== Schiffe nach Name ===");
    foreach (Ship ship in sorted)
    {
        Console.WriteLine("  " + ship.GetDescription());
    }
}
```

Im Hauptmenü kommen die Zeile `3  Schiffe nach Name` und `case 3: PrintShipsByName(); break;`
dazu, und `ReadNumber("Auswahl: ", 0, 3)` erlaubt jetzt `0` bis `3`.

`Sort` verändert die Liste selbst. Würde man `_menuShips` direkt sortieren, wären die Schiffe unter
„Verfügbarkeit ändern“ danach anders nummeriert. Genau das prüft das Szenario `reihenfolge-bleibt`.

Python: `sorted_ships = list(menu_ships)` und dann `sorted_ships.sort(...)`.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 2-mittel/05-sortieren-nach-name
```
