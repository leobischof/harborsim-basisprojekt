// HarborSim – Harbor.Finish.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Teil der Klasse Harbor: Zeitsprung und laufende Tasks abschließen.
    // Felder und Konstruktor stehen in Harbor.cs im selben Ordner.
    public partial class Harbor
    {
        // Springt zur kleinsten Endzeit aller laufenden Tasks.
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


        // Schließt alle Tasks ab, deren Endzeit genau jetzt ist (Flowchart "Task-Lebenszyklus").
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

                // Beim Undocking gibt zuerst der Hafen das Dock frei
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
