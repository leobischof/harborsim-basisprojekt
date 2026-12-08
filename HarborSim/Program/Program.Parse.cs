// HarborSim – Program.Parse.cs – Leo Bischof (12320283)
using System;
using System.Globalization;

namespace HarborSim
{
    // Teil der Klasse Program: aus einer CSV-Zeile ein Schiff oder einen Mitarbeiter machen.
    // Felder und Main stehen in Program.cs im selben Ordner.
    internal partial class Program
    {
        // Macht aus einer CSV-Zeile das passende Schiffsobjekt.
        private static Ship ParseShip(string line)
        {
            // Split teilt am Komma (Python: line.split(","))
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
            // Val1: Container bzw. Passagiere. Weitere Spalten (Val2, ...) werden ignoriert.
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


        // Macht aus einer CSV-Zeile einen Worker.
        private static Worker ParseWorker(string line)
        {
            string[] parts = line.Split(',');
            if (parts.Length < 3)
            {
                throw new FormatException("zu wenige Spalten (erwartet: Name,SkillType,SkillLevel)");
            }

            string name = parts[0].Trim();
            string typeText = parts[1].Trim();
            // IsDefined prüft, ob es diesen Namen im enum gibt (Python: name in SkillType.__members__)
            if (!Enum.IsDefined(typeof(SkillType), typeText))
            {
                throw new FormatException($"unbekannter Skilltyp \"{typeText}\"");
            }

            // Text -> enum-Wert, z. B. "DockWorker" -> SkillType.DockWorker
            SkillType skillType = (SkillType)Enum.Parse(typeof(SkillType), typeText);

            int level = ParseInt(parts[2], "SkillLevel");
            if (!Enum.IsDefined(typeof(SkillLevel), level))
            {
                throw new FormatException($"unbekanntes Level {level} (erlaubt: 0, 1, 2)");
            }

            // Zahl -> enum-Wert, z. B. 2 -> SkillLevel.Expert
            SkillLevel skillLevel = (SkillLevel)level;

            return new Worker(name, skillType, skillLevel);
        }


        // Kommazahl mit Punkt als Dezimaltrennzeichen, egal welche Spracheinstellung (InvariantCulture).
        // TryParse wirft keine Exception, sondern liefert false (Python: try: float(text) except ValueError).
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
