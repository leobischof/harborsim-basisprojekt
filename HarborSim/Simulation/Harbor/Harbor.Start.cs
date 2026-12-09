using System;
using System.Collections.Generic;

namespace HarborSim
{
    public partial class Harbor
    {
        private void StartPossibleTasks()
        {
            int index = 0;
            while (index < _pendingTasks.Count)
            {
                Task task = _pendingTasks[index];
                List<Worker> selected;
                if (!CanStartTask(task, out selected))
                {
                    index++;
                    continue;
                }

                task.StartTask(selected, _currentTime);
                _pendingTasks.RemoveAt(index);
                _runningTasks.Add(task);

                if (task.GetTaskType() == TaskType.Docking)
                {
                    AddShipToDock(task.GetShip());
                }

                PrintTaskEvent("START", task);
                if (task.GetTaskType() == TaskType.Docking)
                {
                    int dockNumber = Array.IndexOf(_dockedShips, task.GetShip()) + 1;
                    Console.WriteLine($"       -> {task.GetShip().GetName()} liegt an Dock {dockNumber}");
                }
            }
        }


        private bool CanStartTask(Task task, out List<Worker> selected)
        {
            selected = null;
            Ship ship = task.GetShip();

            if (!ship.CanDoTask(task.GetTaskType()))
            {
                return false;
            }

            if (task.GetTaskType() == TaskType.Docking && !HasFreeDock())
            {
                return false;
            }

            if (task.GetTaskType() == TaskType.Undocking && HasPendingLoadingTask(ship))
            {
                return false;
            }

            SkillMatrix requirement = ship.GetDockingStaff();
            if (task.GetTaskType() == TaskType.Loading)
            {
                requirement = ship.GetLoadingStaff();
            }

            return _staffPool.TrySelect(requirement, out selected);
        }


        private bool HasPendingLoadingTask(Ship ship)
        {
            foreach (Task task in _pendingTasks)
            {
                if (task.GetShip() == ship && task.GetTaskType() == TaskType.Loading)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
