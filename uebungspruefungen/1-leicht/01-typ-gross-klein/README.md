# Beispielerweiterung – Schiffstyp unabhängig von Groß-/Kleinschreibung

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Die Reederei schickt ihre `ships.csv` neuerdings aus einem anderen Programm. Dort steht der
Schiffstyp mal als „cargo“, mal als „PASSENGER“, mal wie bisher als „Cargo“. Das derzeitige
Programm erkennt nur die exakte Schreibweise „Cargo“ bzw. „Passenger“ und überspringt alle
anderen Zeilen.

Passen Sie die bestehende Methode in der Klasse „Program“ an, die aus einer CSV-Zeile ein Schiff
erzeugt, sodass der Schiffstyp unabhängig von Groß- und Kleinschreibung erkannt wird: „cargo“,
„Cargo“, „CARGO“ und „cArGo“ sind alle ein Frachtschiff, dasselbe gilt für „Passenger“.

Ein wirklich unbekannter Typ (z. B. „Tanker“) soll weiterhin mit derselben Meldung wie bisher
übersprungen werden. In der Meldung steht der Typ so, wie er in der Datei steht.

Sonst ändert sich nichts an der Ausgabe.

## Hinweise

- Betroffen ist nur eine Methode in `Program/Program.Parse.cs`.
- Python-Gegenstück: `text.lower()`.

## Zum Üben

**Aufgabe 1** · **Stufe:** leicht · **Zielzeit:** 10 Minuten · **Stoff:** Strings, `switch` (UE03)

### Testdaten

`test/gemischte-schreibweise/ships.csv`:

```
Name,Type,Length,Beam,Draft,Val1
Baltic Venture,cargo,92,16.2,5.4,120
Coastal Breeze,PASSENGER,108,18.2,4.8,160
Silver Mariner,Cargo,146,22.8,7.1,340
Seaside Spirit,passenger,156,23.5,5.9,420
Black Pearl,Tanker,120,20.0,6.0,500
```

### Beispielausgabe (Anfang)

```
Zeile 6 in ships.csv übersprungen: unbekannter Schiffstyp "Tanker"
HarborSim – Hafensimulation
4 Schiffe und 20 Mitarbeiter eingelesen.
```

Im derzeitigen Programm stehen hier stattdessen drei Meldungen (`"cargo"`, `"PASSENGER"`,
`"passenger"`) und nur 1 eingelesenes Schiff. Die vollständige Soll-Ausgabe liegt in
`test/gemischte-schreibweise/expected.txt`.

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 1-leicht/01-typ-gross-klein -Eigene
```
