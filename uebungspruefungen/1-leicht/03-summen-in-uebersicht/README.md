# Beispielerweiterung – Container und Passagiere gesamt in der Übersicht

## Angabe

*Erweitern Sie Ihr Projekt mit Anpassungen der derzeitigen Lösung bzw. Implementierung zusätzlicher Attribute, Methoden und/oder Klassen.*

Die Hafenleitung will vor dem Start der Simulation auf einen Blick sehen, wie viel Arbeit
ansteht: wie viele Container insgesamt verladen werden und wie viele Passagiere an Bord gehen.

Implementieren Sie dazu in der Klasse „CargoShip“ eine neue Methode „GetContainerNumber“ und in
der Klasse „PassengerShip“ eine neue Methode „GetPassengerNumber“, die jeweils die Anzahl
zurückgeben. Die Felder selbst bleiben `private`, von außen darf die Anzahl nur gelesen, nicht
geändert werden.

Des Weiteren soll die bestehende Methode „PrintOverview()“ in der Klasse „Harbor“ erweitert
werden. Direkt nach der Schiffsliste und vor `Mitarbeiter:` stehen zwei neue Zeilen
`Container gesamt: <Summe>` und `Passagiere gesamt: <Summe>`.

Gibt es keine Schiffe eines Typs, steht dort `0`.

## Hinweise

- Die Übersicht druckt `PrintOverview` in `Simulation/Harbor/Harbor.Output.cs`.
- Die Liste enthält `Ship`-Objekte. Ob ein Schiff in Wirklichkeit ein `CargoShip` ist, prüft man
  mit `is` (Python: `isinstance`). Danach kommt man mit einem Cast an dessen eigene Methoden.

## Zum Üben

**Aufgabe 3** · **Stufe:** leicht · **Zielzeit:** 10 Minuten · **Stoff:** Get-Methoden, Schleifen,
`is` und Cast (UE03–UE05)

### Beispielausgabe (Ausschnitt, normale Daten)

```
Schiffe:
  #11 Baltic Venture, 92 m lang, 16,2 m breit, 5,4 m Tiefgang, Frachtschiff mit 120 Containern
  ...
  #20 Grand Horizon, 316 m lang, 44,6 m breit, 8,9 m Tiefgang, Passagierschiff mit 3200 Passagieren
Container gesamt: 4010
Passagiere gesamt: 6480
Mitarbeiter:
  #21 Adrian (DockWorker, Expert)
```

Die vollständige Soll-Ausgabe liegt in `test/normale-daten/expected.txt`.

### Testen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 1-leicht/03-summen-in-uebersicht -Eigene
```
