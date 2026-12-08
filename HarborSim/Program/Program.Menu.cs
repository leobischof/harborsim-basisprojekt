// HarborSim – Program.Menu.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Teil der Klasse Program: Hauptmenü-Hilfen: Zahl einlesen, Untermenü Verfügbarkeit und Anzahl der Docks.
    // Felder und Main stehen in Program.cs im selben Ordner.
    internal partial class Program
    {
        // Fragt so lange nach, bis eine ganze Zahl von min bis max eingegeben wird.
        // Keine Eingabe mehr (null) -> EndOfInput, damit das Programm sauber endet.
        private static int ReadNumber(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string line = Console.ReadLine();
                if (line == null)
                {
                    Console.WriteLine();
                    return EndOfInput;
                }

                // Kommt die Eingabe aus einer Datei (Tests), sieht man sie sonst nicht in der Ausgabe
                if (Console.IsInputRedirected)
                {
                    Console.WriteLine(line);
                }

                // TryParse statt Parse: bei "abc" kein Absturz, sondern false
                int number;
                if (int.TryParse(line.Trim(), out number) && number >= min && number <= max)
                {
                    return number;
                }

                Console.WriteLine($"Ungültige Eingabe, bitte eine Zahl von {min} bis {max} eingeben.");
            }
        }


        // Untermenü: Mitarbeiter, Schiffe oder Docks ändern.
        private static void ChangeAvailability()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Verfügbarkeit ändern ===");
                Console.WriteLine("1  Mitarbeiter");
                Console.WriteLine("2  Schiffe");
                Console.WriteLine($"3  Docks (aktuell {_dockCount})");
                Console.WriteLine("0  Zurück");

                switch (ReadNumber("Auswahl: ", 0, 3))
                {
                    case 1:
                        ToggleWorkers();
                        break;
                    case 2:
                        ToggleShips();
                        break;
                    case 3:
                        ChangeDockCount();
                        break;
                    case 0:
                    case EndOfInput:
                        return;
                }
            }
        }


        private static void ChangeDockCount()
        {
            int count = ReadNumber($"Anzahl der Docks (1-{MaxDockCount}): ", 1, MaxDockCount);
            if (count == EndOfInput)
            {
                return;
            }

            _dockCount = count;
        }
    }
}
