// HarborSim – Ship.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Basisklasse aller Schiffe.
    // abstract = von Ship selbst gibt es keine Objekte, nur von CargoShip und PassengerShip
    // (Python: class Ship(ABC)).
    public abstract class Ship
    {
        // Zähler für eindeutige IDs, gemeinsam für alle Schiffe (Klassenvariable)
        private static int _nextId = 1;

        private int _id;
        private string _name;
        private double _length;
        private double _beam;
        private double _draft;
        private bool _isBusy;
        private bool _isDocked;


        // protected = nur diese Klasse und abgeleitete Klassen dürfen den Konstruktor aufrufen
        protected Ship(string name, double length, double beam, double draft)
        {
            // Erst prüfen, dann zuweisen. throw beendet den Konstruktor sofort, das Objekt entsteht nicht.
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Der Name eines Schiffs darf nicht leer sein.");
            }

            if (length <= 0 || beam <= 0 || draft <= 0)
            {
                throw new ArgumentException($"{name}: Länge, Breite und Tiefgang müssen größer als 0 sein.");
            }

            _id = _nextId;
            _nextId++;
            _name = name;
            _length = length;
            _beam = beam;
            _draft = draft;
            _isBusy = false;
            _isDocked = false;
        }


        public string GetName()
        {
            return _name;
        }


        public double GetLength()
        {
            return _length;
        }


        public bool GetIsDocked()
        {
            return _isDocked;
        }


        // Wird bei jedem Aufruf neu berechnet, es gibt kein eigenes Feld dafür.
        public SkillMatrix GetDockingStaff()
        {
            return CalculateDockingStaff();
        }


        // virtual = abgeleitete Klassen dürfen das mit "override" ersetzen.
        // CargoShip und PassengerShip holen sich hier den Basisbedarf und ergänzen eigenes Personal.
        public virtual SkillMatrix GetLoadingStaff()
        {
            return CalculateBaseLoadingStaff();
        }


        // Hilfsmethode für alle Regeln der Form "je X einer, ab Y einer qualifiziert,
        // ab Z einer Experte": einer bekommt leaderLevel, alle anderen Beginner.
        // static = braucht kein Objekt, arbeitet nur mit den Parametern.
        protected static void AddStaffWithLeader(SkillMatrix staff, SkillType skillType, int count, SkillLevel leaderLevel)
        {
            if (count <= 0)
            {
                return;
            }

            staff.Add(skillType, leaderLevel, 1);
            staff.Add(skillType, SkillLevel.Beginner, count - 1);
        }


        // Beladen: je angefangene 50 m ein Hafenarbeiter,
        // über 75 m einer davon qualifiziert, über 150 m einer davon Experte.
        private SkillMatrix CalculateBaseLoadingStaff()
        {
            SkillMatrix staff = new SkillMatrix();
            // Math.Ceiling rundet auf (Python: math.ceil), (int) macht daraus eine ganze Zahl
            int count = (int)Math.Ceiling(_length / 50);

            SkillLevel leaderLevel = SkillLevel.Beginner;
            if (_length > 150)
            {
                leaderLevel = SkillLevel.Expert;
            }
            else if (_length > 75)
            {
                leaderLevel = SkillLevel.Qualified;
            }

            AddStaffWithLeader(staff, SkillType.DockWorker, count, leaderLevel);
            return staff;
        }


        // An- und Ablegen: immer drei Hafenarbeiter beliebigen Levels,
        // über 100 m ein qualifizierter Lotse, über 200 m stattdessen ein Experten-Lotse.
        private SkillMatrix CalculateDockingStaff()
        {
            SkillMatrix staff = new SkillMatrix();
            staff.Add(SkillType.DockWorker, SkillLevel.Beginner, 3);

            if (_length > 200)
            {
                staff.Add(SkillType.Pilot, SkillLevel.Expert, 1);
            }
            else if (_length > 100)
            {
                staff.Add(SkillType.Pilot, SkillLevel.Qualified, 1);
            }

            return staff;
        }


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


        // Standardzeiten der Basisklasse. Abgeleitete Klassen überschreiben Loading.
        public virtual TimeSpan GetDuration(TaskType taskType)
        {
            // klassisches switch (Python: match taskType:)
            switch (taskType)
            {
                case TaskType.Docking:
                    return TimeSpan.FromMinutes(30);
                case TaskType.Loading:
                    return TimeSpan.FromMinutes(60);
                case TaskType.Undocking:
                    return TimeSpan.FromMinutes(20);
                default:
                    throw new ArgumentException($"Unbekannter Tasktyp: {taskType}");
            }
        }


        public virtual string GetDescription()
        {
            return $"#{_id} {_name}, {_length} m lang, {_beam} m breit, {_draft} m Tiefgang";
        }


        // abstract = keine Umsetzung hier, jede abgeleitete Klasse MUSS Load schreiben
        public abstract void Load();
    }
}
