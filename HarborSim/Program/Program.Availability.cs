using System;
using System.Collections.Generic;

namespace HarborSim
{
    internal partial class Program
    {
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


        private static void ToggleAvailability(string title, List<string> names, List<string> labels,
            Dictionary<string, bool> available)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"=== {title} ===");
                for (int i = 0; i < names.Count; i++)
                {
                    string status = available[names[i]] ? "verfügbar" : "nicht verfügbar";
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
