// HarborSim – Harbor.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;

namespace HarborSim
{
    // Der Hafen: zentrale Ablaufsteuerung der Simulation.
    // Verwaltet Docks, Personal, Schiffe, Tasklisten und die Simulationszeit.
    // partial = die Klasse ist auf mehrere Dateien im Ordner Harbor verteilt,
    // der Compiler setzt sie wieder zu einer Klasse zusammen.
    // Hier stehen die Felder, der Konstruktor und die Simulationsschleife Run.
    public partial class Harbor
    {
        private DateTime _currentTime;
        // Startzeit merken, um am Ende die Gesamtdauer auszurechnen
        private DateTime _startTime;

        // Docks als Array: ein Platz pro Dock, null = Dock frei, sonst das angedockte Schiff.
        // Array statt Liste, weil die Anzahl der Docks fix ist (Python: [None] * dock_count)
        private Ship[] _dockedShips;

        private List<Task> _pendingTasks;   // offen, noch nicht gestartet
        private List<Task> _runningTasks;   // laufen gerade
        private List<Task> _finishedTasks;  // abgeschlossen
        private List<Ship> _ships;

        private StaffPool _staffPool;


        public Harbor(List<Ship> ships, List<Worker> workers, int dockCount, DateTime startTime)
        {
            if (dockCount < 1)
            {
                throw new ArgumentException("Ein Hafen braucht mindestens ein Dock.");
            }

            _ships = ships;
            _dockedShips = new Ship[dockCount];
            _staffPool = new StaffPool(workers);
            _currentTime = startTime;
            _startTime = startTime;
            _pendingTasks = new List<Task>();
            _runningTasks = new List<Task>();
            _finishedTasks = new List<Task>();

            // Für jedes Schiff drei Tasks in fester Reihenfolge
            foreach (Ship ship in _ships)
            {
                _pendingTasks.Add(new Task(TaskType.Docking, ship));
                _pendingTasks.Add(new Task(TaskType.Loading, ship));
                _pendingTasks.Add(new Task(TaskType.Undocking, ship));
            }
        }


        // Simulationsschleife laut Flowchart "Discrete Event Simulation".
        // Die Zeit läuft nicht Minute für Minute, sondern springt von Endzeit zu Endzeit.
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("=== Simulation ===");

            while (_pendingTasks.Count > 0 || _runningTasks.Count > 0)
            {
                StartPossibleTasks();

                // Blockiert: offene Tasks, aber nichts läuft und nichts konnte starten
                if (_runningTasks.Count == 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Simulation blockiert: Keiner der offenen Tasks kann gestartet werden.");
                    Console.WriteLine("Nicht durchführbare Tasks:");
                    foreach (Task task in _pendingTasks)
                    {
                        Console.WriteLine("  " + task.GetDescription());
                    }

                    break;
                }

                MakeTimeJump();
                CompleteFinishedTasks();
            }

            PrintSummary();
        }
    }
}
