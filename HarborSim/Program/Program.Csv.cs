// HarborSim – Program.Csv.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;
using System.IO;

namespace HarborSim
{
    // Teil der Klasse Program: ships.csv und workers.csv Zeile für Zeile einlesen.
    // Felder und Main stehen in Program.cs im selben Ordner.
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
    }
}
