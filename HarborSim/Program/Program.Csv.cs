// HarborSim – Program.Csv.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace HarborSim
{
    // Zweiter Teil der Klasse Program: Einlesen von ships.csv und workers.csv.
    // Felder, Main und Menü stehen in Program.cs im selben Ordner.
    internal partial class Program
    {
        // Liest ships.csv: Name,Type,Length,Beam,Draft,Val1[,Val2,...]
        private static List<Ship> LoadShips(string path)
        {
            List<Ship> ships = new List<Ship>();
            // Schon eingelesene Namen: die Verfügbarkeit im Menü hängt am Namen, er muss eindeutig sein
            List<string> names = new List<string>();
            string[] lines = ReadLines(path);

            for (int i = FirstDataLine(lines, path); i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                // try/catch (Python: try/except): eine kaputte Zeile soll nicht alles abbrechen
                try
                {
                    CheckUniqueName(lines[i], names);
                    Ship ship = ParseShip(lines[i]);
                    ships.Add(ship);
                    names.Add(ship.GetName());
                }
                catch (FormatException e)
                {
                    PrintSkippedLine(path, i, e.Message);
                }
                catch (ArgumentException e)
                {
                    PrintSkippedLine(path, i, e.Message);
                }
            }

            return ships;
        }


        // Liest workers.csv: Name,SkillType,SkillLevel
        private static List<Worker> LoadWorkers(string path)
        {
            List<Worker> workers = new List<Worker>();
            List<string> names = new List<string>();
            string[] lines = ReadLines(path);

            for (int i = FirstDataLine(lines, path); i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                try
                {
                    CheckUniqueName(lines[i], names);
                    Worker worker = ParseWorker(lines[i]);
                    workers.Add(worker);
                    names.Add(worker.GetName());
                }
                catch (FormatException e)
                {
                    PrintSkippedLine(path, i, e.Message);
                }
                catch (ArgumentException e)
                {
                    PrintSkippedLine(path, i, e.Message);
                }
            }

            return workers;
        }


        // Alle Zeilen auf einmal lesen (Python: open(path).read().splitlines()).
        // Fehlt die Datei oder ist sie nicht lesbar -> Meldung und leeres Array.
        private static string[] ReadLines(string path)
        {
            try
            {
                return File.ReadAllLines(path);
            }

            // Der speziellere Fall zuerst: catch-Blöcke werden von oben nach unten geprüft
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Fehler: {Path.GetFileName(path)} wurde nicht gefunden.");
            }

            // IOException deckt auch DirectoryNotFoundException und gesperrte Dateien ab
            catch (IOException e)
            {
                Console.WriteLine($"Fehler: {Path.GetFileName(path)} konnte nicht gelesen werden ({e.Message})");
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Fehler: {Path.GetFileName(path)} konnte nicht gelesen werden ({e.Message})");
            }

            return new string[0];
        }


        // Beide Dateien beginnen mit einer Kopfzeile, deren erste Spalte "Name" heißt.
        // Fehlt sie, ist schon Zeile 1 ein Datensatz und darf nicht übersprungen werden.
        private static int FirstDataLine(string[] lines, string path)
        {
            if (lines.Length == 0)
            {
                return 0;
            }

            if (lines[0].Split(',')[0].Trim() == "Name")
            {
                return 1;
            }

            Console.WriteLine($"Hinweis: {Path.GetFileName(path)} hat keine Kopfzeile, Zeile 1 wird als Daten gelesen.");
            return 0;
        }


        // Wirft, wenn der Name (erste Spalte) schon eingelesen wurde.
        // Geprüft wird vor dem Erzeugen des Objekts, damit kein doppeltes Objekt eine ID verbraucht.
        private static void CheckUniqueName(string line, List<string> names)
        {
            string name = line.Split(',')[0].Trim();
            if (names.Contains(name))
            {
                throw new FormatException($"Name \"{name}\" kommt doppelt vor");
            }
        }


        // Zeilennummer wie im Editor: Index 0 ist Zeile 1
        private static void PrintSkippedLine(string path, int index, string reason)
        {
            Console.WriteLine($"Zeile {index + 1} in {Path.GetFileName(path)} übersprungen: {reason}");
        }


        // Macht aus einer CSV-Zeile das passende Schiffsobjekt.
        private static Ship ParseShip(string line)
        {
            // Split teilt am Komma (Python: line.split(","))
            string[] parts = line.Split(',');
            if (parts.Length < 6)
            {
                throw new FormatException("zu wenige Spalten (erwartet: Name,Type,Length,Beam,Draft,Val1)");
            }

            string name = parts[0].Trim();
            string type = parts[1].Trim();
            double length = ParseDouble(parts[2], "Length");
            double beam = ParseDouble(parts[3], "Beam");
            double draft = ParseDouble(parts[4], "Draft");
            // Val1: Container bzw. Passagiere. Weitere Spalten (Val2, ...) werden ignoriert.
            int val1 = ParseInt(parts[5], "Val1");

            switch (type)
            {
                case "Cargo":
                    return new CargoShip(name, length, beam, draft, val1);
                case "Passenger":
                    return new PassengerShip(name, length, beam, draft, val1);
                default:
                    throw new FormatException($"unbekannter Schiffstyp \"{type}\"");
            }
        }


        // Macht aus einer CSV-Zeile einen Worker.
        private static Worker ParseWorker(string line)
        {
            string[] parts = line.Split(',');
            if (parts.Length < 3)
            {
                throw new FormatException("zu wenige Spalten (erwartet: Name,SkillType,SkillLevel)");
            }

            string name = parts[0].Trim();
            string typeText = parts[1].Trim();
            // IsDefined prüft, ob es diesen Namen im enum gibt (Python: name in SkillType.__members__)
            if (!Enum.IsDefined(typeof(SkillType), typeText))
            {
                throw new FormatException($"unbekannter Skilltyp \"{typeText}\"");
            }

            // Text -> enum-Wert, z. B. "DockWorker" -> SkillType.DockWorker
            SkillType skillType = (SkillType)Enum.Parse(typeof(SkillType), typeText);

            int level = ParseInt(parts[2], "SkillLevel");
            if (!Enum.IsDefined(typeof(SkillLevel), level))
            {
                throw new FormatException($"unbekanntes Level {level} (erlaubt: 0, 1, 2)");
            }

            // Zahl -> enum-Wert, z. B. 2 -> SkillLevel.Expert
            SkillLevel skillLevel = (SkillLevel)level;

            return new Worker(name, skillType, skillLevel);
        }


        // Kommazahl mit Punkt als Dezimaltrennzeichen, egal welche Spracheinstellung (InvariantCulture).
        // TryParse wirft keine Exception, sondern liefert false (Python: try: float(text) except ValueError).
        private static double ParseDouble(string text, string column)
        {
            double value;
            if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                throw new FormatException($"{column} \"{text.Trim()}\" ist keine Zahl");
            }

            return value;
        }


        private static int ParseInt(string text, string column)
        {
            int value;
            if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                throw new FormatException($"{column} \"{text.Trim()}\" ist keine ganze Zahl");
            }

            return value;
        }
    }
}
