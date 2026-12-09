# Beispielerweiterung – CSV aus dem österreichischen Excel

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Die Hafenleitung pflegt die Listen jetzt in Excel und speichert sie als CSV. Ein österreichisch
eingestelltes Excel schreibt dabei `;` als Trennzeichen und `,` als Dezimalzeichen, zum Beispiel
`Baltic Venture;Cargo;92;16,2;5,4;120`. Das derzeitige Programm erkennt die Kopfzeile nicht und
überspringt jede Zeile.

Erweitern Sie das Einlesen in der Klasse „Program“ so, dass `ships.csv` und `workers.csv` auch
im Excel-Format vorliegen dürfen. Erkannt wird das Format an der Kopfzeile: Enthält sie ein `;`,
ist die ganze Datei im Excel-Format, sonst im bisherigen Format.

Eine Datei im Excel-Format soll genau so eingelesen werden wie dieselbe Datei im normalen Format:
gleiche Schiffe, gleiche Werte, gleiche Fehlermeldungen bei kaputten Zeilen.

Dateien im bisherigen Format funktionieren unverändert.

## Hinweise

- Alle Zeilen einer Datei liest eine einzige Methode in `Program/Program.CsvFile.cs`. Danach geht
  jede Zeile durch `FirstDataLine`, `CheckUniqueName` und `ParseShip` bzw. `ParseWorker`.
- Es gibt zwei Wege: das Trennzeichen überall durchreichen, oder die Zeilen gleich nach dem
  Einlesen ins normale Format umbauen. Der zweite Weg ist deutlich kürzer.
- `string.Replace(alt, neu)` ersetzt alle Vorkommen (Python: `text.replace(alt, neu)`). Die
  Reihenfolge der Ersetzungen ist wichtig.

## Zum Üben

**Aufgabe 4** · **Stufe:** mittel · **Zielzeit:** 15 Minuten · **Stoff:** Strings, Arrays, Dateien
einlesen (UE03, UE07)

### Testdaten

`test/excel-format/` enthält `ships.csv` und `workers.csv` im Excel-Format, darunter eine kaputte
Zeile (`Broken Line;Cargo;100;abc;5;10`). `test/normales-format/` prüft die normalen Daten.

### Beispielausgabe (Anfang)

```
Zeile 6 in ships.csv übersprungen: Beam "abc" ist keine Zahl
HarborSim – Hafensimulation
4 Schiffe und 13 Mitarbeiter eingelesen.
...
Schiffe:
  #5 Baltic Venture, 92 m lang, 16,2 m breit, 5,4 m Tiefgang, Frachtschiff mit 120 Containern
```

Die Soll-Ausgabe wurde mit dem unveränderten Basisprojekt erzeugt, und zwar mit denselben Daten im
normalen Format. Genau das verlangt die Angabe.

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 2-mittel/04-excel-csv -Eigene
```
