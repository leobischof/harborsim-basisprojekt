# Beispielerweiterung – Schiffe nach Name sortieren

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Die Hafenleitung sucht ein Schiff oft nach seinem Namen. Im Programm stehen die Schiffe bisher
überall in der Reihenfolge der CSV-Datei.

Implementieren Sie eine neue Klasse „ShipNameComparer“, die `IComparer<Ship>` implementiert und
zwei Schiffe zeichenweise (`StringComparison.Ordinal`) nach ihrem Namen vergleicht.

Implementieren Sie in der Klasse „Program“ eine neue Methode „PrintShipsByName“. Sie gibt eine
Leerzeile, die Überschrift `=== Schiffe nach Name ===` und danach alle eingelesenen Schiffe
alphabetisch nach Name sortiert aus. Jede Zeile hat zwei Leerzeichen Einrückung und dieselbe
Beschreibung wie in der Übersicht.

Des Weiteren soll das Hauptmenü in „Main“ einen neuen Punkt `3  Schiffe nach Name` (zwischen `2`
und `0`) bekommen, der „PrintShipsByName“ aufruft.

Die Reihenfolge der Schiffe im Programm ändert sich dadurch nicht: Unter „Verfügbarkeit ändern“ →
„Schiffe“ stehen die Schiffe danach weiter in der Reihenfolge der CSV.

## Hinweise

- Das Hauptmenü steht in `Program/Program.cs` („Main“), die eingelesenen Schiffe liegen in
  `_menuShips`.
- Einen ähnlichen Vergleich gibt es schon: `Worker.CompareTo` in `Staff/Worker.cs`. Ein
  `IComparer<Ship>` funktioniert genauso, steht aber in einer eigenen Klasse mit
  `public int Compare(Ship x, Ship y)`.
- `list.Sort(...)` sortiert die Liste selbst um (Python: `list.sort()`, nicht `sorted()`).
- `ReadNumber` lässt nur Zahlen in einem Bereich zu. Den müssen Sie anpassen.

## Zum Üben

**Aufgabe 5** · **Stufe:** mittel · **Zielzeit:** 15 Minuten · **Stoff:** Klassen, Interfaces,
Listen, Menüs (UE04–UE06)

### Beispielausgabe

```
=== Hauptmenü ===
1  Verfügbarkeit ändern
2  Simulation starten
3  Schiffe nach Name
0  Beenden
Auswahl: 3

=== Schiffe nach Name ===
  #1 Baltic Venture, 92 m lang, 16,2 m breit, 5,4 m Tiefgang, Frachtschiff mit 120 Containern
  #6 Coastal Breeze, 108 m lang, 18,2 m breit, 4,8 m Tiefgang, Passagierschiff mit 160 Passagieren
  #3 Emerald Trader, 194 m lang, 28,7 m breit, 8,8 m Tiefgang, Frachtschiff mit 650 Containern
  ...
  #2 Silver Mariner, 146 m lang, 22,8 m breit, 7,1 m Tiefgang, Frachtschiff mit 340 Containern
```

### Testszenarien

- `test/normale-daten/`: Eingaben `3`, `2`, `0`. Sortierte Liste, danach die ganze Simulation.
- `test/reihenfolge-bleibt/`: Eingaben `3`, `1`, `2`, `0`, `0`, `0`. Sortierte Liste, danach die
  Schiffsliste unter „Verfügbarkeit ändern“ in der CSV-Reihenfolge.

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 2-mittel/05-sortieren-nach-name -Eigene
```
