// HarborSim – Harbor.Output.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Teil der Klasse Harbor: Übersicht, Task-Zeilen und Zusammenfassung ausgeben.
    // Felder und Konstruktor stehen in Harbor.cs im selben Ordner.
    public partial class Harbor
    {
        // Übersicht vor dem Start: Startzeit, Docks, Schiffe und Mitarbeiter.
        public void PrintOverview()
        {
            Console.WriteLine();
            Console.WriteLine("=== Übersicht ===");
            // dddd = Wochentag ausgeschrieben, z. B. "Montag"
            Console.WriteLine($"Start: {_startTime:dddd, dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Docks: {_dockedShips.Length}");
            Console.WriteLine("Schiffe:");
            foreach (Ship ship in _ships)
            {
                Console.WriteLine("  " + ship.GetDescription());
            }

            Console.WriteLine("Mitarbeiter:");
            // GetDescription endet schon mit einem Zeilenumbruch -> Write statt WriteLine
            Console.Write(_staffPool.GetDescription());
        }


        // Eine Zeile pro Start oder Ende, z. B. "06:30  START  Loading   | Baltic Venture | ..."
        private void PrintTaskEvent(string action, Task task)
        {
            Console.WriteLine($"{_currentTime:HH:mm}  {action,-5}  {task.GetDescription()}");
        }


        // Ergebnis nach dem Ende der Simulation.
        private void PrintSummary()
        {
            // DateTime - DateTime = TimeSpan (Python: datetime - datetime = timedelta)
            TimeSpan duration = _currentTime - _startTime;
            int taskCount = _finishedTasks.Count + _pendingTasks.Count;

            Console.WriteLine();
            Console.WriteLine("=== Zusammenfassung ===");
            Console.WriteLine($"Ende der Simulation: {_currentTime:dddd, dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Dauer: {(int)duration.TotalHours} h {duration.Minutes} min");
            Console.WriteLine($"Abgeschlossene Tasks: {_finishedTasks.Count} von {taskCount}");

            if (_pendingTasks.Count == 0)
            {
                Console.WriteLine("Alle Tasks wurden durchgeführt.");
                return;
            }

            // Die Liste selbst wurde schon bei der Blockierung ausgegeben (siehe Run)
            Console.WriteLine($"Nicht durchgeführte Tasks: {_pendingTasks.Count} (Liste siehe oben)");
            foreach (Ship dockedShip in _dockedShips)
            {
                if (dockedShip != null)
                {
                    Console.WriteLine($"Noch angedockt: {dockedShip.GetName()}");
                }
            }
        }
    }
}
