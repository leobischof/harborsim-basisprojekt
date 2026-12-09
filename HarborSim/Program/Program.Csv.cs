using System;
using System.Collections.Generic;
using System.IO;

namespace HarborSim
{
    internal partial class Program
    {
        private static List<Ship> LoadShips(string path)
        {
            List<Ship> ships = new List<Ship>();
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


        private static void CheckUniqueName(string line, List<string> names)
        {
            string name = line.Split(',')[0].Trim();
            if (names.Contains(name))
            {
                throw new FormatException($"Name \"{name}\" kommt doppelt vor");
            }
        }


        private static void PrintSkippedLine(string path, int index, string reason)
        {
            Console.WriteLine($"Zeile {index + 1} in {Path.GetFileName(path)} übersprungen: {reason}");
        }
    }
}
