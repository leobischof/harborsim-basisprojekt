# Beispielerweiterung – Arbeitszeit der Tasks

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Die Hafenleitung möchte nach jeder Simulation wissen, wie viel Arbeitszeit in den
abgeschlossenen Tasks steckt. Gemeint ist die Summe der Dauer aller Tasks, unabhängig davon, ob
sie gleichzeitig liefen.

Implementieren Sie dazu in der Klasse „Task“ eine neue statische Methode „GetTotalDuration“, die
auch von außerhalb der Klasse aufgerufen werden kann. Der Methode wird eine Liste von Tasks
übergeben. Sie soll über alle übergebenen Tasks iterieren, die Dauer jedes Tasks aufsummieren und
die Summe als `TimeSpan` zurückgeben. Bei einer leeren Liste ist das Ergebnis 0.

Des Weiteren soll die bestehende Methode „PrintSummary()“ in der Klasse „Harbor“ erweitert werden
(keine neue Methode nötig). Rufen Sie direkt nach der Zeile `Abgeschlossene Tasks: …` die Methode
„GetTotalDuration“ mit den abgeschlossenen Tasks („_finishedTasks“) auf und geben Sie das Ergebnis
in der Form `Arbeitszeit der Tasks: <h> h <min> min` aus.

## Hinweise

- Rechnen mit Zeiträumen: `TimeSpan.Zero` ist 0, `+` addiert zwei `TimeSpan` (Python: `timedelta`).
- `(int)zeit.TotalHours` sind die ganzen Stunden, `zeit.Minutes` die restlichen Minuten. So wird
  auch schon `Dauer:` ausgegeben.

## Zum Üben

**Aufgabe 12** · **Stufe:** leicht · **Zielzeit:** 10 Minuten · **Stoff:** statische Methoden,
Listen, `TimeSpan` (UE03–UE05)

### Beispielausgabe

Mit den normalen Daten und 3 Docks:

```
=== Zusammenfassung ===
Ende der Simulation: Montag, 23.11.2026 15:47
Dauer: 9 h 47 min
Abgeschlossene Tasks: 28 von 30
Arbeitszeit der Tasks: 17 h 7 min
Nicht durchgeführte Tasks: 2 (Liste siehe oben)
Noch angedockt: Grand Meridian
```

Die Arbeitszeit ist größer als die Dauer, weil bis zu drei Schiffe gleichzeitig abgefertigt werden.

### Testszenarien

- `test/normale-daten/`: Eingaben `2`, `0`. Ganze Simulation mit den normalen Daten.
- `test/ein-schiff/`: Eingaben `2`, `0`, eigene `ships.csv` nur mit der Baltic Venture. Die
  Tasks laufen nacheinander, Arbeitszeit und Dauer sind deshalb gleich (1 h 32 min).

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 1-leicht/12-arbeitszeit-der-tasks -Eigene
```
