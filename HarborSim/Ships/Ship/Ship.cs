// HarborSim – Ship.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Basisklasse aller Schiffe.
    // abstract = von Ship selbst gibt es keine Objekte, nur von CargoShip und PassengerShip
    // (Python: class Ship(ABC)).
    // partial = die Klasse ist auf mehrere Dateien im Ordner Ship verteilt,
    // der Compiler setzt sie wieder zu einer Klasse zusammen.
    // Hier stehen die Felder, der Konstruktor, die einfachen Getter und die Dauer der Tasks.
    public abstract partial class Ship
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
