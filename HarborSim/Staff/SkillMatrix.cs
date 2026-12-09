using System;

namespace HarborSim
{
    public class SkillMatrix
    {
        private int[,] _matrix;


        public SkillMatrix()
        {
            int typeCount = Enum.GetValues(typeof(SkillType)).Length;
            int levelCount = Enum.GetValues(typeof(SkillLevel)).Length;
            _matrix = new int[typeCount, levelCount];
        }


        public void Add(SkillType skillType, SkillLevel skillLevel, int count)
        {
            if (count < 0)
            {
                throw new ArgumentException("Die Anzahl darf nicht negativ sein.");
            }

            _matrix[(int)skillType, (int)skillLevel] += count;
        }


        public int GetCount(SkillType skillType, SkillLevel skillLevel)
        {
            return _matrix[(int)skillType, (int)skillLevel];
        }
    }
}
