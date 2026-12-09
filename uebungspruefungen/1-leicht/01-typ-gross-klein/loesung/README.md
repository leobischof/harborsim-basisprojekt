# Lösung zu Aufgabe 1 – Schiffstyp unabhängig von Groß-/Kleinschreibung

Die Änderung steht als Patch in [aenderungen.patch](aenderungen.patch): nur die geänderten Zeilen,
`-` = Zeile fällt weg, `+` = Zeile kommt dazu. Betroffen ist nur `Program/Program.Parse.cs`.

## Lösungsablauf, Teil 1 – Vergleich in Kleinbuchstaben

Im `switch` der Parse-Methode wird der Typ vor dem Vergleich klein gemacht, und die `case`-Zweige
vergleichen mit kleingeschriebenen Texten:

```csharp
switch (type.ToLower())
{
    case "cargo":
        return new CargoShip(name, length, beam, draft, val1);
    case "passenger":
        return new PassengerShip(name, length, beam, draft, val1);
```

Damit landen alle Schreibweisen im selben Zweig. `ToLower()` liefert einen neuen String, `type`
selbst ändert sich nicht.

Python: `match type.lower():` mit `case "cargo":`.

## Lösungsablauf, Teil 2 – Meldung mit dem Originaltyp

Der `default`-Zweig bleibt, wie er war:

```csharp
    default:
        throw new FormatException($"unbekannter Schiffstyp \"{type}\"");
}
```

Weil nur im `switch` mit `type.ToLower()` gearbeitet wird und `type` unverändert bleibt, zeigt die
Meldung den Typ so, wie er in der Datei steht (also `"Tanker"`, nicht `"tanker"`).

Python: Strings ändern sich auch dort nie selbst, `type.lower()` lässt `type` unverändert.

## Prüfen

```
powershell -ExecutionPolicy Bypass -File uebungspruefungen/pruefe-loesung.ps1 1-leicht/01-typ-gross-klein
```
