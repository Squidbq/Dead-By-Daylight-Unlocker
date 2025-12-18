using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostCosmetics
{
    internal class PlayerSearch
    {
        public Player[] players;
        public PlayerSearch(int total)
        {
            players = new Player[total];
        }
    }
}
