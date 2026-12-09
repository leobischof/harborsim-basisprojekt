# Beispielerweiterung – Keine leere Simulation

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Werden im Menü alle Schiffe oder alle Mitarbeiter auf „nicht verfügbar“ gestellt, startet die
Simulation trotzdem und gibt eine leere oder blockierte Simulation aus. Das soll in Zukunft
verhindert werden.

Implementieren Sie dazu in der Klasse „Program“ eine neue statische Methode „CountAvailable“, die
nur innerhalb der Klasse aufgerufen werden kann. Der Methode wird ein Verfügbarkeits-Dictionary
übergeben (so wie „_shipAvailable“ oder „_workerAvailable“). Sie soll über alle Werte iterieren
und zurückgeben, wie viele Einträge auf verfügbar (`true`) stehen.

Des Weiteren soll die bestehende Methode „RunSimulation()“ erweitert werden (keine neue Methode
nötig). Gleich am Anfang soll „CountAvailable“ einmal für die Schiffe und einmal für die
Mitarbeiter aufgerufen werden. Ist eine der beiden Zahlen 0, wird nach einer Leerzeile
`Simulation nicht gestartet: <x> Schiffe und <y> Mitarbeiter verfügbar.` ausgegeben und die
Methode sofort beendet. Danach erscheint wieder das Hauptmenü.

## Hinweise

- `available.Values` liefert alle Werte eines Dictionarys, hier also nur die `bool`-Werte
  (Python: `d.values()`).
- Mit `return;` endet eine `void`-Methode vorzeitig.

## Zum Üben

**Aufgabe 13** · **Stufe:** mittel · **Zielzeit:** 15 Minuten · **Stoff:** statische Methoden,
Dictionary, `foreach`, `return` (UE03–UE05)

### Beispielausgabe

Nur die Baltic Venture ist in `ships.csv`, sie wird im Menü auf „nicht verfügbar“ gestellt:

```
=== Hauptmenü ===
1  Verfügbarkeit ändern
2  Simulation starten
0  Beenden
Auswahl: 2

Simulation nicht gestartet: 0 Schiffe und 20 Mitarbeiter verfügbar.

=== Hauptmenü ===
```

### Testszenarien

- `test/keine-schiffe/`: eigene `ships.csv` nur mit der Baltic Venture. Eingaben `1`, `2`, `1`,
  `0`, `0` (Schiff abschalten), dann `2`, `0`.
- `test/keine-mitarbeiter/`: eigene `workers.csv` nur mit Adrian. Eingaben `1`, `1`, `1`, `0`,
  `0` (Mitarbeiter abschalten), dann `2`, `0`. Ausgabe:
  `Simulation nicht gestartet: 10 Schiffe und 0 Mitarbeiter verfügbar.`

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 2-mittel/13-keine-leere-simulation -Eigene
```
