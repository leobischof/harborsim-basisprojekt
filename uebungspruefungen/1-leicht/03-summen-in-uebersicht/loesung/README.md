# Lösung zu Aufgabe 3 – Container und Passagiere gesamt in der Übersicht

Die Änderungen stehen als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten
Zeilen, `-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen sind `Ships/CargoShip.cs`,
`Ships/PassengerShip.cs` und `Simulation/Harbor/Harbor.Output.cs`.

## Lösungsablauf, Teil 1 – Neue Get-Methoden

Das Feld bleibt `private`, dazu kommt eine Get-Methode, die es nur zurückgibt (wie `GetName()` in
`Ship`). In `CargoShip.cs`:

```csharp
// Nur lesen, damit Harbor die Container zusammenzählen kann
public int GetContainerNumber()
{
    return _containerNumber;
}
```

Dasselbe gibt es als `GetPassengerNumber()` mit `_passengerNumber` in `PassengerShip.cs`. Eine
Set-Methode gibt es nicht, deshalb kann die Anzahl von außen nicht geändert werden.

Python: eine Methode `def get_container_number(self): return self._container_number`.

## Lösungsablauf, Teil 2 – Summen in „PrintOverview()“

In `Harbor.Output.cs`, nach der Schleife über die Schiffsbeschreibungen und vor `Mitarbeiter:`:

```csharp
int containers = 0;
int passengers = 0;
foreach (Ship ship in _ships)
{
    if (ship is CargoShip)
    {
        containers += ((CargoShip)ship).GetContainerNumber();
    }
    else if (ship is PassengerShip)
    {
        passengers += ((PassengerShip)ship).GetPassengerNumber();
    }
}

Console.WriteLine($"Container gesamt: {containers}");
Console.WriteLine($"Passagiere gesamt: {passengers}");
```

Ohne Cast kennt der Compiler nur `Ship`, und `Ship` hat kein `GetContainerNumber()`. Die Summen
beginnen bei 0, gibt es keine Schiffe eines Typs, steht deshalb automatisch 0 da. Kontrolle von
Hand: Container 120 + 340 + 650 + 1100 + 1800 = 4010, Passagiere 160 + 420 + 900 + 1800 + 3200 =
6480.

Python: `if isinstance(ship, CargoShip): containers += ship.get_container_number()`. Einen Cast
braucht Python nicht, weil der Typ erst beim Ausführen geprüft wird.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 1-leicht/03-summen-in-uebersicht
```
