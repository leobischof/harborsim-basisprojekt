using System;

namespace HarborSim
{
    public partial class Harbor
    {
        public void PrintOverview()
        {
            Console.WriteLine();
            Console.WriteLine("=== Übersicht ===");
            Console.WriteLine($"Start: {_startTime:dddd, dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Docks: {_dockedShips.Length}");
            Console.WriteLine("Schiffe:");
            foreach (Ship ship in _ships)
            {
                Console.WriteLine("  " + ship.GetDescription());
            }

            Console.WriteLine("Mitarbeiter:");
            Console.Write(_staffPool.GetDescription());
        }


        private void PrintTaskEvent(string action, Task task)
        {
            Console.WriteLine($"{_currentTime:HH:mm}  {action,-5}  {task.GetDescription()}");
        }


        private void PrintSummary()
        {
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
