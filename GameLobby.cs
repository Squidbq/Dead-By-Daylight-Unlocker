using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GhostCosmetics
{
    /// <summary>
    /// Represents a killer player in the game lobby.
    /// </summary>
    public class Killer
    {
        /// <summary>
        /// Gets or sets the player ID.
        /// </summary>
        public string PlayerID { get; set; } = "";

        /// <summary>
        /// Gets or sets the player name.
        /// </summary>
        public string PlayerName { get; set; } = "";

        /// <summary>
        /// Gets or sets the Steam ID.
        /// </summary>
        public string SteamID { get; set; } = "";

        /// <summary>
        /// Gets or sets a value indicating whether the killer is found.
        /// </summary>
        public bool Found { get; set; } = false;

        /// <summary>
        /// Gets or sets the links associated with the killer.
        /// </summary>
        public string[] Links { get; set; } = new string[0];
    }

    /// <summary>
    /// Represents a survivor player in the game lobby.
    /// </summary>
    public class Survivor
    {
        /// <summary>
        /// Gets or sets the player ID.
        /// </summary>
        public string PlayerID { get; set; } = "";

        /// <summary>
        /// Gets or sets the player name.
        /// </summary>
        public string PlayerName { get; set; } = "";

        /// <summary>
        /// Gets or sets the Steam ID.
        /// </summary>
        public string SteamID { get; set; } = "";

        /// <summary>
        /// Gets or sets a value indicating whether the survivor is found.
        /// </summary>
        public bool Found { get; set; } = false;

        /// <summary>
        /// Gets or sets the links associated with the survivor.
        /// </summary>
        public string[] Links { get; set; } = new string[0];
    }

    /// <summary>
    /// Represents a game lobby.
    /// </summary>
    public class Lobby
    {
        /// <summary>
        /// Gets or sets the array of killers in the lobby.
        /// </summary>
        public Killer[] Killers { get; set; }

        /// <summary>
        /// Gets or sets the array of survivors in the lobby.
        /// </summary>
        public Survivor[] Survivors { get; set; }

        /// <summary>
        /// Gets or sets the match ID.
        /// </summary>
        public string MatchID { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Lobby"/> class.
        /// </summary>
        /// <param name="kCount">The number of killers.</param>
        /// <param name="sCount">The number of survivors.</param>
        /// <param name="matchID">The match ID.</param>
        public Lobby(int kCount, int sCount, string matchID)
        {
            Killers = new Killer[kCount];
            Survivors = new Survivor[sCount];
            MatchID = matchID;
            for (int i = 0; i < Survivors.Length; i++)
            {
                Survivors[i] = new Survivor();
            }
            for (int i = 0; i < Killers.Length; i++)
            {
                Killers[i] = new Killer();
            }
        }
    }
}
