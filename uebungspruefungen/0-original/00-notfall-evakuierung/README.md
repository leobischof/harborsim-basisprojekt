# Beispielerweiterung – Notfall-Evakuierung des Hafenpersonals

Quelle: Repetitorium-Beispiel WS26 des Instituts. Die Angabe steht hier wörtlich, die Musterlösung
ist an unser Projekt angepasst.

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Im Hafenbetrieb können jederzeit unvorhergesehene Notfälle, wie eine Sturmwarnung, eintreten.
Für einen solchen Fall, soll die Simulation um eine Notfall-Evakuierung des Personals erweitert
werden.

Implementieren Sie dazu in der Klasse „Harbor“ eine neue statische Methode „EmergencyStopTasks“,
die auch von außerhalb der Klasse aufgerufen werden kann. Der Methode wird eine Liste von Tasks
übergeben (bspw. aktuell laufende Tasks). Sie soll über alle übergebenen Tasks iterieren, jeden
Task beenden und die gesamte Anzahl der so evakuierten Mitarbeiter aufsummieren. Zuletzt soll die
übergebene Liste der Tasks geleert und die Gesamtanzahl der evakuierten Mitarbeiter
zurückgegeben werden.

Des Weiteren soll die bestehende Methode „Run()“ in der Klasse „Harbor“ vor dem Starten neuer
Tasks um eine Notfall-Abfrage erweitern (keine neue Methode nötig). Mit einer Wahrscheinlichkeit
von 1% soll ein Notfall ausgelöst werden. In diesem Fall, sollen alle noch offenen Tasks
(„_pendingTasks“) geleert und die statische Methode EmergencyStopTasks aufgerufen werden, welcher
die aktuell laufenden Tasks übergeben werden („_runningTasks“). Geben Sie anschließend eine
geeignete Notfallmeldung inkl. der Anzahl der evakuierten Mitarbeiter auf der Konsole aus und
beenden Sie die Methode „Run()“ vorzeitig.

## Hinweise

/

## Zum Üben

**Aufgabe 00** · **Stufe:** Original · **Zielzeit:** 15 Minuten · **Stoff:** statische Methoden,
Listen, `Random` (UE03–UE06)

### Anpassung an unser Projekt

- Die Vorlage des Instituts verwendet Properties (`task.Workers`). Unser Projekt arbeitet mit
  Get-Methoden, deshalb braucht `Task` noch `GetWorkers()`, das die Liste `_workers` zurückgibt.
- `Task.EndTask()` leert `_workers` nicht. Die Anzahl stimmt also auch, wenn man sie erst nach dem
  Beenden abfragt.

### Wie getestet wird

Der Notfall kommt zufällig, mit 1 % in jedem Durchlauf der Schleife in `Run()`. Mit den normalen
Daten läuft die Schleife 27-mal, der Notfall käme also in etwa jedem vierten Lauf. Eine feste
Soll-Ausgabe kann ihn deshalb nicht verlässlich prüfen.

Das Szenario `test/ohne-schiffe/` prüft darum nur, was sicher gleich bleibt: eine eigene
`ships.csv` ohne Schiffe, Eingaben `2`, `0`. Ohne Tasks wird die Schleife nie betreten, also wird
auch nie gewürfelt. Das Szenario zeigt, dass die Lösung kompiliert und die Simulation sonst
unverändert läuft. Es besteht auch ohne Lösung (reines Kontroll-Szenario wie `normales-format` in
Aufgabe 4). Wie man den Notfall selbst sicher auslöst, steht in der Lösung.

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 0-original/00-notfall-evakuierung -Eigene
```
