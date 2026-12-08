// HarborSim – Program.CsvFile.cs – Leo Bischof (12320283)
using System;
using System.IO;

namespace HarborSim
{
    // Teil der Klasse Program: die CSV-Datei lesen und die Kopfzeile erkennen.
    // Felder und Main stehen in Program.cs im selben Ordner.
    internal partial class Program
    {
        // Alle Zeilen auf einmal lesen (Python: open(path).read().splitlines()).
        // Fehlt die Datei oder ist sie nicht lesbar -> Meldung und leeres Array.
        private static string[] ReadLines(string path)
        {
            try
            {
                return File.ReadAllLines(path);
            }

            // Der speziellere Fall zuerst: catch-Blöcke werden von oben nach unten geprüft
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Fehler: {Path.GetFileName(path)} wurde nicht gefunden.");
            }

            // IOException deckt auch DirectoryNotFoundException und gesperrte Dateien ab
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


        // Beide Dateien beginnen mit einer Kopfzeile, deren erste Spalte "Name" heißt.
        // Fehlt sie, ist schon Zeile 1 ein Datensatz und darf nicht übersprungen werden.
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
