using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostCosmetics
{
    [Serializable]
    internal class HistoryPlayer
    {
        public string PlayerName { get; set; }
        public string CloudId { get; set; }
        public string SteamId { get; set; }
        public string MatchId { get; set; }
        public string[] Links { get; set; }
        public DateTime TimeAdded { get; set; }

        public HistoryPlayer(string playerName, string cloudId, string steamId, string matchId, string[] links)
        {
            PlayerName = playerName;
            CloudId = cloudId;
            SteamId = steamId;
            MatchId = matchId;
            Links = links;
            TimeAdded = DateTime.Now;
        }
    }
}
