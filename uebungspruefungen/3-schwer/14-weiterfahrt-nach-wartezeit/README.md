# Beispielerweiterung – Weiterfahrt nach Wartezeit

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Schiffe warten nicht beliebig lange auf einen freien Liegeplatz. Sind seit dem Start der
Simulation 6 Stunden vergangen, fahren alle Schiffe, die noch nicht angedockt haben, zum nächsten
Hafen weiter. Ihre offenen Tasks werden gestrichen. Schiffe, die bereits angedockt sind, werden
normal fertig abgefertigt.

Implementieren Sie dazu in der Klasse „Harbor“ eine neue statische Methode „RemoveTasksOfShip“,
die auch von außerhalb der Klasse aufgerufen werden kann. Der Methode wird eine Liste von Tasks
und ein Schiff übergeben. Sie soll alle Tasks dieses Schiffs aus der Liste entfernen und die
Anzahl der entfernten Tasks zurückgeben.

Legen Sie für die 6 Stunden eine Konstante „MaxWaitingHours“ in der Klasse „Harbor“ an.

Des Weiteren soll die bestehende Methode „Run()“ erweitert werden (keine neue Methode nötig). Zu
Beginn jedes Schleifendurchlaufs, vor `StartPossibleTasks()`, soll geprüft werden, ob die aktuelle
Zeit mindestens Startzeit + „MaxWaitingHours“ ist. Wenn ja, wird für jedes Schiff, das noch einen
offenen Docking-Task hat, „RemoveTasksOfShip“ mit „_pendingTasks“ aufgerufen und eine Zeile
`<HH:mm>  <Name> fährt weiter (<n> Tasks gestrichen)` ausgegeben.

## Hinweise

- Während eine Liste mit `foreach` durchlaufen wird, darf sie nicht verändert werden. Sammeln Sie
  die betroffenen Schiffe zuerst in einer eigenen Liste und streichen Sie erst danach.
- Beim Entfernen mit `RemoveAt` rücken die folgenden Einträge nach vorne. Rückwärts zu laufen
  vermeidet, dass ein Eintrag übersprungen wird (in Python ist das genauso).
- Die Prüfung greift beim ersten Zeitsprung, der auf 12:00 oder später landet. Die Uhrzeit in der
  Ausgabe ist deshalb nicht genau 12:00.

## Zum Üben

**Aufgabe 14** · **Stufe:** schwer · **Zielzeit:** 20 Minuten · **Stoff:** statische Methoden,
Listen, `RemoveAt`, Konstanten, `DateTime` (UE03–UE06)

### Beispielausgabe

Mit den normalen Daten und 3 Docks (Ausschnitt):

```
12:18  ENDE   Undocking | Seaside Spirit | 11:58-12:18 | Linda, Helena, Isaac, Bianca
       -> Dock 3 ist wieder frei
12:18  Northern Crown fährt weiter (3 Tasks gestrichen)
12:18  Grand Horizon fährt weiter (3 Tasks gestrichen)
12:24  ENDE   Docking   | Royal Voyager | 11:54-12:24 | Martin, Elias, Freya, Gabriel
```

In der Zusammenfassung steht dann `Abgeschlossene Tasks: 22 von 24`, weil die 6 gestrichenen Tasks
nicht mehr mitzählen.

### Testszenarien

- `test/normale-daten/`: Eingaben `2`, `0`. Um 12:18 fahren Northern Crown und Grand Horizon
  weiter, Dauer 7 h 17 min.
- `test/ein-dock/`: Eingaben `1`, `3`, `1`, `0` (nur 1 Dock), dann `2`, `0`. Um 12:21 fahren sechs
  Schiffe weiter, danach werden alle verbliebenen Tasks durchgeführt (12 von 12).

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 3-schwer/14-weiterfahrt-nach-wartezeit -Eigene
```
