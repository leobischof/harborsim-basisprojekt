using System;

namespace HarborSim
{
    public partial class Harbor
    {
        private void MakeTimeJump()
        {
            DateTime nextTime = _runningTasks[0].GetEndTime();
            foreach (Task task in _runningTasks)
            {
                if (task.GetEndTime() < nextTime)
                {
                    nextTime = task.GetEndTime();
                }
            }

            _currentTime = nextTime;
        }


        private void CompleteFinishedTasks()
        {
            int index = 0;
            while (index < _runningTasks.Count)
            {
                Task task = _runningTasks[index];
                if (task.GetEndTime() != _currentTime)
                {
                    index++;
                    continue;
                }

                PrintTaskEvent("ENDE", task);

                if (task.GetTaskType() == TaskType.Undocking)
                {
                    RemoveShipFromDock(task.GetShip());
                }

                task.EndTask();
                _runningTasks.RemoveAt(index);
                _finishedTasks.Add(task);
            }
        }
    }
}
