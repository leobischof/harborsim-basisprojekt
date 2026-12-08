// HarborSim – Harbor.Docks.cs – Leo Bischof (12320283)
using System;

namespace HarborSim
{
    // Teil der Klasse Harbor: Docks belegen und freigeben.
    // Felder und Konstruktor stehen in Harbor.cs im selben Ordner.
    public partial class Harbor
    {
        // Ist mindestens ein Dock frei (also null)?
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


        // Setzt das Schiff in das erste freie Dock.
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


        // Gibt das Dock frei, an dem das Schiff liegt.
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
