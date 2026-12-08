// HarborSim – Ship.State.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Teil der Klasse Ship: Zustand des Schiffs: angedockt und beschäftigt.
    // Felder und Konstruktor stehen in Ship.cs im selben Ordner.
    public abstract partial class Ship
    {
        // Prüft nur, ob der Task jetzt möglich wäre. Ändert NICHTS am Zustand.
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

            // Loading und Undocking gehen nur im angedockten Zustand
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


        // Start eines Tasks: beim Docking wird gleich zu Beginn angedockt.
        public void StartTask(TaskType taskType)
        {
            // Verhindert eine Doppelbelegung des Schiffs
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
