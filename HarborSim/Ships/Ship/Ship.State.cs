using System;

namespace HarborSim
{
    public abstract partial class Ship
    {
        public bool CanDoTask(TaskType taskType)
        {
            if (_isBusy)
            {
                return false;
            }

            if (taskType == TaskType.Docking)
            {
                return !_isDocked;
            }

            return _isDocked;
        }


        public void Dock()
        {
            if (_isDocked)
            {
                throw new InvalidOperationException($"{_name} ist bereits angedockt.");
            }

            _isDocked = true;
        }


        public void Undock()
        {
            if (!_isDocked)
            {
                throw new InvalidOperationException($"{_name} ist nicht angedockt.");
            }

            _isDocked = false;
        }


        public void StartTask(TaskType taskType)
        {
            if (!CanDoTask(taskType))
            {
                throw new InvalidOperationException($"{_name} kann {taskType} jetzt nicht durchführen.");
            }

            if (taskType == TaskType.Docking)
            {
                Dock();
            }

            _isBusy = true;
        }


        public void EndTask()
        {
            _isBusy = false;
        }
    }
}
