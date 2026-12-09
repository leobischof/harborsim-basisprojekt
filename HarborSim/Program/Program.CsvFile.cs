using System;
using System.IO;

namespace HarborSim
{
    internal partial class Program
    {
        private static string[] ReadLines(string path)
        {
            try
            {
                return File.ReadAllLines(path);
            }

            catch (FileNotFoundException)
            {
                Console.WriteLine($"Fehler: {Path.GetFileName(path)} wurde nicht gefunden.");
            }

            catch (IOException e)
            {
                Console.WriteLine($"Fehler: {Path.GetFileName(path)} konnte nicht gelesen werden ({e.Message})");
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Fehler: {Path.GetFileName(path)} konnte nicht gelesen werden ({e.Message})");
            }

            return new string[0];
        }


        private static int FirstDataLine(string[] lines, string path)
        {
            if (lines.Length == 0)
            {
                return 0;
            }

            if (lines[0].Split(',')[0].Trim() == "Name")
            {
                return 1;
            }

            Console.WriteLine($"Hinweis: {Path.GetFileName(path)} hat keine Kopfzeile, Zeile 1 wird als Daten gelesen.");
            return 0;
        }
    }
}
