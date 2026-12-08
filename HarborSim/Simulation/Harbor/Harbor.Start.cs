// HarborSim – Harbor.Start.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;

namespace HarborSim
{
    // Teil der Klasse Harbor: offene Tasks prüfen und starten.
    // Felder und Konstruktor stehen in Harbor.cs im selben Ordner.
    public partial class Harbor
    {
        // Prüft alle offenen Tasks der Reihe nach und startet jeden, der jetzt möglich ist.
        private void StartPossibleTasks()
        {
            // while statt foreach, weil wir während des Durchlaufs aus der Liste löschen.
            // Nach RemoveAt rutscht der nächste Task auf denselben Index nach -> index bleibt.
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

                // Laut Flussdiagramm wird der Dockplatz belegt, bevor der Start ausgegeben wird
                if (task.GetTaskType() == TaskType.Docking)
                {
                    AddShipToDock(task.GetShip());
                }

                PrintTaskEvent("START", task);
                if (task.GetTaskType() == TaskType.Docking)
                {
                    // IndexOf liefert die Position im Array (ab 0), Docks zählen wir ab 1
                    int dockNumber = Array.IndexOf(_dockedShips, task.GetShip()) + 1;
                    Console.WriteLine($"       -> {task.GetShip().GetName()} liegt an Dock {dockNumber}");
                }
            }
        }


        // Alle Bedingungen für den Start eines Tasks. Bei true steht das Personal in "selected".
        // Guard Clauses: jede Bedingung, die nicht passt, beendet die Methode sofort.
        private bool CanStartTask(Task task, out List<Worker> selected)
        {
            // out-Parameter muss vor jedem return einen Wert haben
            selected = null;
            Ship ship = task.GetShip();

            // Schiff frei und Dockzustand passt?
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

            // Loading braucht LoadingStaff, Docking und Undocking brauchen DockingStaff
            SkillMatrix requirement = ship.GetDockingStaff();
            if (task.GetTaskType() == TaskType.Loading)
            {
                requirement = ship.GetLoadingStaff();
            }

            return _staffPool.TrySelect(requirement, out selected);
        }


        // Muss dieses Schiff noch beladen werden? Dann darf es nicht ablegen.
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
