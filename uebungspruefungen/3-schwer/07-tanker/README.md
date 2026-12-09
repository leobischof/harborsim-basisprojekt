# Beispielerweiterung – Neuer Schiffstyp Tanker

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Der Hafen fertigt ab sofort auch Tanker ab. In `ships.csv` stehen sie mit dem Typ „Tanker“,
„Val1“ ist bei ihnen die Ladung in m³ (ganze Zahl). Bisher überspringt das Programm solche Zeilen
mit `unbekannter Schiffstyp "Tanker"`.

Implementieren Sie dazu eine neue Klasse „TankerShip“, die von „Ship“ erbt. Eine negative Ladung
ist ein Fehler: Die Zeile wird mit dem Grund `<Name>: Die Ladung darf nicht negativ sein.`
übersprungen.

Personal beim Beladen: der normale Bedarf aller Schiffe (Hafenarbeiter nach Länge) und zusätzlich
Hafenarbeiter („DockWorker“) für die Schläuche, je angefangene 5000 m³ einer. Bei mehr als
10000 m³ ist einer davon qualifiziert, bei mehr als 20000 m³ ist einer davon Experte.

Das Beladen dauert 20 Minuten + m³ / 200, auf ganze Minuten aufgerundet. Andocken und Ablegen
dauern wie bei allen Schiffen.

Die Beschreibung ist wie bei allen Schiffen, dahinter `, Tanker mit <m³> m³ Ladung`. Beim Beladen
wird `       -> <Name>: <m³> m³ gepumpt` ausgegeben (gleiche Einrückung wie bei den anderen
Schiffen).

Des Weiteren soll die bestehende Methode „ParseShip“ in der Klasse „Program“ für den Typ „Tanker“
ein „TankerShip“ anlegen.

## Hinweise

- Vorbild ist `CargoShip` im Ordner `Ships/`: Konstruktor mit Prüfung, `GetLoadingStaff`,
  `GetDuration`, `GetDescription` und `Load`.
- `Load` ist in `Ship` `abstract`: Ohne eigenes `Load` lässt sich `TankerShip` nicht kompilieren.
- Teilen mit `200` statt `200.0` rechnet mit ganzen Zahlen (Python: `//` statt `/`).
- Das Basis-Szenario `tests/scenarios/kaputte-csv` erwartet noch `unbekannter Schiffstyp "Tanker"`.
  Nach der Änderung scheitert es dort, das ist bei dieser Aufgabe richtig.

## Zum Üben

**Aufgabe 7** · **Stufe:** schwer · **Zielzeit:** 20 Minuten · **Stoff:** Vererbung, abstrakte
Klassen, Exceptions, Dateien (UE04–UE07)

### Beispielausgabe

Aus der Simulation mit zwei Tankern (Szenario `mit-tankern`):

```
Schiffe:
  #5 Baltic Venture, 92 m lang, 16,2 m breit, 5,4 m Tiefgang, Frachtschiff mit 120 Containern
  #6 Nordlicht, 182 m lang, 32,2 m breit, 11,5 m Tiefgang, Tanker mit 12000 m³ Ladung
  ...
06:30  START  Loading   | Nordlicht | 06:30-07:50 | Freya, Gabriel, Helena, Isaac, Caleb, Diana, Adrian
...
07:50  ENDE   Loading   | Nordlicht | 06:30-07:50 | Freya, Gabriel, Helena, Isaac, Caleb, Diana, Adrian
       -> Nordlicht: 12000 m³ gepumpt
```

Nordlicht (182 m, 12000 m³) braucht beim Beladen 4 Hafenarbeiter nach Länge (einer Experte) und 3
für die Schläuche (einer qualifiziert), zusammen also 7. Das Beladen dauert 20 + 60 = 80 Minuten.

### Testszenarien

- `test/mit-tankern/`: eigene `ships.csv` mit zwei Tankern, Eingaben `2`, `0`. Ganze Simulation.
- `test/negative-ladung/`: eigene `ships.csv` mit einem Tanker mit `-100` m³, Eingabe `0`.

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 3-schwer/07-tanker -Eigene
```
