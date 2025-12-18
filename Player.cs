using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostCosmetics
{
    [Serializable]
    internal class Player
    {
        public string PlayerName { get; set; }
        public string CloudId { get; set; }
        public string SteamId { get; set; }

        public Player(string playerName, string cloudId, string steamId)
        {
            PlayerName = playerName;
            CloudId = cloudId;
            SteamId = steamId;
        }
    }
}
