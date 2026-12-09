using System;

namespace HarborSim
{
    public partial class Harbor
    {
        private bool HasFreeDock()
        {
            foreach (Ship dockedShip in _dockedShips)
            {
                if (dockedShip == null)
                {
                    return true;
                }
            }

            return false;
        }


        private void AddShipToDock(Ship ship)
        {
            for (int i = 0; i < _dockedShips.Length; i++)
            {
                if (_dockedShips[i] == null)
                {
                    _dockedShips[i] = ship;
                    return;
                }
            }

            throw new InvalidOperationException("Kein freies Dock vorhanden.");
        }


        private void RemoveShipFromDock(Ship ship)
        {
            for (int i = 0; i < _dockedShips.Length; i++)
            {
                if (_dockedShips[i] == ship)
                {
                    _dockedShips[i] = null;
                    Console.WriteLine($"       -> Dock {i + 1} ist wieder frei");
                    return;
                }
            }

            throw new InvalidOperationException($"{ship.GetName()} liegt an keinem Dock.");
        }
    }
}
