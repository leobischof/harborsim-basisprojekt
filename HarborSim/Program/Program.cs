// HarborSim – Program.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HarborSim
{
    // Einstiegspunkt der Anwendung (Python: if __name__ == "__main__":)
    // Program liest die CSV-Dateien ein, zeigt das Menü, verwaltet die Verfügbarkeit
    // und startet die Simulation (so steht es im Klassendiagramm).
    // partial = die Klasse ist auf mehrere Dateien im Ordner Program verteilt,
    // der Compiler setzt sie wieder zu einer Klasse zusammen.
    // Hier stehen die Felder, Main und die Startzeit.
    internal partial class Program
    {
        // Die CSV-Dateien werden beim Build neben die .exe kopiert (siehe HarborSim.csproj)
        private static readonly string ShipsPath = Path.Combine(AppContext.BaseDirectory, "Data", "ships.csv");
        private static readonly string WorkersPath = Path.Combine(AppContext.BaseDirectory, "Data", "workers.csv");

        private const int DefaultDockCount = 3;
        private const int MaxDockCount = 10;
        // Rückgabewert von ReadNumber, wenn keine Eingabe mehr kommt (Datei zu Ende, Strg+Z)
        private const int EndOfInput = -1;

        // Einstellungen aus dem Menü. "static", weil Program nie als Objekt erzeugt wird.
        // Die Listen dienen nur der Anzeige im Menü (Nummer -> Name).
        private static List<Ship> _menuShips;
        private static List<Worker> _menuWorkers;

        // Verfügbarkeit: Name -> verfügbar (Python: dict[str, bool])
        private static Dictionary<string, bool> _shipAvailable = new Dictionary<string, bool>();
        private static Dictionary<string, bool> _workerAvailable = new Dictionary<string, bool>();
        private static int _dockCount = DefaultDockCount;
        private static DateTime _startTime;


        static void Main(string[] args)
        {
            // Umlaute richtig ausgeben und Datum/Zahlen immer im österreichischen Format
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("de-AT");

            _startTime = GetStartTime(args);
            _menuShips = LoadShips(ShipsPath);
            _menuWorkers = LoadWorkers(WorkersPath);

            // Am Anfang sind alle verfügbar
            foreach (Ship ship in _menuShips)
            {
                _shipAvailable[ship.GetName()] = true;
            }

            foreach (Worker worker in _menuWorkers)
            {
                _workerAvailable[worker.GetName()] = true;
            }

            Console.WriteLine("HarborSim – Hafensimulation");
            Console.WriteLine($"{_menuShips.Count} Schiffe und {_menuWorkers.Count} Mitarbeiter eingelesen.");

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Hauptmenü ===");
                Console.WriteLine("1  Verfügbarkeit ändern");
                Console.WriteLine("2  Simulation starten");
                Console.WriteLine("0  Beenden");

                // ReadNumber liefert nur 0, 1, 2 oder EndOfInput -> kein default nötig
                switch (ReadNumber("Auswahl: ", 0, 2))
                {
                    case 1:
                        ChangeAvailability();
                        break;
                    case 2:
                        RunSimulation();
                        break;
                    case 0:
                    case EndOfInput:
                        running = false;
                        break;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Programm beendet.");
        }


        // Startzeit: Datum aus dem Argument (yyyy-MM-dd) oder folgender Werktag, jeweils 06:00.
        // Das Argument macht die Tests reproduzierbar.
        private static DateTime GetStartTime(string[] args)
        {
            DateTime date;
            if (args.Length > 0)
            {
                if (DateTime.TryParseExact(args[0], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out date))
                {
                    return date.AddHours(6);
                }

                Console.WriteLine($"Ungültiges Startdatum \"{args[0]}\" (Format yyyy-MM-dd), nehme den folgenden Werktag.");
            }

            // Laut Angabe immer ab dem folgenden Tag; fällt der auf ein Wochenende, weiter bis Montag
            DateTime start = DateTime.Today.AddDays(1).AddHours(6);
            while (start.DayOfWeek == DayOfWeek.Saturday || start.DayOfWeek == DayOfWeek.Sunday)
            {
                start = start.AddDays(1);
            }

            return start;
        }
    }
}
