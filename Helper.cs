using Fiddler;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
 using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static GhostCosmetics.Helper.Settings;

namespace GhostCosmetics
{
    internal class Helper
    {

        public static void UpdateCurrentLobbyTable(Launcher l)
        {
            staticrun run = new staticrun();
            run.Run(l);
        }

        /// <summary>
        /// Converts the given number of milliseconds to a formatted time string.
        /// </summary>
        /// <param name="milliseconds">The number of milliseconds.</param>
        /// <returns>The formatted time string.</returns>
        public static string MillisecondsToTimeString(double milliseconds)
        {
            TimeSpan timeSpan = TimeSpan.FromMilliseconds(milliseconds);

            int hours = timeSpan.Hours;
            int minutes = timeSpan.Minutes;
            double seconds = timeSpan.TotalSeconds;

            StringBuilder formattedTime = new StringBuilder();

            if (hours > 0)
            {
                formattedTime.Append($"{hours} h ");
            }

            if (minutes > 0 || hours > 0)
            {
                formattedTime.Append($"{minutes} m ");
            }

            if (seconds > 0 || formattedTime.Length == 0)
            {
                formattedTime.Append($"{seconds:F2} s");
            }

            return formattedTime.ToString().Trim();
        }

        /// <summary>
        /// Extracts information from the given JSON string representing a queue request.
        /// </summary>
        /// <param name="json">The JSON string representing the queue request.</param>
        /// <returns>A tuple containing the side, character name, lowest latency region, and lowest latency.</returns>
        public static (string side, string characterName, string lowestLatencyRegion, int lowestLatency) ExtractInfoFromQueueRequestJson(string json)
        {
            JObject obj = JObject.Parse(json);

            string side = obj.Value<string>("side");
            string characterName = obj["props"]["characterName"].Value<string>();

            var latencies = obj["latencies"]
                .Select(l => new
                {
                    Latency = l.Value<int>("latency"),
                    RegionName = l.Value<string>("regionName")
                })
                .OrderBy(l => l.Latency)
                .First();

            string lowestLatencyRegion = latencies.RegionName;
            int lowestLatency = latencies.Latency;

            string sideValue = (side == "A" ? "Killer" : "Survivor");

            return (sideValue, characterName, lowestLatencyRegion, lowestLatency);
        }

        public static string GetLatencyForRegion(string jsonString, string regionName)
        {
            var jsonObject = JObject.Parse(jsonString);
            var latencies = (JArray)jsonObject["latencies"];

            return (from JObject latencyInfo in latencies where latencyInfo["regionName"].ToString() == regionName select latencyInfo["latency"].ToString()).FirstOrDefault();
        }

        /// <summary>
        /// Gets the platform from the given hostname.
        /// </summary>
        /// <param name="hostname">The hostname.</param>
        /// <returns>The platform.</returns>
        public static string GetPlatformFromHost(string hostname)
        {
            if (hostname.Contains("steam"))
            {
                return "steam";
            }
            else if (hostname.Contains("grdk"))
            {
                return "grdk";
            }
            else if (hostname.Contains("egs"))
            {
                return "egs";
            }
            else
            {
                return "steam";
            }
        }

        public static int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }

        private static int StringToInt(string rank)
        {
            Dictionary<string, int> rankMapping = new Dictionary<string, int>
        {
            { "Ash IV", 20 },
            { "Ash III", 19 },
            { "Ash II", 18 },
            { "Ash I", 17 },
            { "Bronze IV", 16 },
            { "Bronze III", 15 },
            { "Bronze II", 14 },
            { "Bronze I", 13 },
            { "Silver IV", 12 },
            { "Silver III", 11 },
            { "Silver II", 10 },
            { "Silver I", 9 },
            { "Gold IV", 8 },
            { "Gold III", 7 },
            { "Gold II", 6 },
            { "Gold I", 5 },
            { "Iridescent IV", 4 },
            { "Iridescent III", 3 },
            { "Iridescent II", 2 },
            { "Iridescent I", 1 }
        };

            return rankMapping.ContainsKey(rank) ? rankMapping[rank] : 20;
        }

        public static int CalculateTotalPipsForRank(string targetRankString)
        {
            int targetRank = StringToInt(targetRankString);
            int totalPips = 0;

            if (targetRank <= 19) totalPips += 3;
            if (targetRank <= 18) totalPips += 3;
            if (targetRank <= 17) totalPips += 4;
            if (targetRank <= 16) totalPips += 4;
            if (targetRank <= 15) totalPips += 4;
            if (targetRank <= 14) totalPips += 4;
            if (targetRank <= 13) totalPips += 4;
            if (targetRank <= 12) totalPips += 4;
            if (targetRank <= 11) totalPips += 5;
            if (targetRank <= 10) totalPips += 5;
            if (targetRank <= 9) totalPips += 5;
            if (targetRank <= 8) totalPips += 5;
            if (targetRank <= 7) totalPips += 5;
            if (targetRank <= 6) totalPips += 5;
            if (targetRank <= 5) totalPips += 5;
            if (targetRank <= 4) totalPips += 5;
            if (targetRank <= 3) totalPips += 5;
            if (targetRank <= 2) totalPips += 5;
            if (targetRank == 1) totalPips += 5;

            return totalPips;
        }

