using System;
using System.Collections.Generic;

namespace HarborSim
{
    internal partial class Program
    {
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


        private static bool IsAvailable(Dictionary<string, bool> available, string name)
        {
            return available.ContainsKey(name) && available[name];
        }
    }
}
