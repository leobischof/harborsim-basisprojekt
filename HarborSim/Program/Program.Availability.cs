// HarborSim – Program.Availability.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;

namespace HarborSim
{
    // Teil der Klasse Program: Mitarbeiter und Schiffe an- und abwesend schalten.
    // Felder und Main stehen in Program.cs im selben Ordner.
    internal partial class Program
    {
        // Mitarbeiter an- und abwesend schalten.
        private static void ToggleWorkers()
        {
            List<string> names = new List<string>();
            List<string> labels = new List<string>();
            foreach (Worker worker in _menuWorkers)
            {
                names.Add(worker.GetName());
                labels.Add($"{worker.GetName()} ({worker.GetSkillType()}, {worker.GetSkillLevel()})");
            }

            ToggleAvailability("Mitarbeiter", names, labels, _workerAvailable);
        }


        // Schiffe ein- und ausplanen.
        private static void ToggleShips()
        {
            List<string> names = new List<string>();
            List<string> labels = new List<string>();
            foreach (Ship ship in _menuShips)
            {
                names.Add(ship.GetName());
                labels.Add($"{ship.GetName()} ({ship.GetLength()} m)");
            }

            ToggleAvailability("Schiffe", names, labels, _shipAvailable);
        }


        // Gemeinsame Liste für Mitarbeiter und Schiffe: nummeriert anzeigen,
        // über die Nummer umschalten, 0 = zurück.
        private static void ToggleAvailability(string title, List<string> names, List<string> labels,
            Dictionary<string, bool> available)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"=== {title} ===");
                for (int i = 0; i < names.Count; i++)
                {
                    // Bedingung ? wennJa : wennNein (Python: "a" if bedingung else "b")
                    string status = available[names[i]] ? "verfügbar" : "nicht verfügbar";
                    // {i + 1,2} = rechtsbündig auf 2 Zeichen (Python: f"{i + 1:>2}")
                    Console.WriteLine($"{i + 1,2}  {labels[i]} – {status}");
                }

                int number = ReadNumber("Nummer zum Umschalten (0 = zurück): ", 0, names.Count);
                if (number == 0 || number == EndOfInput)
                {
                    return;
                }

                string name = names[number - 1];
                available[name] = !available[name];
            }
        }
    }
}