        public static (int totalXPRequired, int xpForNextLevel) CalculateXPForLevel(int level, int devotionLevel = 0)
        {
            if (level < 1 || devotionLevel < 0)
            {
                throw new ArgumentException("Level must be greater than or equal to 1 and devotion level must be non-negative.");
            }

            int totalXPRequired = 0;
            int xpForNextLevel = 0;

            int baseLevel = level + (devotionLevel * 99);

            if (baseLevel == 1)
            {
                totalXPRequired = 0;
                xpForNextLevel = 720;
            }
            else if (baseLevel >= 2 && baseLevel <= 3)
            {
                if (baseLevel == 2)
                {
                    totalXPRequired = 720;
                    xpForNextLevel = 900;
                }
                else if (baseLevel == 3)
                {
                    totalXPRequired = 1620;
                    xpForNextLevel = 1200;
                }
            }
            else if (baseLevel >= 4 && baseLevel <= 6)
            {
                totalXPRequired = 1620 + (baseLevel - 3) * 1200;
                xpForNextLevel = 1200;
            }
            else if (baseLevel >= 7 && baseLevel <= 14)
            {
                totalXPRequired = 5220 + (baseLevel - 6) * 2100;
                xpForNextLevel = 2100;
            }
            else if (baseLevel >= 15 && baseLevel <= 24)
            {
                totalXPRequired = 22020 + (baseLevel - 14) * 2700;
                xpForNextLevel = 2700;
            }
            else if (baseLevel >= 25 && baseLevel <= 34)
            {
                totalXPRequired = 49020 + (baseLevel - 24) * 3300;
                xpForNextLevel = 3300;
            }
            else if (baseLevel >= 35 && baseLevel <= 49)
            {
                totalXPRequired = 82020 + (baseLevel - 34) * 3750;
                xpForNextLevel = 3750;
            }
            else if (baseLevel >= 50 && baseLevel <= 99)
            {
                totalXPRequired = 138270 + (baseLevel - 49) * 4200;
                xpForNextLevel = 4200;
            }
            else if (baseLevel > 99)
            {
                int baseXP = 348270;
                int xpPerDevotionLevel = 4200;

                totalXPRequired = baseXP + (baseLevel - 99) * xpPerDevotionLevel;
                xpForNextLevel = xpPerDevotionLevel;
            }

            return (totalXPRequired, xpForNextLevel);
        }

        internal class PlayerHistory
        {
            static bool SerializePlayers(List<HistoryPlayer> players, string filePath)
            {
                try
                {
                    string jsonString = JsonConvert.SerializeObject(players);

                    File.WriteAllText(filePath, jsonString);

                    return true;
                }
                catch (Exception e)
                {
                    System.Windows.Forms.MessageBox.Show(e.Message);
                    return false;
                }
            }

            public static List<HistoryPlayer> DeserializePlayers(string filePath)
            {
                if (!File.Exists(filePath))
                {
                    return null;
                }

                try
                {
                    string jsonString = File.ReadAllText(filePath);

                    return JsonConvert.DeserializeObject<List<HistoryPlayer>>(jsonString);
                }
                catch (JsonException ex)
                {
                    System.Windows.Forms.MessageBox.Show("Error deserializing JSON: " + ex.Message);
                }
                catch (IOException ex)
                {
                    System.Windows.Forms.MessageBox.Show("File IO error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("An error occurred: " + ex.Message);
                }

                return null;
            }
            public static void Add(string playerName, string CloudId, string SteamId, string MatchId, string[] Links)
            {
                if (string.IsNullOrEmpty(playerName) && string.IsNullOrEmpty(CloudId) && string.IsNullOrEmpty(SteamId)) return;
                List<HistoryPlayer> pList = DeserializePlayers(Cache.player_history_file);
                if (pList == null)
                {
                    pList = new List<HistoryPlayer>();
                }
                if (string.IsNullOrEmpty(Cache.UserID))
                {
                    string request = Requests.GetPlayerName();
                    JObject obj = JObject.Parse(request);
                    Cache.UserID = obj["userId"].ToString();
                }
                if(Cache.UserID == CloudId)
                {
                    return;
                }
                if (pList.Any(p => p.PlayerName == playerName && p.CloudId == CloudId && p.SteamId == SteamId && p.MatchId == MatchId))
                {
                    return;
                }

                pList.Add(new HistoryPlayer(playerName, CloudId, SteamId, MatchId, Links));
                SerializePlayers(pList, Cache.player_history_file);
            }
        }

        internal class IncludeExcludeList
        {
            public static bool SerializePlayers(List<Player> players, string filePath)
            {
                try
                {
                    string jsonString = JsonConvert.SerializeObject(players);

                    File.WriteAllText(filePath, jsonString);

                    return true;
                }
                catch (Exception e)
                {
                    System.Windows.Forms.MessageBox.Show(e.Message);
                    return false;
                }
            }

