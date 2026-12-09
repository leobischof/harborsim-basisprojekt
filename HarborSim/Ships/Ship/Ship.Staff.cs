using System;

namespace HarborSim
{
    public abstract partial class Ship
    {
        public SkillMatrix GetDockingStaff()
        {
            return CalculateDockingStaff();
        }


        public virtual SkillMatrix GetLoadingStaff()
        {
            return CalculateBaseLoadingStaff();
        }


        protected static void AddStaffWithLeader(SkillMatrix staff, SkillType skillType, int count, SkillLevel leaderLevel)
        {
            if (count <= 0)
            {
                return;
            }

            staff.Add(skillType, leaderLevel, 1);
            staff.Add(skillType, SkillLevel.Beginner, count - 1);
        }


        private SkillMatrix CalculateBaseLoadingStaff()
        {
            SkillMatrix staff = new SkillMatrix();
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
    }
}
