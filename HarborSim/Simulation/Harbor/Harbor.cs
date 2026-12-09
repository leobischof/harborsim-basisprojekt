using System;
using System.Collections.Generic;

namespace HarborSim
{
    public partial class Harbor
    {
        private DateTime _currentTime;
        private DateTime _startTime;

        private Ship[] _dockedShips;

        private List<Task> _pendingTasks;
        private List<Task> _runningTasks;
        private List<Task> _finishedTasks;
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

            foreach (Ship ship in _ships)
            {
                _pendingTasks.Add(new Task(TaskType.Docking, ship));
                _pendingTasks.Add(new Task(TaskType.Loading, ship));
                _pendingTasks.Add(new Task(TaskType.Undocking, ship));
            }
        }


        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("=== Simulation ===");

            while (_pendingTasks.Count > 0 || _runningTasks.Count > 0)
            {
                StartPossibleTasks();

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