            public static List<Player> DeserializePlayers(string filePath)
            {
                if (!File.Exists(filePath))
                {
                    return null;
                }

                try
                {
                    string jsonString = File.ReadAllText(filePath);

                    return JsonConvert.DeserializeObject<List<Player>>(jsonString);
                }
                catch (JsonException ex)
                {
                    System.Windows.Forms.MessageBox.Show("Error deserializing JSON: " + ex.Message);
                }
                catch (IOException ex)
                {
                    System.Windows.Forms.MessageBox.Show("File IO error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("An error occurred: " + ex.Message);
                }

                return null;
            }

            internal class Include
            {
                public static List<Player> Get()
                {
                    return (DeserializePlayers(Cache.streamsniping_include_file) == null) ? new List<Player>() : DeserializePlayers(Cache.streamsniping_include_file);
                }

                public static void Add(string playerName, string CloudId, string SteamId)
                {
                    List<Player> pList = DeserializePlayers(Cache.streamsniping_include_file);
                    if(pList == null)
                    {
                        pList = new List<Player>();
                    }

                    if (string.IsNullOrEmpty(Cache.UserID) && !string.IsNullOrEmpty(Cache.DefaultDomain) && !string.IsNullOrEmpty(Cache.LastBhvrSession))
                    {
                        string request = Requests.GetPlayerName();
                        JObject obj = JObject.Parse(request);
                        Cache.UserID = obj["userId"].ToString();
                    }
                    if (!string.IsNullOrEmpty(Cache.UserID) && Cache.UserID == CloudId)
                    {
                        return;
                    }

                    Player existingPlayer = null;
                    if (!string.IsNullOrEmpty(CloudId))
                    {
                        existingPlayer = pList.FirstOrDefault(p => p.CloudId == CloudId);
                    }

                    if (existingPlayer != null)
                    {
                        if (existingPlayer.PlayerName == playerName && existingPlayer.SteamId == SteamId)
                        {
                            return;
                        }
                        else
                        {
                            existingPlayer.PlayerName = playerName;
                            existingPlayer.SteamId = SteamId;
                        }
                    }
                    else
                    {
                        if (pList.Any(p => p.PlayerName == playerName && p.CloudId == CloudId && p.SteamId == SteamId)) return;
                        pList.Add(new Player(playerName, CloudId, SteamId));
                    }

                    SerializePlayers(pList, Cache.streamsniping_include_file);
                }
                public static void Remove(string playerName, string CloudId, string SteamId)
                {
                    List<Player> pList = DeserializePlayers(Cache.streamsniping_include_file);
                    if (pList != null)
                    {
                        pList.RemoveAll(p => p.PlayerName == playerName && p.CloudId == CloudId && p.SteamId == SteamId);

                        if (pList.Count == 0)
                        {
                            File.Delete(Cache.streamsniping_include_file);
                        }
                        else
                        {
                            SerializePlayers(pList, Cache.streamsniping_include_file);
                        }
                    }
                }
            }

            internal class Exclude
            {
                public static List<Player> Get()
                {
                    return (DeserializePlayers(Cache.streamsniping_exclude_file) == null) ? new List<Player>() : DeserializePlayers(Cache.streamsniping_exclude_file);
                }

                public static void Add(string playerName, string CloudId, string SteamId)
                {
                    List<Player> pList = DeserializePlayers(Cache.streamsniping_exclude_file);
                    if (pList == null)
                    {
                        pList = new List<Player>();
                    }

                    if (string.IsNullOrEmpty(Cache.UserID) && !string.IsNullOrEmpty(Cache.DefaultDomain) && !string.IsNullOrEmpty(Cache.LastBhvrSession))
                    {
                        string request = Requests.GetPlayerName();
                        JObject obj = JObject.Parse(request);
                        Cache.UserID = obj["userId"].ToString();
                    }
                    if (!string.IsNullOrEmpty(Cache.UserID) && Cache.UserID == CloudId)
                    {
                        return;
                    }

                    Player existingPlayer = null;
                    if (!string.IsNullOrEmpty(CloudId))
                    {
                        existingPlayer = pList.FirstOrDefault(p => p.CloudId == CloudId);
                    }

                    if (existingPlayer != null)
                    {
                        if (existingPlayer.PlayerName == playerName && existingPlayer.SteamId == SteamId)
                        {
                            return;
                        }
                        else
                        {
                            existingPlayer.PlayerName = playerName;
                            existingPlayer.SteamId = SteamId;
                        }
                    }
                    else
                    {
                        if (pList.Any(p => p.PlayerName == playerName && p.CloudId == CloudId && p.SteamId == SteamId)) return;
                        pList.Add(new Player(playerName, CloudId, SteamId));
                    }
                    SerializePlayers(pList, Cache.streamsniping_exclude_file);
                }

                public static void Remove(string playerName, string CloudId, string SteamId)
                {
                    List<Player> pList = DeserializePlayers(Cache.streamsniping_exclude_file);
                    if (pList != null)
                    {
                        pList.RemoveAll(p => p.PlayerName == playerName && p.CloudId == CloudId && p.SteamId == SteamId);

                        if (pList.Count == 0)
                        {
                            File.Delete(Cache.streamsniping_exclude_file);
                        }
                        else
                        {
                            SerializePlayers(pList, Cache.streamsniping_exclude_file);
                        }
                    }
                }
            }
        }

        public static string RemoveSquareBracketsFromBody(string body)
        {
            var trimmedBody = body;
            if (body.StartsWith("[") && body.EndsWith("]")) trimmedBody = body.Substring(1, body.Length - 2);

            return trimmedBody;
        }

        public static int CalculateNextResetTimeUnix()
        {
            try
            {
                TimeZoneInfo germanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");

                DateTime now = DateTime.Now;
                DateTime nextResetTime = new DateTime(now.Year, now.Month, 13, 17, 0, 0);
                nextResetTime = TimeZoneInfo.ConvertTime(nextResetTime, germanTimeZone);

                int nextResetTimeUnix = (int)(nextResetTime - new DateTime(1970, 1, 1)).TotalSeconds;

                return nextResetTimeUnix;
            }
            catch (TimeZoneNotFoundException)
            {
                DateTime nextResetTimeUtc = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 13, 17, 0, 0);
                int nextResetTimeUnixUtc = (int)(nextResetTimeUtc - new DateTime(1970, 1, 1)).TotalSeconds;
                return nextResetTimeUnixUtc;
            }
        }


