using System;
using System.Collections.Generic;

namespace HarborSim
{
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


        public TimeSpan GetDuration()
        {
            return _ship.GetDuration(_type);
        }


        public void StartTask(List<Worker> workers, DateTime startTime)
        {
            _workers = workers;
            _startTime = startTime;
            _endTime = startTime + GetDuration();

            _ship.StartTask(_type);

            foreach (Worker worker in _workers)
            {
                worker.StartTask();
            }
        }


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


        public string GetDescription()
        {
            string description = $"{_type,-9} | {_ship.GetName()}";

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
