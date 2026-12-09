using System;

namespace HarborSim
{
    public abstract partial class Ship
    {
        private static int _nextId = 1;

        private int _id;
        private string _name;
        private double _length;
        private double _beam;
        private double _draft;
        private bool _isBusy;
        private bool _isDocked;


        protected Ship(string name, double length, double beam, double draft)
        {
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


        public virtual TimeSpan GetDuration(TaskType taskType)
        {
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


        public abstract void Load();
    }
}
