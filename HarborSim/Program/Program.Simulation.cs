// HarborSim – Program.Simulation.cs – Leo Bischof (12320283)
using System;
using System.Collections.Generic;

namespace HarborSim
{
    // Teil der Klasse Program: einen Simulationslauf mit den verfügbaren Schiffen und Mitarbeitern starten.
    // Felder und Main stehen in Program.cs im selben Ordner.
    internal partial class Program
    {
        // Ein Simulationslauf mit frisch eingelesenen Daten.
        // Frisch einlesen, weil Schiffe und Mitarbeiter nach einem Lauf noch Zustände
        // (angedockt, beschäftigt) haben könnten. Die IDs zählen dabei weiter.
        private static void RunSimulation()
        {
            List<Ship> ships = new List<Ship>();
            foreach (Ship ship in LoadShips(ShipsPath))
            {
                if (IsAvailable(_shipAvailable, ship.GetName()))
                {
                    ships.Add(ship);
                }
            }

            List<Worker> workers = new List<Worker>();
            foreach (Worker worker in LoadWorkers(WorkersPath))
            {
                if (IsAvailable(_workerAvailable, worker.GetName()))
                {
                    workers.Add(worker);
                }
            }

            Harbor harbor = new Harbor(ships, workers, _dockCount, _startTime);
            harbor.PrintOverview();
            harbor.Run();
        }


        // Wer erst nach dem Programmstart in die CSV geschrieben wurde, ist im Dictionary
        // nicht enthalten. ContainsKey verhindert dann eine KeyNotFoundException.
        private static bool IsAvailable(Dictionary<string, bool> available, string name)
        {
            return available.ContainsKey(name) && available[name];
        }
    }
}
