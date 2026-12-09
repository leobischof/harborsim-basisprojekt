# Lösung zu Aufgabe 2 – Sicherheitsregel für große Passagierschiffe

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen ist nur `Ships/PassengerShip.cs`.

## Lösungsablauf, Teil 1 – Regel in „GetLoadingStaff()“ von „PassengerShip“

`PassengerShip.GetLoadingStaff()` holt sich den Basisbedarf (Hafenarbeiter) aus `Ship`, ergänzt
die Passagierkoordinatoren und gibt die Matrix zurück. Genau dort, vor dem `return`, kommt die neue
Regel dazu:

```csharp
// Sicherheitsregel: über 1500 Passagiere zusätzlich ein Experten-Lotse
if (_passengerNumber > 1500)
{
    staff.Add(SkillType.Pilot, SkillLevel.Expert, 1);
}

return staff;
```

Die Regel betrifft nur Passagierschiffe und nur das Beladen, also gehört sie in die
`override`-Methode von `PassengerShip`. `Ship` und `CargoShip` bleiben unberührt. `> 1500` und
nicht `>= 1500`: „mehr als 1500“ schließt 1500 selbst aus, genau diesen Grenzfall prüft Ocean Dream.

Python: `if self._passenger_number > 1500: staff.add(...)` in der überschriebenen Methode.

## Lösungsablauf, Teil 2 – Den Rest erledigt der bestehende Code

Wo der Bedarf gebraucht wird, ändert sich nichts. In `Harbor.Start.cs` wird für einen Loading-Task
schon jetzt die Matrix des Schiffs geholt:

```csharp
requirement = ship.GetLoadingStaff();
```

Weil `GetLoadingStaff()` überschrieben ist, landet ein `PassengerShip` automatisch in der neuen
Version. `StaffPool.TrySelect` sucht danach für jede Zeile der Matrix passendes Personal. Fehlt der
Lotse, startet der Task eben später.

Python: dasselbe Prinzip, `ship.get_loading_staff()` ruft immer die Methode der echten Klasse auf.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 1-leicht/02-lotse-grosse-passagierschiffe
```
