using System;

namespace HarborSim
{
    public class Worker : IComparable<Worker>
    {
        private static int _nextId = 1;

        private int _id;
        private string _name;
        private SkillType _skillType;
        private SkillLevel _skillLevel;
        private bool _isBusy;


        public Worker(string name, SkillType skillType, SkillLevel skillLevel)
        {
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


        public void StartTask()
        {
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


        public int CompareTo(Worker other)
        {
            int result = _skillLevel.CompareTo(other._skillLevel);
            if (result == 0)
            {
                result = _id.CompareTo(other._id);
            }

            return result;
        }


        public string GetDescription()
        {
            return $"#{_id} {_name} ({_skillType}, {_skillLevel})";
        }
    }
}