        internal static class SavingOptions
        {
            private static JObject SerializeStaticClass(Type staticClassType)
            {
                var jObject = new JObject();
                var properties = staticClassType.GetProperties(BindingFlags.Public | BindingFlags.Static);

                foreach (var prop in properties)
                {
                    object value = prop.GetValue(null);
                    jObject[prop.Name] = JToken.FromObject(value);
                }

                return jObject;
            }

            private static void DeserializeStaticClass(Type staticClassType, JObject jObject)
            {
                var properties = staticClassType.GetProperties(BindingFlags.Public | BindingFlags.Static);

                foreach (var prop in properties)
                {
                    if (jObject[prop.Name] != null)
                    {
                        var value = jObject[prop.Name].ToObject(prop.PropertyType);
                        prop.SetValue(null, value);
                    }
                }
            }

            public static void Save()
            {
                if (!Cache.initialized) return;
                JObject settingsObject = new JObject
                {
                    ["Settings"] = SerializeStaticClass(typeof(Values))
                };

                File.WriteAllText(Cache.settings_saving_file, settingsObject.ToString(Formatting.Indented));
            }

            public static void Load()
            {
                if (!File.Exists(Cache.settings_saving_file))
                    return;

                try
                {
                    string json = File.ReadAllText(Cache.settings_saving_file);
                    var settingsObject = JObject.Parse(json);

                    if (settingsObject["Settings"] != null)
                    {
                        DeserializeStaticClass(typeof(Values), (JObject)settingsObject["Settings"]);
                    }
                }
                catch (Exception)
                {

                }
            }
            internal static class Values
            {
                public static bool SaveSettings { get; set; } = true;
                public static bool SaveUnlockerPageSettings { get; set; } = true;
                public static bool SaveStreamSniperPageSettings { get; set; } = true;
            }
            
        }

        internal static class DefaultSettingsCache
        {
            internal static class UnlockerPageSettings
            {
                // Store default values
                public static bool Default_unlock_type_all;
                public static bool Default_unlock_type_Only_DLC;
                public static bool Default_extras_Unlink_Sets;
                public static bool Default_extras_Special_Events;
                public static bool Default_extras_Killswitch;
                public static bool Default_Spoof_Options_Region;
                public static bool Default_Spoof_Options_Currencies;
                public static bool Default_Spoof_Options_Level;
                public static bool Default_Spoof_Options_Rank;
                public static bool Default_Unlocker_Prestige_Random;
                public static bool Default_Unlocker_Name_Changer;
                public static bool Default_Unlocker_Censor_Remover;

                public static string Default_Unlocker_Name_Changer_Name;

                public static int Default_Unlocker_Prestige;
                public static int Default_Unlocker_Spoofer_Region_index;
                public static int Default_Unlocker_Spoofer_Rank_Killer_index;
                public static int Default_Unlocker_Spoofer_Rank_Survivor_index;
                public static int Default_Unlocker_Spoofer_Level_level;
                public static int Default_Unlocker_Spoofer_Level_Devotion;
                public static long Default_Unlocker_Spoofer_Currency_cells;
                public static long Default_Unlocker_Spoofer_Currency_shards;
                public static long Default_Unlocker_Spoofer_Currency_bloodpoints;
            }
            internal static class StreamSniperPageSettings
            {
                public static byte Default_StreamSnipeversion;
                public static bool Default_Stream_Snipe;
                public static bool Default_Stream_Sniper_Twitch_live_checker_Steam_Profile;
                public static bool Default_Stream_Sniper_Options_Check_Include;
                public static bool Default_Stream_Sniper_Options_Check_Exclude;
                public static bool Default_Stream_Sniper_Twitch_live_checker_Name;
            }
            internal static class SettingsPageSettings
            {
                public static bool Default_DiscordRPC;
                public static bool Stream_Sniping_Sound;
            }
        }

