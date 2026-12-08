// HarborSim – Worker.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Ein Mitarbeiter im Hafen.
    // ": IComparable<Worker>" = Worker verspricht eine Methode CompareTo (Python: __lt__).
    // Dadurch kann List<Worker>.Sort() die Mitarbeiter ohne weitere Angaben sortieren.
    public class Worker : IComparable<Worker>
    {
        // static = gehört zur Klasse, nicht zum einzelnen Objekt (Python: Klassenvariable).
        // Jeder neue Worker holt sich die nächste freie Nummer -> eindeutige ID.
        private static int _nextId = 1;

        // private = von außen nicht sichtbar, gelesen wird über die Get-Methoden
        private int _id;
        private string _name;
        private SkillType _skillType;
        private SkillLevel _skillLevel;
        private bool _isBusy;


        // Konstruktor (Python: __init__)
        public Worker(string name, SkillType skillType, SkillLevel skillLevel)
        {
            // Zuerst prüfen, dann die ID vergeben -> ein ungültiger Worker verbraucht keine ID
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Der Name eines Mitarbeiters darf nicht leer sein.");
            }

            _id = _nextId;
            _nextId++;
            _name = name;
            _skillType = skillType;
            _skillLevel = skillLevel;
            _isBusy = false;
        }


        public string GetName()
        {
            return _name;
        }


        public SkillType GetSkillType()
        {
            return _skillType;
        }


        public SkillLevel GetSkillLevel()
        {
            return _skillLevel;
        }


        public bool GetIsBusy()
        {
            return _isBusy;
        }


        // Wird beim tatsächlichen Start eines Tasks aufgerufen.
        public void StartTask()
        {
            // Ein beschäftigter Mitarbeiter darf keinem zweiten Task zugewiesen werden.
            if (_isBusy)
            {
                throw new InvalidOperationException($"{_name} ist bereits beschäftigt.");
            }

            _isBusy = true;
        }


        public void EndTask()
        {
            _isBusy = false;
        }


        // Vergleich für Sort(): negativ = this kommt zuerst, 0 = gleich, positiv = other zuerst.
        // Sortiert wird nach SkillLevel (Beginner zuerst), bei Gleichstand nach Id,
        // damit die Reihenfolge immer gleich ist.
        public int CompareTo(Worker other)
        {
            int result = _skillLevel.CompareTo(other._skillLevel);
            if (result == 0)
            {
                result = _id.CompareTo(other._id);
            }

            return result;
        }


        // $"..." = interpolierter String (Python: f"...")
        public string GetDescription()
        {
            return $"#{_id} {_name} ({_skillType}, {_skillLevel})";
        }
    }
}
