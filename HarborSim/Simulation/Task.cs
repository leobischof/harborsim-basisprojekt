// HarborSim – Task.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;

namespace HarborSim
{
    // Ein Arbeitsauftrag: verbindet einen TaskType mit einem bestimmten Schiff
    // und merkt sich Personal, Start- und Endzeit.
    // Hinweis: Diese Klasse heißt wie System.Threading.Tasks.Task. Weil wir dieses
    // Namespace nicht mit "using" einbinden, ist hier immer unser HarborSim.Task gemeint.
    public class Task
    {
        private TaskType _type;
        private Ship _ship;
        private List<Worker> _workers;
        private DateTime _startTime;
        private DateTime _endTime;


        public Task(TaskType type, Ship ship)
        {
            _type = type;
            _ship = ship;
            _workers = new List<Worker>();
        }


        public TaskType GetTaskType()
        {
            return _type;
        }


        public Ship GetShip()
        {
            return _ship;
        }


        public DateTime GetEndTime()
        {
            return _endTime;
        }


        // Die Dauer kennt das Schiff, nicht der Task.
        public TimeSpan GetDuration()
        {
            return _ship.GetDuration(_type);
        }


        // Start laut Flowchart "Task-Lebenszyklus".
        public void StartTask(List<Worker> workers, DateTime startTime)
        {
            _workers = workers;
            _startTime = startTime;
            // DateTime + TimeSpan = neuer Zeitpunkt (Python: datetime + timedelta)
            _endTime = startTime + GetDuration();

            // Schiff wird beschäftigt (und beim Docking angedockt)
            _ship.StartTask(_type);

            // Erst jetzt werden die Mitarbeiter beschäftigt
            foreach (Worker worker in _workers)
            {
                worker.StartTask();
            }
        }


        // Abschluss laut Flowchart "Task-Lebenszyklus".
        // Das Freigeben des Docks erledigt vorher der Hafen.
        public void EndTask()
        {
            if (_type == TaskType.Loading)
            {
                _ship.Load();
            }
            else if (_type == TaskType.Undocking)
            {
                _ship.Undock();
            }

            foreach (Worker worker in _workers)
            {
                worker.EndTask();
            }

            _ship.EndTask();
        }


        // Beispiel: "Loading   | Baltic Venture | 06:30-07:12 | Elias, Freya"
        // {_type,-9} = linksbündig auf 9 Zeichen auffüllen (Python: f"{type:<9}")
        public string GetDescription()
        {
            string description = $"{_type,-9} | {_ship.GetName()}";

            // Noch nicht gestartet -> keine Zeiten und kein Personal
            if (_workers.Count == 0)
            {
                return description;
            }

            string names = "";
            foreach (Worker worker in _workers)
            {
                if (names != "")
                {
                    names += ", ";
                }

                names += worker.GetName();
            }

            return $"{description} | {_startTime:HH:mm}-{_endTime:HH:mm} | {names}";
        }
    }
}