        internal static class DefaultSettingsCacheVoids
        {
            public static void CacheDefaults()
            {
                // Cache UnlockerPageSettings defaults
                DefaultSettingsCache.UnlockerPageSettings.Default_unlock_type_all = UnlockerPageSettings.unlock_type_all;
                DefaultSettingsCache.UnlockerPageSettings.Default_unlock_type_Only_DLC = UnlockerPageSettings.unlock_type_Only_DLC;
                DefaultSettingsCache.UnlockerPageSettings.Default_extras_Unlink_Sets = UnlockerPageSettings.extras_Unlink_Sets;
                DefaultSettingsCache.UnlockerPageSettings.Default_extras_Special_Events = UnlockerPageSettings.extras_Special_Events;
                DefaultSettingsCache.UnlockerPageSettings.Default_extras_Killswitch = UnlockerPageSettings.extras_Killswitch;
                DefaultSettingsCache.UnlockerPageSettings.Default_Spoof_Options_Region = UnlockerPageSettings.Spoof_Options_Region;
                DefaultSettingsCache.UnlockerPageSettings.Default_Spoof_Options_Currencies = UnlockerPageSettings.Spoof_Options_Currencies;
                DefaultSettingsCache.UnlockerPageSettings.Default_Spoof_Options_Level = UnlockerPageSettings.Spoof_Options_Level;
                DefaultSettingsCache.UnlockerPageSettings.Default_Spoof_Options_Rank = UnlockerPageSettings.Spoof_Options_Rank;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Region_index = UnlockerPageSettings.Unlocker_Spoofer_Region_index;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Rank_Killer_index = UnlockerPageSettings.Unlocker_Spoofer_Rank_Killer_index;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Rank_Survivor_index = UnlockerPageSettings.Unlocker_Spoofer_Rank_Survivor_index;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Level_level = UnlockerPageSettings.Unlocker_Spoofer_Level_level;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Level_Devotion = UnlockerPageSettings.Unlocker_Spoofer_Level_Devotion;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Currency_cells = UnlockerPageSettings.Unlocker_Spoofer_Currency_cells;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Currency_shards = UnlockerPageSettings.Unlocker_Spoofer_Currency_shards;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Spoofer_Currency_bloodpoints = UnlockerPageSettings.Unlocker_Spoofer_Currency_bloodpoints;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Prestige = UnlockerPageSettings.Unlocker_Prestige;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Prestige_Random = UnlockerPageSettings.Unlocker_Prestige_Random;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Name_Changer_Name = UnlockerPageSettings.Unlocker_Name_Changer_Name;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Name_Changer = UnlockerPageSettings.Unlocker_Name_Changer;
                DefaultSettingsCache.UnlockerPageSettings.Default_Unlocker_Censor_Remover = UnlockerPageSettings.Unlocker_Censor_Remover;

                // Cache StreamSniperPageSettings defaults
                DefaultSettingsCache.StreamSniperPageSettings.Default_StreamSnipeversion = StreamSniperPageSettings.StreamSnipeversion;
                DefaultSettingsCache.StreamSniperPageSettings.Default_Stream_Snipe = StreamSniperPageSettings.Stream_Snipe;
                DefaultSettingsCache.StreamSniperPageSettings.Default_Stream_Sniper_Twitch_live_checker_Steam_Profile = StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Steam_Profile;
                DefaultSettingsCache.StreamSniperPageSettings.Default_Stream_Sniper_Options_Check_Include = StreamSniperPageSettings.Stream_Sniper_Options_Check_Include;
                DefaultSettingsCache.StreamSniperPageSettings.Default_Stream_Sniper_Options_Check_Exclude = StreamSniperPageSettings.Stream_Sniper_Options_Check_Exclude;
                DefaultSettingsCache.StreamSniperPageSettings.Default_Stream_Sniper_Twitch_live_checker_Name = StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Name;

                // Cache SettingsPageSettings defaults
                DefaultSettingsCache.SettingsPageSettings.Default_DiscordRPC = SettingsPageSettings.DiscordRPC;
                DefaultSettingsCache.SettingsPageSettings.Stream_Sniping_Sound = SettingsPageSettings.Stream_Sniping_Sound;
                //DefaultSettingsCache.SettingsPageSettings.Default_SaveSettings = Settings.SettingsPageSettings.SaveSettings;
                //DefaultSettingsCache.SettingsPageSettings.Default_SaveUnlockerPageSettings = Settings.SettingsPageSettings.SaveUnlockerPageSettings;
                //DefaultSettingsCache.SettingsPageSettings.Default_SaveStreamSniperPageSettings = Settings.SettingsPageSettings.SaveStreamSniperPageSettings;
            }
        }

        internal static class Settings
        {
            internal static class UnlockerPageSettings
            {
                // -- Bool -- \\
                public static bool unlock_type_all { get; set; } = true;
                public static bool unlock_type_Only_DLC { get; set; } = false;
                public static bool extras_Unlink_Sets { get; set; } = false;
                public static bool extras_Special_Events { get; set; } = false;
                public static bool extras_Killswitch { get; set; } = false;
                public static bool Spoof_Options_Region { get; set; } = false;
                public static bool Spoof_Options_Currencies { get; set; } = false;
                public static bool Spoof_Options_Level { get; set; } = false;
                public static bool Spoof_Options_Rank { get; set; } = false;
                public static bool Unlocker_Prestige_Random { get; set; } = false;
                public static bool Unlocker_Name_Changer { get; set; } = false;
                public static bool Unlocker_Censor_Remover { get; set; } = false;

                // -- string -- \\
                public static string Unlocker_Name_Changer_Name { get; set; } = "";

                // -- int/long -- \\
                public static int Unlocker_Prestige { get; set; } = 9;
                public static int Unlocker_Spoofer_Region_index { get; set; } = 0;
                public static int Unlocker_Spoofer_Rank_Killer_index { get; set; } = 0;
                public static int Unlocker_Spoofer_Rank_Survivor_index { get; set; } = 0;
                public static int Unlocker_Spoofer_Level_level { get; set; } = -1;
                public static int Unlocker_Spoofer_Level_Devotion { get; set; } = -1;
                public static long Unlocker_Spoofer_Currency_cells { get; set; } = -1;
                public static long Unlocker_Spoofer_Currency_shards { get; set; } = -1;
                public static long Unlocker_Spoofer_Currency_bloodpoints { get; set; } = -1;
            }

            internal static class StreamSniperPageSettings
            {
                // -- byte -- \\
                public static byte StreamSnipeversion { get; set; } = 0;

                // -- bool -- \\
                public static bool Stream_Snipe { get; set; } = false;
                public static bool Stream_Sniper_Twitch_live_checker_Steam_Profile { get; set; } = false;
                public static bool Stream_Sniper_Options_Check_Include { get; set; } = false;
                public static bool Stream_Sniper_Options_Check_Exclude { get; set; } = false;
                public static bool Stream_Sniper_Twitch_live_checker_Name { get; set; } = false;
            }

