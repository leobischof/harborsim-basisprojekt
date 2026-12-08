# HarborSim – Basisprojekt

Hafensimulation in C# für die Lehrveranstaltung Ingenieurinformatik II (TU Graz, WS 2026/27).
Das ist das Basisprojekt für die Prüfung: fertig, lauffähig und für einen Python-Leser kommentiert.

- **Kommentarfreie Fassung** (für die Prüfung): Branch [`ohne-kommentare`](../../tree/ohne-kommentare),
  Download über *Code → Download ZIP*. Der Branch wird bei jedem Push auf `main` automatisch neu erzeugt.
- **Übungen** zu UE03 bis UE07: [ingenieurinformatik-2-uebungen](https://github.com/leobischof/ingenieurinformatik-2-uebungen)
- **Fachbegriffe** Englisch ↔ Deutsch ↔ Python: [GLOSSARY.md](GLOSSARY.md)
- **Übungsprüfungen** zum Erweiterungsteil (10–25 min, mit Tests und Musterlösung):
  [uebungspruefungen/](uebungspruefungen/README.md)

> Die Angabe (PDF, Klassendiagramm, Flowcharts) ist urheberrechtlich geschützt (© TU Graz) und
> deshalb nicht im Repo. Unten steht sie in eigenen Worten.

## Starten

```
dotnet run --project HarborSim
dotnet run --project HarborSim -- 2026-11-23      # mit festem Startdatum (yyyy-MM-dd)
```

In Zed: Terminal öffnen (`` Ctrl+` ``) und den Befehl im Repo-Ordner eingeben.

Tests (PowerShell): `./tests/run-tests.ps1`. Das Skript baut das Programm, spielt jedes Szenario in
`tests/scenarios/` über `input.txt` durch und vergleicht die Ausgabe mit `expected.txt`.
Liegen im Szenario-Ordner eigene `ships.csv`/`workers.csv`, ersetzen sie für diesen Lauf die normalen
Daten; `fehlende-dateien.txt` listet Daten-Dateien, die vorher gelöscht werden (siehe `kaputte-csv`,
`fehlende-datei`). Jede Datei in einem Unterordner `erwartete-dateien/` muss nach dem Lauf genau so
neben dem Programm liegen (für Aufgaben, in denen das Programm selbst eine Datei schreibt).
Mit `-Projekt <Ordner>` und `-Szenarien <Ordner>` testet das Skript eine andere Projektkopie bzw. andere
Szenarien; das nutzt `uebungspruefungen/pruefe-loesung.ps1`.

Kommentarfreie Fassung lokal erzeugen: `python tools/strip_comments.py ../harborsim-ohne-kommentare`

Syntax-Index prüfen (stimmen alle Datei:Zeile-Angaben unten noch?): `python tools/check_syntax_index.py`
(mit `--fix` werden verrutschte Zeilennummern automatisch korrigiert)

## Aufbau

```
harborsim-basisprojekt/
├── HarborSim.sln
├── HarborSim/
│   ├── Program/                       ← eine Klasse Program, auf mehrere Dateien verteilt (partial class)
│   │   ├── Program.cs                 ← Felder, Main, Startzeit
│   │   ├── Program.Menu.cs            ← Zahl einlesen, Untermenü, Anzahl der Docks
│   │   ├── Program.Availability.cs    ← Mitarbeiter und Schiffe umschalten
│   │   ├── Program.Simulation.cs      ← Simulationslauf starten
│   │   ├── Program.Csv.cs             ← ships.csv und workers.csv Zeile für Zeile einlesen
│   │   ├── Program.CsvFile.cs         ← Datei lesen, Kopfzeile erkennen
│   │   └── Program.Parse.cs           ← CSV-Zeile → Schiff bzw. Mitarbeiter
│   ├── Data/                          ← ships.csv, workers.csv (werden neben die .exe kopiert)
│   ├── Ships/                         ← CargoShip, PassengerShip
│   │   └── Ship/                      ← eine Klasse Ship (abstrakt), auf drei Dateien verteilt
│   │       ├── Ship.cs                ← Felder, Konstruktor, Getter, Dauer
│   │       ├── Ship.Staff.cs          ← Personalbedarf
│   │       └── Ship.State.cs          ← angedockt / beschäftigt
│   ├── Staff/                         ← SkillType, SkillLevel, Worker, SkillMatrix, StaffPool
│   └── Simulation/                    ← TaskType, Task
│       └── Harbor/                    ← eine Klasse Harbor, auf fünf Dateien verteilt
│           ├── Harbor.cs              ← Felder, Konstruktor, Simulationsschleife Run
│           ├── Harbor.Start.cs        ← offene Tasks prüfen und starten
│           ├── Harbor.Finish.cs       ← Zeitsprung, Tasks abschließen
│           ├── Harbor.Docks.cs        ← Docks belegen und freigeben
│           └── Harbor.Output.cs       ← Übersicht, Task-Zeilen, Zusammenfassung
├── tests/                             ← run-tests.ps1 + ein Ordner pro Szenario
├── uebungspruefungen/                 ← Übungsaufgaben zum Erweiterungsteil, je Angabe, Test, Lösungs-Patch
└── tools/                             ← strip_comments.py, check_syntax_index.py, make_pdf.py
```

Ein Namespace `HarborSim`, eine Klasse bzw. ein Enum pro Datei, Ordner nach Fachbereich. Ausnahme
sind die drei großen Klassen `Program`, `Ship` und `Harbor`: Jede ist mit `partial` auf mehrere
Dateien in einem eigenen Ordner mit dem Namen der Klasse verteilt. Der Compiler setzt sie wieder zu
einer Klasse zusammen, es bleibt also bei den Klassen aus dem Klassendiagramm. Jede Datei hat eine
Aufgabe, z. B. `Harbor.Docks.cs`. Ohne Kommentare hat keine Datei mehr als gut 100 Zeilen.

Die Properties aus dem Klassendiagramm sind wie in den Übungen als private Felder mit Get-Methoden
umgesetzt, z. B. `Name` → `_name` und `GetName()`. `Type` heißt `GetTaskType()`, weil `GetType()`
schon jedes Objekt hat. Eine Get-Methode gibt es nur, wo von außen wirklich gelesen wird.

## Die Angabe in eigenen Worten

Ein Hafen hat mehrere **Docks** (Standard 3, einstellbar 1 bis 10). Angekündigte **Schiffe**
(`ships.csv`) sollen an einem Tag abgefertigt werden, dafür steht **Personal** (`workers.csv`) bereit.

**Ablauf je Schiff:** Docking → Loading → Undocking, genau in dieser Reihenfolge.

- Docking startet nur, wenn das Schiff nicht beschäftigt und nicht angedockt ist und ein Dock frei ist.
- Loading und Undocking starten nur, wenn das Schiff angedockt und nicht beschäftigt ist.
- Undocking startet erst, wenn für das Schiff kein Loading mehr offen ist.
- Ein Task startet nur, wenn das gesamte Personal verfügbar ist. Sonst wird niemand reserviert.
- Ein Mitarbeiter arbeitet immer nur an einem Task.

**Personalbedarf:**

| Task | Bedarf |
| --- | --- |
| Docking / Undocking | 3 Hafenarbeiter (beliebiges Level); über 100 m zusätzlich 1 qualifizierter Lotse, über 200 m stattdessen 1 Experten-Lotse |
| Loading (alle Schiffe) | 1 Hafenarbeiter je angefangene 50 m; über 75 m einer davon qualifiziert, über 150 m einer davon Experte |
| Loading Frachtschiff | zusätzlich 1 Kranführer je angefangene 400 Container; über 500 einer qualifiziert, über 1000 einer Experte |
| Loading Passagierschiff | zusätzlich 1 Passagierkoordinator je angefangene 750 Passagiere; über 1000 einer qualifiziert, über 2500 einer Experte |

„Einer davon Experte“ heißt: einer bekommt das höhere Level, alle anderen sind Beginner.
Ein höheres Level darf ein niedrigeres ersetzen. Ausgewählt werden immer die Mitarbeiter mit dem
niedrigsten noch ausreichenden Level, damit Experten für schwere Aufgaben frei bleiben.

**Dauer:** Docking 30 min, Loading 60 min, Undocking 20 min. Loading Frachtschiff: 30 min +
Container / 10, Passagierschiff: 15 min + Passagiere / 50, jeweils auf ganze Minuten aufgerundet.

**Simulation:** Start am folgenden Werktag (Mo bis Fr, nie heute) um 06:00. Es werden alle möglichen Tasks
gestartet, dann springt die Zeit zum nächsten Task-Ende. Alle Tasks, die zu diesem Zeitpunkt enden,
werden gemeinsam abgeschlossen (Personal und Schiff wieder frei, nach Undocking auch das Dock),
danach werden wieder neue Tasks gestartet. Läuft nichts mehr, obwohl noch Tasks offen sind, ist die
Simulation **blockiert**: Das Programm listet die nicht durchführbaren Tasks auf und hört auf. Ein
Schiff, das angelegt hat, aber nicht beladen werden kann, bleibt angedockt und belegt sein Dock.

**Menü:** Mitarbeiter an- und abwesend schalten, Schiffe ein- und ausplanen, Anzahl der Docks
ändern, Simulation starten (beliebig oft), Beenden. Ungültige Eingaben werden abgewiesen.

**Fehler:** Fehlt eine CSV-Datei oder ist eine Zeile kaputt (keine Zahl, unbekannter Schiffstyp,
unbekannter Skilltyp oder Level, Name doppelt), gibt es eine Meldung und die Zeile wird übersprungen.
Fehlt die Kopfzeile, wird schon Zeile 1 als Datensatz gelesen und ein Hinweis ausgegeben.

### Ergebnis mit den Original-Daten

Mit den Original-CSVs und 3 Docks endet die Simulation **blockiert**: Die *Grand Meridian* hat
1800 Container und braucht deshalb 5 Kranführer (1800 / 400 = 4,5, aufgerundet 5), im Personal
gibt es aber nur 4. Sie legt an, kann nicht beladen werden und bleibt an ihrem Dock liegen. Das ist
richtig so: Die Regeln lassen keinen Start mit zu wenig Personal zu. Alle anderen Schiffe werden
fertig (28 von 30 Tasks, Ende Montag 15:47).

### Warum zählen die IDs bei einem zweiten Lauf weiter?

Vor jeder Simulation werden die CSVs neu eingelesen, damit kein Schiff mehr angedockt und kein
Mitarbeiter mehr beschäftigt ist. Die IDs vergibt der statische Zähler `_nextId` in `Worker` und
`Ship`. Er gehört zur Klasse und läuft deshalb einfach weiter: beim Programmstart Schiffe #1 bis
#10, im ersten Lauf #11 bis #20, im zweiten #21 bis #30. Das ist bewusst so, weil das
Klassendiagramm keine Methode zum Zurücksetzen des Zählers vorsieht. Jede ID ist damit über das
ganze Programm eindeutig. Am Ergebnis der Simulation ändert das nichts.

## Syntax-Index

Wo welcher Stoff aus UE03 bis UE07 im Code vorkommt. Der Link springt auf GitHub direkt zur Zeile,
der Commit zeigt, in welchem Schritt die Stelle entstanden ist.

### UE03 · Datentypen, Kontrollstrukturen, Klassen

| Thema | Python | Fundstelle | Code | Commit |
| --- | --- | --- | --- | --- |
| Klasse | `class Task:` | [Task.cs:11](HarborSim/Simulation/Task.cs#L11) | `public class Task` | 3ddf69c |
| Get-Methode (Feld bleibt privat) | `def get_name(self)` | [Worker.cs:41](HarborSim/Staff/Worker.cs#L41) | `public string GetName()` | a158485 |
| berechneter Wert als Methode | Methode ohne eigenes Feld | [Ship.Staff.cs:13](HarborSim/Ships/Ship/Ship.Staff.cs#L13) | `return CalculateDockingStaff();` | cbf13ae |
| Klassenvariable (static) | Klassenattribut | [Worker.cs:13](HarborSim/Staff/Worker.cs#L13) | `private static int _nextId = 1;` | 3ddf69c |
| Konstante | `MAX = 10` | [Program.cs:23](HarborSim/Program/Program.cs#L23) | `private const int MaxDockCount = 10;` | a104009 |
| while-Schleife | `while ...:` | [Harbor.cs:63](HarborSim/Simulation/Harbor/Harbor.cs#L63) | `while (_pendingTasks.Count > 0` | cbf13ae |
| foreach-Schleife | `for x in liste:` | [StaffPool.cs:44](HarborSim/Staff/StaffPool.cs#L44) | `foreach (Worker worker in _workers)` | a492597 |
| switch | `match ...:` | [Ship.cs:73](HarborSim/Ships/Ship/Ship.cs#L73) | `switch (taskType)` | cbf13ae |
| Bedingung ? a : b | `a if bed else b` | [Program.Availability.cs:53](HarborSim/Program/Program.Availability.cs#L53) | `? "verfügbar" : "nicht verfügbar"` | cbf13ae |
| aufrunden | `math.ceil` | [Ship.Staff.cs:46](HarborSim/Ships/Ship/Ship.Staff.cs#L46) | `(int)Math.Ceiling(_length / 50)` | cbf13ae |
| String-Interpolation, rechtsbündig | `f"{x:>2}"` | [Program.Availability.cs:55](HarborSim/Program/Program.Availability.cs#L55) | `{i + 1,2}` | cbf13ae |
| Datum formatieren | `strftime` | [Harbor.Output.cs:16](HarborSim/Simulation/Harbor/Harbor.Output.cs#L16) | `{_startTime:dddd, dd.MM.yyyy HH:mm}` | cbf13ae |
| DateTime + TimeSpan | `datetime + timedelta` | [Task.cs:59](HarborSim/Simulation/Task.cs#L59) | `_endTime = startTime + GetDuration();` | a158485 |
| DateTime − DateTime | `datetime - datetime` | [Harbor.Output.cs:41](HarborSim/Simulation/Harbor/Harbor.Output.cs#L41) | `TimeSpan duration = _currentTime - _startTime;` | cbf13ae |
| Konsole lesen | `input()` | [Program.Menu.cs:17](HarborSim/Program/Program.Menu.cs#L17) | `string line = Console.ReadLine();` | cbf13ae |

### UE04 · Verzweigungen, Arrays, Klassen

| Thema | Python | Fundstelle | Code | Commit |
| --- | --- | --- | --- | --- |
| Array anlegen | `[None] * n` | [Harbor.cs:38](HarborSim/Simulation/Harbor/Harbor.cs#L38) | `_dockedShips = new Ship[dockCount];` | cbf13ae |
| Array-Element prüfen (null = frei) | `is None` | [Harbor.Docks.cs:30](HarborSim/Simulation/Harbor/Harbor.Docks.cs#L30) | `if (_dockedShips[i] == null)` | cbf13ae |
| 2D-Array | Liste von Listen | [SkillMatrix.cs:19](HarborSim/Staff/SkillMatrix.cs#L19) | `private int[,] _matrix;` | 3ddf69c |
| 2D-Array Zugriff | `m[i][j]` | [SkillMatrix.cs:41](HarborSim/Staff/SkillMatrix.cs#L41) | `_matrix[(int)skillType, (int)skillLevel] += count;` | e9f3933 |
| enum | `class SkillType(Enum)` | [SkillType.cs:7](HarborSim/Staff/SkillType.cs#L7) | `public enum SkillType` | 2b62f87 |
| alle Werte eines enums | `list(SkillType)` | [StaffPool.cs:34](HarborSim/Staff/StaffPool.cs#L34) | `foreach (SkillType skillType in Enum.GetValues(typeof(SkillType)))` | a492597 |
| Zahl → enum | `SkillLevel(2)` | [Program.Parse.cs:68](HarborSim/Program/Program.Parse.cs#L68) | `(SkillLevel)level` | cbf13ae |
| Text zerlegen | `line.split(",")` | [Program.Parse.cs:44](HarborSim/Program/Program.Parse.cs#L44) | `line.Split(',')` | cbf13ae |

### UE05 · Methoden, Vererbung

| Thema | Python | Fundstelle | Code | Commit |
| --- | --- | --- | --- | --- |
| abstrakte Klasse | `class Ship(ABC)` | [Ship.cs:12](HarborSim/Ships/Ship/Ship.cs#L12) | `public abstract partial class Ship` | cbf13ae |
| abstrakte Methode | `@abstractmethod` | [Ship.cs:94](HarborSim/Ships/Ship/Ship.cs#L94) | `public abstract void Load();` | cbf13ae |
| Vererbung | `class CargoShip(Ship)` | [CargoShip.cs:8](HarborSim/Ships/CargoShip.cs#L8) | `public class CargoShip : Ship` | 3ddf69c |
| Basiskonstruktor aufrufen | `super().__init__(...)` | [CargoShip.cs:16](HarborSim/Ships/CargoShip.cs#L16) | `: base(name, length, beam, draft)` | 3ddf69c |
| protected Konstruktor | `_` als Konvention | [Ship.cs:27](HarborSim/Ships/Ship/Ship.cs#L27) | `protected Ship(string name` | cbf13ae |
| virtual | überschreibbar | [Ship.cs:70](HarborSim/Ships/Ship/Ship.cs#L70) | `public virtual TimeSpan GetDuration(TaskType taskType)` | cbf13ae |
| override | Methode überschreiben | [CargoShip.cs:53](HarborSim/Ships/CargoShip.cs#L53) | `public override TimeSpan GetDuration(TaskType taskType)` | 3ddf69c |
| Basisversion aufrufen | `super().get_loading_staff()` | [CargoShip.cs:32](HarborSim/Ships/CargoShip.cs#L32) | `SkillMatrix staff = base.GetLoadingStaff();` | a158485 |
| statische Hilfsmethode | `@staticmethod` | [Ship.Staff.cs:28](HarborSim/Ships/Ship/Ship.Staff.cs#L28) | `protected static void AddStaffWithLeader(` | cbf13ae |
| out-Parameter | Tupel zurückgeben | [StaffPool.cs:26](HarborSim/Staff/StaffPool.cs#L26) | `public bool TrySelect(SkillMatrix requirement, out List<Worker> selected)` | 3ddf69c |
| out beim Aufruf | `ok, sel = ...` | [Harbor.Start.cs:21](HarborSim/Simulation/Harbor/Harbor.Start.cs#L21) | `CanStartTask(task, out selected)` | cbf13ae |
| statische Methode | Funktion im Modul | [Program.Csv.cs:13](HarborSim/Program/Program.Csv.cs#L13) | `private static List<Ship> LoadShips(` | da99ca9 |

### UE06 · Listen, Dictionaries, Schnittstellen

| Thema | Python | Fundstelle | Code | Commit |
| --- | --- | --- | --- | --- |
| Liste | `list[Task]` | [Harbor.cs:42](HarborSim/Simulation/Harbor/Harbor.cs#L42) | `_pendingTasks = new List<Task>();` | cbf13ae |
| Element entfernen | `del liste[i]` | [Harbor.Start.cs:28](HarborSim/Simulation/Harbor/Harbor.Start.cs#L28) | `_pendingTasks.RemoveAt(index);` | cbf13ae |
| Liste kopieren | `list(alt)` | [StaffPool.cs:17](HarborSim/Staff/StaffPool.cs#L17) | `new List<Worker>(workers)` | a492597 |
| Dictionary | `dict[str, bool]` | [Program.cs:33](HarborSim/Program/Program.cs#L33) | `Dictionary<string, bool> _shipAvailable` | a104009 |
| Schlüssel vorhanden? | `name in d` | [Program.Simulation.cs:44](HarborSim/Program/Program.Simulation.cs#L44) | `available.ContainsKey(name)` | cbf13ae |
| IComparable (Klasse sortiert sich selbst) | `__lt__` | [Worker.cs:9](HarborSim/Staff/Worker.cs#L9) | `public class Worker : IComparable<Worker>` | 3ddf69c |
| CompareTo | `__lt__` | [Worker.cs:87](HarborSim/Staff/Worker.cs#L87) | `public int CompareTo(Worker other)` | 3ddf69c |
| Sort() mit IComparable | `liste.sort()` | [StaffPool.cs:30](HarborSim/Staff/StaffPool.cs#L30) | `_workers.Sort();` | a492597 |

### UE07 · Fehlerbehandlung

| Thema | Python | Fundstelle | Code | Commit |
| --- | --- | --- | --- | --- |
| try / catch | `try: ... except` | [Program.CsvFile.cs:15](HarborSim/Program/Program.CsvFile.cs#L15) | `try` | cbf13ae |
| bestimmte Exception fangen | `except ValueError` | [Program.Csv.cs:70](HarborSim/Program/Program.Csv.cs#L70) | `catch (FormatException e)` | da99ca9 |
| Datei-Fehler fangen | `except OSError` | [Program.CsvFile.cs:27](HarborSim/Program/Program.CsvFile.cs#L27) | `catch (IOException e)` | cbf13ae |
| Datei lesen | `open(p).read().splitlines()` | [Program.CsvFile.cs:17](HarborSim/Program/Program.CsvFile.cs#L17) | `File.ReadAllLines(path)` | cbf13ae |
| Exception werfen | `raise ValueError(...)` | [Ship.cs:32](HarborSim/Ships/Ship/Ship.cs#L32) | `throw new ArgumentException("Der Name` | cbf13ae |
| ungültiger Zustand | `raise RuntimeError` | [Ship.State.cs:32](HarborSim/Ships/Ship/Ship.State.cs#L32) | `throw new InvalidOperationException(` | cbf13ae |
| TryParse statt Absturz | `try: int(s)` | [Program.Menu.cs:32](HarborSim/Program/Program.Menu.cs#L32) | `int.TryParse(line.Trim(), out number)` | cbf13ae |
| Zahl kulturunabhängig lesen | `float("16.2")` | [Program.Parse.cs:91](HarborSim/Program/Program.Parse.cs#L91) | `CultureInfo.InvariantCulture, out value` | cbf13ae |
| Datum mit Format lesen | `strptime` | [Program.cs:100](HarborSim/Program/Program.cs#L100) | `DateTime.TryParseExact(args[0], "yyyy-MM-dd"` | b00b27d |
| gibt es den enum-Namen? | `in SkillType.__members__` | [Program.Parse.cs:53](HarborSim/Program/Program.Parse.cs#L53) | `Enum.IsDefined(typeof(SkillType), typeText)` | cbf13ae |

## Entstehung

Jeder Schritt ist ein eigener Branch, per Pull Request mit Merge-Commit nach `main` gebracht:

| Branch | Inhalt |
| --- | --- |
| `01-grundstruktur` | Projekt, Enums, Klassengerüst laut Klassendiagramm |
| `02-personal` | Worker, SkillMatrix, StaffPool |
| `03-schiffe` | Ship, CargoShip, PassengerShip |
| `04-simulation` | Task, Harbor mit Docks und Simulationsschleife |
| `05-programm-menue` | CSV einlesen, Hauptmenü, Verfügbarkeit, Übersicht |
| `06-fehlerbehandlung` | ungültige Eingaben, kaputte CSV-Zeilen, Validierung |
| `07-dokumentation` | README, Glossar, kommentarfreie Fassung |
