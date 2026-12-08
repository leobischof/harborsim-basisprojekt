// HarborSim – Ship.Staff.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Teil der Klasse Ship: das benötigte Personal für An-/Ablegen und Beladen berechnen.
    // Felder und Konstruktor stehen in Ship.cs im selben Ordner.
    public abstract partial class Ship
    {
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
    }
}