            internal static class SettingsPageSettings
            {
                public static bool DiscordRPC { get; set; } = true;
                public static bool Stream_Sniping_Sound { get; set; } = true;
            }
        }
        internal static class SettingsManager
        {
            // Save settings to JSON file
            public static void SaveSettings()
            {
                if (!Cache.initialized) return;
                JObject settingsObject;
                if(Cache.Settings_Save_Options_Categories_Unlocker && Cache.Settings_Save_Options_Categories_Stream_Sniper && Cache.Settings_Save_Options)
                {
                    settingsObject = new JObject
                    {
                        ["UnlockerPage"] = SerializeStaticClass(typeof(UnlockerPageSettings)),
                        ["StreamSniperPage"] = SerializeStaticClass(typeof(StreamSniperPageSettings)),
                        ["SettingsPage"] = SerializeStaticClass(typeof(SettingsPageSettings))
                    };
                }else if (Cache.Settings_Save_Options_Categories_Unlocker && Cache.Settings_Save_Options)
                {
                    settingsObject = new JObject
                    {
                        ["UnlockerPage"] = SerializeStaticClass(typeof(UnlockerPageSettings)),
                        ["StreamSniperPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.StreamSniperPageSettings)),
                        ["SettingsPage"] = SerializeStaticClass(typeof(SettingsPageSettings))
                    };
                }else if(!Cache.Settings_Save_Options_Categories_Unlocker && !Cache.Settings_Save_Options_Categories_Stream_Sniper && Cache.Settings_Save_Options)
                {
                    settingsObject = new JObject
                    {
                        ["UnlockerPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.UnlockerPageSettings)),
                        ["StreamSniperPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.StreamSniperPageSettings)),
                        ["SettingsPage"] = SerializeStaticClass(typeof(SettingsPageSettings))
                    };
                }
                else if(Cache.Settings_Save_Options_Categories_Stream_Sniper && Cache.Settings_Save_Options)
                {
                    settingsObject = new JObject
                    {
                        ["UnlockerPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.UnlockerPageSettings)),
                        ["StreamSniperPage"] = SerializeStaticClass(typeof(StreamSniperPageSettings)),
                        ["SettingsPage"] = SerializeStaticClass(typeof(SettingsPageSettings))
                    };
                }
                else
                {
                    settingsObject = new JObject
                    {
                        ["UnlockerPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.UnlockerPageSettings)),
                        ["StreamSniperPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.StreamSniperPageSettings)),
                        ["SettingsPage"] = SerializeStaticClass(typeof(SettingsPageSettings))
                    };
                }
                

                File.WriteAllText(Cache.settings_file, settingsObject.ToString(Formatting.Indented));
            }

            // Load settings from JSON file
            public static void LoadSettings()
            {
                if (!File.Exists(Cache.settings_file))
                    return;
                try
                {
                    string json = File.ReadAllText(Cache.settings_file);
                    var settingsObject = JObject.Parse(json);

                    // Deserialize each settings page
                    if (settingsObject["UnlockerPage"] != null)
                    {
                        DeserializeStaticClass(typeof(UnlockerPageSettings), (JObject)settingsObject["UnlockerPage"]);
                    }

                    if (settingsObject["StreamSniperPage"] != null)
                    {
                        DeserializeStaticClass(typeof(StreamSniperPageSettings), (JObject)settingsObject["StreamSniperPage"]);
                    }

                    if (settingsObject["SettingsPage"] != null)
                    {
                        DeserializeStaticClass(typeof(SettingsPageSettings), (JObject)settingsObject["SettingsPage"]);
                    }

                    // Synchronize settings
                    SynchronizeSettings(settingsObject);
                }
                catch (Exception)
                {

                }
                
            }

            // Serialize static class properties to JObject
            private static JObject SerializeStaticClass(Type staticClassType)
            {
                var jObject = new JObject();
                var properties = staticClassType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                foreach (var prop in properties)
                {
                    object value = prop.GetValue(null);
                    jObject[prop.Name] = JToken.FromObject(value);
                }

                return jObject;
            }

            // Deserialize JObject to static class properties
            private static void DeserializeStaticClass(Type staticClassType, JObject jObject)
            {
                var properties = staticClassType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                foreach (var prop in properties)
                {
                    if (jObject[prop.Name] != null)
                    {
                        var value = jObject[prop.Name].ToObject(prop.PropertyType);
                        prop.SetValue(null, value);
                    }
                }
            }

            // Synchronize settings (add missing keys, remove extra keys)
            private static void SynchronizeSettings(JObject settingsObject)
            {
                var defaultSettingsObject = new JObject
                {
                    ["UnlockerPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.UnlockerPageSettings)),
                    ["StreamSniperPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.StreamSniperPageSettings)),
                    ["SettingsPage"] = SerializeStaticClass(typeof(DefaultSettingsCache.SettingsPageSettings))
                };

                // Merge settings with defaults, but keep user-specific values
                settingsObject.Merge(defaultSettingsObject, new JsonMergeSettings
                {
                    MergeArrayHandling = MergeArrayHandling.Merge, // Merge arrays if needed
                    MergeNullValueHandling = MergeNullValueHandling.Ignore // Don't overwrite non-null user values with nulls
                });

                //RemoveExtraKeys(settingsObject, defaultSettingsObject);

                File.WriteAllText(Cache.settings_file, settingsObject.ToString(Formatting.Indented));
            }

            // Helper method to remove extra keys
            private static void RemoveExtraKeys(JObject currentSettings, JObject defaultSettings)
            {
                foreach (var property in currentSettings.Properties().ToList())
                {
                    if (defaultSettings[property.Name] == null)
                    {
                        property.Remove();
                    }
                    else if (property.Value.Type == JTokenType.Object)
                    {
                        RemoveExtraKeys((JObject)property.Value, (JObject)defaultSettings[property.Name]);
                    }
                }
            }

            // Method to get all settings as an object
            public static SettingsSnapshot GetSettingsSnapshot()
            {
                return new SettingsSnapshot
                {
                    UnlockerPage = typeof(UnlockerPageSettings),
                    StreamSniperPage = typeof(StreamSniperPageSettings),
                    SettingsPage = typeof(SettingsPageSettings)
                };
            }

            // Snapshot class to hold current settings
            public class SettingsSnapshot
            {
                public Type UnlockerPage { get; set; }
                public Type StreamSniperPage { get; set; }
                public Type SettingsPage { get; set; }
            }
        }

        internal class Twitch
        {
            public static List<string> UsernameFinder(string username)
            {
                string tryingemtpy = Regex.Replace(username, @"[^a-zA-Z0-9]", "");
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(tryingemtpy))
                {
                    return null;
                }

                var patterns = new List<string>
                {
                    "TV/YT",
                    "TTV/YT",
                    "TV/YOUTUBE",
                    "TTV/YOUTUBE",
                    "YT",
                    "YT/TV",
                    "YOUTUBE/TV",
                    "YT/TTV",
                    "YOUTUBE/TTV",
                    "YOUTUBE",
                    "TTV",
                    "TV",
                    ".TV",
                    ".YT",
                    ".YOUTUBE",
                    ".TTV",
                    "TWITCH",
                    ".TWITCH",
                    "TWITCH.TV",
                    "TWITCHTV",
                    ".TWITCHTV",
                    "TWITCH.TV/",
                    "TWITCHTV/",
                    "ttv:",
                    "yt:",
                    "twitch:",
                    "youtube:",
                    "youtube.com"
                };
                var extendedPatterns = new List<string>();
                foreach (var pattern in patterns)
                {
                    extendedPatterns.Add("_" + pattern);      // Pattern with "_" before
                    extendedPatterns.Add("_" + pattern + "_"); // Pattern with "_" before and after
                    extendedPatterns.Add(pattern + "_"); // Pattern with "_" after
                }

                List<string> usernames = new List<string>();
                string usernameWithoutSpaces = username.Replace(" ", "");
                string usernameWithUnderscores = username.Replace(" ", "_");
                foreach (var pattern in extendedPatterns)
                {
                    if (usernameWithoutSpaces.Contains(pattern))
                    {
                        usernames.Add(usernameWithoutSpaces.Replace(pattern, "").Replace(".", "").Replace(":", ""));
                    }
                    if (usernameWithUnderscores.Contains(pattern))
                    {
                        usernames.Add(usernameWithUnderscores.Replace(pattern, "").Replace(".", "").Replace(":", ""));
                    }
                }

                usernames.Add(usernameWithoutSpaces);
                usernames.Add(usernameWithUnderscores);

                usernames = usernames.Distinct().Where(u => !string.IsNullOrEmpty(u) && !u.Contains(":") && !u.Contains(".")).ToList();

                usernames = usernames.Select(u => Regex.Replace(u, @"[^a-zA-Z0-9_]", "")).ToList();

                return usernames;
            }

            public static string NormalizeUsername(string username)
            {
                return Regex.Replace(username, @"[^a-zA-Z0-9_\-\s./\\]", "");
            }

            public static async Task<(bool valid, string ClientID)> GetTwitchClientID(string Access_Token)
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Access_Token}");
                        var response = await client.GetAsync("https://id.twitch.tv/oauth2/validate");
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            JObject json = JObject.Parse(content);
                            if (json.ContainsKey("client_id"))
                            {
                                return (true, json["client_id"].ToString());
                            }
                        }
                        else if (response.StatusCode == HttpStatusCode.Unauthorized)
                        {
                            return (false, string.Empty);
                        }
                        response.EnsureSuccessStatusCode();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error occurred: " + ex.Message);
                }
                return (false, string.Empty);
            }

            public static async Task<bool> IsAccessTokenValid()
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Cache.twitch_Access_Token}");

                        var response = await client.GetAsync("https://id.twitch.tv/oauth2/validate");

                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            JObject json = JObject.Parse(content);
                            if (json.ContainsKey("client_id") && json["client_id"].ToString() == Cache.twitch_Client_ID)
                            {
                                return true;
                            }
                            else
                            {
                                System.Windows.Forms.MessageBox.Show("Client ID is different to set Client ID");
                                return false;
                            }
                        }
                        else if (response.StatusCode == HttpStatusCode.Unauthorized)
                        {
                            System.Windows.Forms.MessageBox.Show("Access Token is invalid or expired.");
                            return false;
                        }

                        response.EnsureSuccessStatusCode();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred while validating the Access Token: {ex.Message}");
                }

