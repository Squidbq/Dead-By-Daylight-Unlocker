using DiscordRPC.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace GhostCosmetics
{
    internal class Cache
    {
        // -- General -- \\
        public static string bhvrSession = "";
        public static string LastBhvrSession = "";
        public static string UserID = "";
        public static bool initialized = false;
        public static bool Debug = false;

        // -- Unlocker -- \\
        public static string PlayerCard = null;

        // -- Unlocker Type -- \\
        public static bool Unlocker_unlock_type_all = true;
        public static bool Unlocker_unlock_type_Only_DLC = false;

        // -- Unlocker Prestige -- \\
        public static List<string> prestigeList = new List<string>();
        public static int Unlocker_Prestige = 9;
        public static bool Unlocker_Prestige_Random = false;

        // -- Unlocker Extras -- \\
        public static bool Unlocker_extras_Unlink_Sets = false;
        public static bool Unlocker_extras_Special_Events = false;
        public static bool Unlocker_extras_Killswitch = false;

        // -- Unlocker Spoof Options -- \\
        public static bool Unlocker_Spoof_Options_Region = false;
        public static bool Unlocker_Spoof_Options_Currencies = false;
        public static bool Unlocker_Spoof_Options_Level = false;
        public static bool Unlocker_Spoof_Options_Rank = false;

        // -- Unlocker Spoof Values -- \\
        public static long Unlocker_Spoofer_Currency_cells = 0;
        public static long Unlocker_Spoofer_Currency_bloodpoints = 0;
        public static long Unlocker_Spoofer_Currency_shards = 0;
        public static int Unlocker_Spoofer_Level_level = 0;
        public static int Unlocker_Spoofer_Level_Devotion = 0;

        // -- Unlocker Spoof comboboxes -- \\
        public static string Unlocker_Spoofer_Region = "Automatic";
        public static string Unlocker_Spoofer_Rank_Killer = "";
        public static string Unlocker_Spoofer_Rank_Survivor = "";

        // -- Unlocker Name Changer -- \\
        public static bool Unlocker_NameChanger = false;
        public static string Unlocker_NameChanger_Name = "GCP on top";

        // -- Unlocker Censor Remover -- \\
        public static bool Unlocker_Censor_Remover = false;

        // -- Stream Sniping -- \\
        public static byte StreamSnipeversion = 0; // 0 = Scrape ; 1 = API
        public static string SearchLink = "twitch.tv";
        public static string DefaultDomain = "";
        public static string WaitOthersForMatch = "";
        public static string queueRequest = "";
        public static string queueResponse = "";
        public static string TargetQueueData = "";
        public static bool Stream_Sniper_Twitch_live_checker_Steam_Profile = false;
        public static bool Stream_Sniper_Options_Check_Include = false;
        public static bool Stream_Sniper_Options_Check_Exclude = false;
        public static bool Stream_Sniper_Twitch_live_checker_Name = false;
        public static bool StreamSniping = false;
        public static bool TargetFound = false;
        public static bool Stopping = false;
        public static bool Stopped = false;
        public static bool Searching = false;
        public static bool Closing = false;
        public static bool ShouldCancel = false;
        public static bool MakeReset = false;
        public static bool WaitForJoiningLobby = false;
        public static bool SetStreamSniping_True = false;
        public static bool SetStreamSniping_False = false;
        public static bool JoinLobby = false;
        public static bool Stream_Sniping_Sound = false;
        public static bool currentlyProcessingmatchData = false;
        public static List<Task<bool>> tasks = new List<Task<bool>>();
        public static Lobby currentLobby = null;
        public static Lobby lastLobby = null;
        public static Thread snipeThread = null;
        public static List<Player> excludedPlayers = null;
        public static List<Player> includedPlayers = null;

        // -- Settings -- \\
        public static bool Settings_Save_Options = true;
        public static bool Settings_Save_Options_Categories_Unlocker = true;
        public static bool Settings_Save_Options_Categories_Stream_Sniper = true;
        

        // -- Twitch API -- \\
        public static string twitch_Client_ID = "";
        public static string twitch_Access_Token = "";

        // -- Certificate -- \\
        public static string appdata_path = $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\GhostCosmetics";
        public static string cert_path = $"{appdata_path}\\cert\\";
        public static readonly string cert_file = $"{cert_path}certificate.p12";
        public static BCCertMaker.BCCertMaker certProvider = new BCCertMaker.BCCertMaker();
        public static bool CertInitialized = false;

        // -- Game Logs --\\
        public static List<string> DisableGameLogs = new List<string>
        {
            "127.0.0.1 gamelogs.live.bhvrdbd.com",
            "127.0.0.1 latest.dev.dbd.bhvronline.com",
            "127.0.0.1 cdn.dev.dbd.bhvronline.com",
            "0.0.0.0 analytic.live.dbd.bhvronline.com",
            "0.0.0.0 gamelogs.live.bhvrdbd.com",
            "0.0.0.0 gamelogs-origin.live.bhvrdbd.com"
        };

        // -- Windows Host Path -- \\
        public static readonly string windowsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        public static readonly string hostsFilePath = Path.Combine(windowsFolder, @"System32\drivers\etc\hosts");

        // -- Server -- \\
        public static ushort PORT = 7777;
        public static bool RPC = true;

        // -- Settings Path -- \\
        public static readonly string settings_path = $"{appdata_path}\\Settings\\";
        public static readonly string settings_file = $"{settings_path}_.dat";
        public static readonly string settings_saving_file = $"{settings_path}S_.dat";

        // -- Port Path -- \\
        public static readonly string port_path = $"{appdata_path}\\Port\\";
        public static readonly string port_file = $"{port_path}_.dat";

        // -- Twitch Path -- \\
        public static readonly string twitch_path = $"{appdata_path}\\Twitch\\";
        public static readonly string twitch_file = $"{twitch_path}_.dat";

        // -- Bloodweb Path -- \\
        public static readonly string bloodweb_path = $"{appdata_path}\\Bloodweb\\";
        public static readonly string bloodweb_file = $"{bloodweb_path}Bloodweb.json";

        // -- StreamSniping Path -- \\
        public static readonly string streamsniping_path = $"{appdata_path}\\Stream Sniping\\";
        public static readonly string streamsniping_include_file = $"{streamsniping_path}Include.dat";
        public static readonly string streamsniping_exclude_file = $"{streamsniping_path}Exclude.dat";

        // -- Player History Path -- \\
        public static readonly string player_history_path = $"{appdata_path}\\Player History\\";
        public static readonly string player_history_file = $"{player_history_path}\\Player_History.dat";

        // -- Miscellaneous -- \\
        // TODO: Replace with configuration or environment variable
        public static readonly string rootPassword = "YOUR_ROOT_PASSWORD_HERE";

        public static string user_agent = "DeadByDaylight/DBDFudge_REL_WinGDK_Shipping_7_2039475 WinGDK/10.0.22631.0.0.64bit";
        public static string x_kraken_client_version = "8.3.0";
    }
}