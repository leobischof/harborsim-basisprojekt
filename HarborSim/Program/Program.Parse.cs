using System;
using System.Globalization;

namespace HarborSim
{
    internal partial class Program
    {
        private static Ship ParseShip(string line)
        {
            string[] parts = line.Split(',');
            if (parts.Length < 6)
            {
                throw new FormatException("zu wenige Spalten (erwartet: Name,Type,Length,Beam,Draft,Val1)");
            }

            string name = parts[0].Trim();
            string type = parts[1].Trim();
            double length = ParseDouble(parts[2], "Length");
            double beam = ParseDouble(parts[3], "Beam");
            double draft = ParseDouble(parts[4], "Draft");
            int val1 = ParseInt(parts[5], "Val1");

            switch (type)
            {
                case "Cargo":
                    return new CargoShip(name, length, beam, draft, val1);
                case "Passenger":
                    return new PassengerShip(name, length, beam, draft, val1);
                default:
                    throw new FormatException($"unbekannter Schiffstyp \"{type}\"");
            }
        }


        private static Worker ParseWorker(string line)
        {
            string[] parts = line.Split(',');
            if (parts.Length < 3)
            {
                throw new FormatException("zu wenige Spalten (erwartet: Name,SkillType,SkillLevel)");
            }

            string name = parts[0].Trim();
            string typeText = parts[1].Trim();
            if (!Enum.IsDefined(typeof(SkillType), typeText))
            {
                throw new FormatException($"unbekannter Skilltyp \"{typeText}\"");
            }

            SkillType skillType = (SkillType)Enum.Parse(typeof(SkillType), typeText);

            int level = ParseInt(parts[2], "SkillLevel");
            if (!Enum.IsDefined(typeof(SkillLevel), level))
            {
                throw new FormatException($"unbekanntes Level {level} (erlaubt: 0, 1, 2)");
            }

            SkillLevel skillLevel = (SkillLevel)level;

            return new Worker(name, skillType, skillLevel);
        }


        private static double ParseDouble(string text, string column)
        {
            double value;
            if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                throw new FormatException($"{column} \"{text.Trim()}\" ist keine Zahl");
            }

            return value;
        }


        private static int ParseInt(string text, string column)
        {
            int value;
            if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                throw new FormatException($"{column} \"{text.Trim()}\" ist keine ganze Zahl");
            }

            return value;
        }
    }
}