                return false;
            }
        }
        internal class Requests
        {
            public static string AddFriend(string cloudID)
            {
                string str = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/players/friends/add");
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "POST";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-provider", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    string s = "{\"ids\":[\"" + cloudID + "\"],\"platform\":\"kraken\"}";
                    byte[] bytes = Encoding.UTF8.GetBytes(s);
                    httpWebRequest.ContentLength = (long)bytes.Length;
                    httpWebRequest.GetRequestStream().Write(bytes, 0, bytes.Length);
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        str = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    str = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return str;
            }

            public static string Queue()
            {
                string str = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/queue");
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "POST";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-provider", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    byte[] bytes = Encoding.UTF8.GetBytes(Cache.queueRequest);
                    httpWebRequest.ContentLength = (long)bytes.Length;
                    httpWebRequest.GetRequestStream().Write(bytes, 0, bytes.Length);
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        str = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    str = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return str;
            }

            public static string GetMatchData(string MatchId)
            {
                string str = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/match/" + MatchId);
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "GET";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-provider", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    httpWebRequest.ContentLength = 0L;
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        str = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    str = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return str;
            }

            public static string Queue_Cancel()
            {
                string str = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/queue/cancel");
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "POST";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-provider", Helper.GetPlatformFromHost(Cache.DefaultDomain));
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    httpWebRequest.ContentLength = 0L;
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        str = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    str = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return str;
            }

            public static string GetNicknameByCloudID(string cloudid)
            {
                string nicknameByCloudId = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/playername/byId/" + cloudid);
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "GET";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", "steam");
                    httpWebRequest.Headers.Add("x-kraken-client-provider", "steam");
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    httpWebRequest.ContentLength = 0L;
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        nicknameByCloudId = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    nicknameByCloudId = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return nicknameByCloudId;
            }

            public static string GetSteamByCloudID(string cloudid)
            {
                string steamByCloudId = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/players/" + cloudid + "/provider/provider-id");
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "GET";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", "steam");
                    httpWebRequest.Headers.Add("x-kraken-client-provider", "steam");
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    httpWebRequest.ContentLength = 0L;
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        steamByCloudId = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    steamByCloudId = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return steamByCloudId;
            }

            public static string SearchForUser(string playerName)
            {
                string FoundUsersJson = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/playername/search/crossplatformv2?playerName=" + playerName);
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "GET";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", "grdk");
                    httpWebRequest.Headers.Add("x-kraken-client-provider", "grdk");
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    httpWebRequest.ContentLength = 0L;
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        FoundUsersJson = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    FoundUsersJson = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return FoundUsersJson;
            }

            public static string GetPlayerName()
            {
                string FoundUsersJson = "";
                try
                {
                    HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + Cache.DefaultDomain + "/api/v1/playername");
                    httpWebRequest.Proxy = (IWebProxy)new WebProxy();
                    httpWebRequest.Method = "GET";
                    httpWebRequest.ProtocolVersion = HttpVersion.Version11;
                    httpWebRequest.Host = Cache.DefaultDomain;
                    httpWebRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip");
                    httpWebRequest.Headers.Add("Cookie", "bhvrSession=" + Cache.LastBhvrSession);
                    httpWebRequest.Headers.Add("x-kraken-client-platform", "grdk");
                    httpWebRequest.Headers.Add("x-kraken-client-provider", "grdk");
                    httpWebRequest.Headers.Add("x-kraken-client-resolution", "1920x1080");
                    httpWebRequest.Headers.Add("x-kraken-client-timezone-offset", "-180");
                    httpWebRequest.Headers.Add("x-kraken-client-os", "10.0.22631.1.256.64bit");
                    httpWebRequest.Headers.Add("x-kraken-client-version", Cache.x_kraken_client_version);
                    httpWebRequest.Headers["User-Agent"] = Cache.user_agent;
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                    httpWebRequest.ContentLength = 0L;
                    WebResponse response = httpWebRequest.GetResponse();
                    HttpWebResponse httpWebResponse = (HttpWebResponse)response;
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        FoundUsersJson = new StreamReader(responseStream, Encoding.GetEncoding(httpWebResponse.CharacterSet)).ReadToEnd();
                        responseStream.Close();
                    }
                    response.Close();
                }
                catch (WebException ex)
                {
                    FoundUsersJson = (ex.Response is HttpWebResponse response ? new HttpStatusCode?(response.StatusCode) : new HttpStatusCode?()).ToString();
                }
                return FoundUsersJson;
            }
        }
        

            internal class Certificate
        {
            /// <summary>
            /// Initializes the certificate.
            /// </summary>
            private static void Initialize()
            {
                if (!File.Exists(Cache.cert_file))
                {
                    Cache.certProvider.CreateRootCertificate();
                    Cache.certProvider.WriteRootCertificateAndPrivateKeyToPkcs12File(Cache.cert_file, Cache.rootPassword);
                }
                else
                {
                    Cache.certProvider.ReadRootCertificateAndPrivateKeyFromPkcs12File(Cache.cert_file, Cache.rootPassword);
                }
                Cache.CertInitialized = true;
            }

            /// <summary>
            /// Installs the root certificate.
            /// </summary>
            /// <returns><c>true</c> if the root certificate is installed; otherwise, <c>false</c>.</returns>
            public static bool Install()
            {
                if (!Cache.CertInitialized)
                {
                    Initialize();
                }

                if (!CertMaker.IsRootCertificateTrusted()) return CertMaker.TrustRootCertificate();
                return true;
            }

            /// <summary>
            /// Uninstalls the root certificate.
            /// </summary>
            public static void Uninstall()
            {
                if (CertMaker.rootCertIsTrusted()) CertMaker.ClearCertificateCache(true, out var status);
            }

            public static void ForceUninstall()
            {
                CertMaker.ClearCertificateCache(true, out var _);
            }
        }

    }
}
