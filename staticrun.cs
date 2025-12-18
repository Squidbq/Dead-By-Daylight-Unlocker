using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostCosmetics
{
    internal class staticrun
    {
        public void Run(Launcher l)
        {
            if (l == null) return;
            l.UpdateCurrentLobbyTable();
        }
    }
}
