using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Net.Http;
using System.Threading;
using System.Media;
using System.Windows.Forms;
 
namespace GhostCosmetics
{
    internal class StreamSniping
    {
        Launcher launcher;

        public StreamSniping(Launcher launcher)
        {
            this.launcher = launcher;
        }

        
        public void Start()
        {
            Cache.snipeThread = new Thread(new ThreadStart(RunThread));
            Cache.snipeThread.Start();
        }
        
        private void RunThread()
        {
            Task.Run(() => PerformSnipingAsync()).GetAwaiter().GetResult();
        }
        
        public void Reset()
        {
            ResetState();
        }
        
        private void LobbyTableUpdate()
        {
            if (launcher != null)
            {
                launcher.UpdateCurrentLobbyTable();
            }
        }
        
        private async Task PerformSnipingAsync()
        {
            while (!Cache.Closing)
            {
                await Task.Delay(1000);
                if (Cache.JoinLobby)
                {
                    if (Cache.StreamSniping && Cache.Stream_Sniping_Sound)
                    {
                        SoundPlayer soundPlayer = new SoundPlayer(Properties.Resources.Stream_Sniper_Player_Found);
                        soundPlayer.PlaySync();
                    }
                    Cache.JoinLobby = false;
                }
                if (Cache.SetStreamSniping_True)
                {
                    Cache.SetStreamSniping_True = false;
                    Cache.StreamSniping = true;
                }
                else if(Cache.SetStreamSniping_False)
                {
                    Cache.SetStreamSniping_False = false;
                    Cache.StreamSniping = false;
                }
                if (Cache.MakeReset)
                {
                    ResetState();
                    Cache.MakeReset = false;
                }
                if (Cache.Stopping)
                {
                    ResetState();
                    //Pause();
                    Cache.Stopping = false;
                }
                else if (!string.IsNullOrEmpty(Cache.bhvrSession))
                {
                    string queueResponseJson = Helper.Requests.Queue();
                    if (launcher != null)
                    {
                        if (!Cache.WaitForJoiningLobby) launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status("Status: Queuing...");
                    }
                    await ProcessQueueResponse(queueResponseJson);
                }
                else
                {
                    if(launcher != null)
                    {
                        launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status("Status: Wait for Queue");
                    }
                }
            }
        }

        
        private async Task ProcessQueueResponse(string json)
        {
            try
            {
                JObject queueResponse;
                try
                {
                    queueResponse = JObject.Parse(json);
                }
                catch (JsonReaderException e)
                {
                    System.Windows.Forms.MessageBox.Show("Queue Parsing error: " + e.Message);
                    return;
                }

                if (queueResponse == null)
                {
                    System.Windows.Forms.MessageBox.Show("ProcessQueueResponse.(JObject)queueResponse is null");
                    return;
                }

                string status = (string)queueResponse["status"];
                if (status == "MATCHED" || status == "OPENED")
                {
                    Output("ProcessQueueResponse MATCHED-OPENED");
                    Cache.ShouldCancel = false;
                    string matchId = queueResponse["matchData"]["matchId"].ToString();
                    JObject GameRequest = JObject.Parse(Helper.Requests.GetMatchData(matchId));
                    await HandleMatchedQueueResponse(GameRequest, json);
                }
                else if (status == "NONE" || queueResponse["queueData"] == null)
                {
                    if (Helper.Requests.Queue_Cancel().Length > 0)
                    {
                        Cache.queueRequest = Cache.queueRequest.Replace("\"checkOnly\":true", "\"checkOnly\":false");
                        if (launcher != null)
                        {
                            if (Cache.WaitForJoiningLobby) Cache.WaitForJoiningLobby = false;
                            launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status("Status: Starting new queue");
                        }
                        Output("Unknown error occurred, starting new queue");
                    }
                }
                else
                {
                    var queueData = queueResponse["queueData"];
                    if (queueData != null)
                    {
                        string position = queueData["position"]?.ToString();
                        double eta = queueData["ETA"]?.Value<double>() ?? 0;
                        if(launcher != null)
                        {
                            launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_ETA($"ETA: {FormatMilliseconds(eta)}");
                            launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Queue_Position($"Position: {position}");
                        }
                        Output($"Queue position {position} | ETA: {FormatMilliseconds(eta)}");
                        Cache.queueRequest = Cache.queueRequest.Replace("\"checkOnly\":false", "\"checkOnly\":true");
                    }
                    else
                    {
                        //Output("Queue data is missing.");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Something went wrong in lookup thread ({ex.Message}): {json} ||||||||||||||| Stack Trace: {ex.StackTrace}");
                Cache.ShouldCancel = false;
            }
        }

        
        private async Task HandleMatchedQueueResponse(JObject queueResponse, string json)
        {
            JArray sideA = (JArray)queueResponse["sideA"];
            JArray sideB = (JArray)queueResponse["sideB"];
            JArray allPlayers = new JArray();
            allPlayers.Merge(sideA);
            allPlayers.Merge(sideB);

            int KillerCount = (int)queueResponse["props"]["countA"];
            int SurvivorCount = (int)queueResponse["props"]["countB"];
            string matchId = (string)queueResponse["matchId"];

            Cache.currentLobby = new Lobby(KillerCount, SurvivorCount, matchId);
            int totalPlayerCount = KillerCount + SurvivorCount;
            for (int i = 0; i < sideA.Count; i++)
            {
                string playerId = (string)sideA[i];
                Cache.currentLobby.Killers[i] = new Killer
                {
                    PlayerID = playerId
                };
            }
            for (int i = 0; i < sideB.Count; i++)
            {
                string playerId = (string)sideB[i];
                Cache.currentLobby.Survivors[i] = new Survivor
                {
                    PlayerID = playerId
                };
            }
            if (launcher != null)
            {
                if (Cache.WaitForJoiningLobby) launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status("Status: Match found!");
                launcher.UpdateCurrentLobbyTable();
            }
            Output($"Match found {matchId} players {allPlayers.Count}");
            Output("Lobby count:" + allPlayers.Count().ToString() + "/" + totalPlayerCount);

            List<Player> includeList = Helper.IncludeExcludeList.Include.Get();
            List<Player> excludeList = Helper.IncludeExcludeList.Exclude.Get();
            foreach (JToken player in allPlayers)
            {
                string playerId = (string)player;
                JObject playerInfo = JObject.Parse(Helper.Requests.GetNicknameByCloudID(playerId));
                string playerName = (string)playerInfo["playerName"];
                string steamID = "";

                if (playerInfo["providerPlayerNames"] != null && playerInfo["providerPlayerNames"]["steam"] != null)
                {
                    string steamInfo = Helper.Requests.GetSteamByCloudID(playerId);
                    if (steamInfo.Contains("\"providerId\":"))
                    {
                        steamID = (string)JObject.Parse(steamInfo)["providerId"];
                    }
                }
                
                if (Cache.currentLobby.Killers.Any(k => k.PlayerID == playerId))
                {
                    var killer = Cache.currentLobby.Killers.First(k => k.PlayerID == playerId);
                    killer.PlayerName = string.IsNullOrEmpty(playerName) ? "" : playerName;
                    killer.SteamID = string.IsNullOrEmpty(steamID) ? "" : steamID;
                }
                else if (Cache.currentLobby.Survivors.Any(s => s.PlayerID == playerId))
                {
                    var survivor = Cache.currentLobby.Survivors.First(s => s.PlayerID == playerId);
                    survivor.PlayerName = string.IsNullOrEmpty(playerName) ? "" : playerName;
                    survivor.SteamID = string.IsNullOrEmpty(steamID) ? "" : steamID;
                }
                LobbyTableUpdate();
                
                Cache.tasks.Add(HandlePlayerFound(playerId, playerName, steamID, queueResponse, json, excludeList, includeList));
            }

            bool[] results = await Task.WhenAll(Cache.tasks);
            Cache.tasks.Clear();

            foreach (Killer killer in Cache.currentLobby.Killers)
            {
                Output("Killer:");
                Output("Playername: " + killer.PlayerName);
                Output("SteamID: " + killer.SteamID);
                Output("PlayerID: " + killer.PlayerID);
                Output("|||||||||||||||||||||||||||||||||||");
                Helper.PlayerHistory.Add(killer.PlayerName, killer.PlayerID, killer.SteamID, matchId, killer.Links);
            }

            foreach (Survivor survivor in Cache.currentLobby.Survivors)
            {
                Output("Survivor:");
                Output("Playername: " + survivor.PlayerName);
                Output("SteamID: " + survivor.SteamID);
                Output("PlayerID: " + survivor.PlayerID);
                Output("|||||||||||||||||||||||||||||||||||");
                Helper.PlayerHistory.Add(survivor.PlayerName, survivor.PlayerID, survivor.SteamID, matchId, survivor.Links);
            }

            LobbyTableUpdate();
            

            if (results.Contains(true))
            {
                Cache.TargetFound = true;
            }
            else
            {
                Cache.TargetFound = false;
            }
            
            if (!Cache.ShouldCancel)
            {
                if (!Cache.TargetFound)
                {
                    if (Helper.Requests.Queue_Cancel().Length > 0)
                    {
                        Cache.queueRequest = Cache.queueRequest.Replace("\"checkOnly\":true", "\"checkOnly\":false");
                        if (Cache.WaitOthersForMatch.Length == 0)
                        {
                            if(Cache.WaitForJoiningLobby) Cache.WaitForJoiningLobby = false;
                            if (launcher != null)
                            {
                                launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status("Status: New Queue");
                            }
                            Output("starting new queue");
                            Cache.ShouldCancel = true;
                        }
                    }
                }
            }
        }
        
        // a function that writes to a file called log.txt
        public void Output(string text)
        {
            if(Cache.Debug) File.AppendAllText("log.txt", text + Environment.NewLine);
        }

        private async Task<bool> HandlePlayerFound(string playerId, string playerName, string steamID, JObject queueResponse, string json, List<Player> excludeList, List<Player> includeList)
        {
            bool targetFoundLocally = false;
            bool nosnipe = false;
            Survivor svivor = null;
            Killer kller = null;
            string playernamerequest = Helper.Requests.GetPlayerName();
            JObject playerInfo = JObject.Parse(playernamerequest);
            if (playerInfo["userId"].ToString() == playerId) nosnipe = true;
            if (Cache.currentLobby.Killers.Any(k => k.PlayerID == playerId))
            {
                kller = Cache.currentLobby.Killers.First(k => k.PlayerID == playerId);
            }
            else if (Cache.currentLobby.Survivors.Any(s => s.PlayerID == playerId))
            {
                svivor = Cache.currentLobby.Survivors.First(s => s.PlayerID == playerId);
            }
            
            if (!Cache.StreamSniping)
            {
                targetFoundLocally = true;
                nosnipe = true;
            }

            if (!targetFoundLocally && !string.IsNullOrEmpty(steamID) && Cache.Stream_Sniper_Twitch_live_checker_Steam_Profile)
            {
                string url = "https://steamcommunity.com/profiles/" + steamID + "/";
                var links = await CheckForLinksAsync(url, Cache.SearchLink);

                if (links.Count > 0)
                {
                    HashSet<string> uniqueLinks = new HashSet<string>(links);
                    Output("Links found:");
                    int linkCount = uniqueLinks.Count;
                    if(svivor != null)
                    {
                        svivor.Links = new string[linkCount];
                    }
                    else
                    {
                        kller.Links = new string[linkCount];
                    }
                    int index = 0;
                    foreach (var link in uniqueLinks)
                    {
                        string formattedLink = EnsureUrl(link);
                        if(svivor != null)
                        {
                            svivor.Links[index] = formattedLink;
                        }
                        else
                        {
                            kller.Links[index] = formattedLink;
                        }
                        bool isLive = false;
                        if(Cache.StreamSnipeversion == 0)
                        {
                            isLive = await IsChannelLive(formattedLink);
                        }
                        else
                        {
                            bool valid = await Helper.Twitch.IsAccessTokenValid();
                            if (!valid)
                            {
                                Cache.StreamSnipeversion = 0;
                                if (launcher != null)
                                {
                                    launcher.SetTwitchSnipingVersion(0);
                                }
                                isLive = await IsChannelLive(formattedLink);
                            }
                            else
                            {
                                (isLive,_ )= await IsStreamLiveAPI(formattedLink);
                            }
                        }

                        Output($"Live: {isLive} | Link: {formattedLink}");

                        if (isLive)
                        {
                            targetFoundLocally = true;
                            break;
                        }
                        index++;
                    }
                }
                else
                {
                    Output("No links found.");
                }
            }

            if (!targetFoundLocally && Cache.Stream_Sniper_Twitch_live_checker_Name)
            {
                string plname = playerName.Split('#')[0];
                string normalizedPlayerName = Helper.Twitch.NormalizeUsername(plname);
                List<string> fList = Helper.Twitch.UsernameFinder(normalizedPlayerName);
                if (fList != null)
                {
                    if (svivor != null)
                    {
                        svivor.Links = new string[fList.Count];
                    }
                    else
                    {
                        kller.Links = new string[fList.Count];
                    }
                    int index = 0;
                    foreach(string foundPlayer in fList)
                    {
                        string formattedLink = EnsureUrl("https://twitch.tv/" + foundPlayer);
                        
                        bool isLive = false;
                        if (Cache.StreamSnipeversion == 0)
                        {
                            isLive = await IsChannelLive(formattedLink);
                        }
                        else
                        {
                            bool valid = await Helper.Twitch.IsAccessTokenValid();
                            if (!valid)
                            {
                                Cache.StreamSnipeversion = 0;
                                if (launcher != null)
                                {
                                    launcher.SetTwitchSnipingVersion(0);
                                }
                                isLive = await IsChannelLive(formattedLink);
                            }
                            else
                            {
                                (isLive, _) = await IsStreamLiveAPI(formattedLink);
                            }
                        }

                        Output($"Live: {isLive} | Link: {formattedLink}");

                        if (isLive)
                        {
                            if (svivor != null)
                            {
                                svivor.Links[index] = formattedLink;
                            }
                            else
                            {
                                kller.Links[index] = formattedLink;
                            }
                            targetFoundLocally = true;
                            break;
                        }
                        index++;
                    }
                }
            }

            if ((Cache.Stream_Sniper_Options_Check_Include || Cache.Stream_Sniper_Options_Check_Exclude) && Cache.StreamSniping)
            {
                targetFoundLocally = CompareWithKeywords(playerId, playerName, steamID, targetFoundLocally, excludeList, includeList);
            }

            if (targetFoundLocally)
            {
                if (!nosnipe)
                {
                    if (kller != null)
                    {
                        kller.Found = true;
                    }
                    else
                    {
                        svivor.Found = true;
                    }
                }
                LobbyTableUpdate();
                if (queueResponse["customData"]["SessionSettings"] != null)
                {
                    Cache.TargetQueueData = json;
                    return true;
                }
                if (launcher != null)
                {
                    launcher.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status("Status: Wating to join");
                    Cache.WaitForJoiningLobby = true;
                }
                Cache.ShouldCancel = true;
                return true;
            }
            else
            {
                if(Cache.WaitForJoiningLobby) Cache.WaitForJoiningLobby = false;
            }

            return false;
        }

        
        private bool CompareWithKeywords(string cloudID, string playerName, string steamID, bool targetFoundLocally, List<Player> excludeList, List<Player> includeList)
        {
            // Convert inputs to lowercase once
            string lowerCloudID = cloudID.ToLower();
            string lowerPlayerName = playerName.ToLower();
            string lowerSteamID = steamID.ToLower();

            if (targetFoundLocally && Cache.Stream_Sniper_Options_Check_Exclude)
            {

                foreach (Player player in excludeList)
                {
                    bool exclude = false;

                    if (!string.IsNullOrEmpty(player.CloudId) && player.CloudId == lowerCloudID)
                    {
                        exclude = true;
                    }
                    if (!string.IsNullOrEmpty(player.PlayerName) && lowerPlayerName.Contains(player.PlayerName))
                    {
                        exclude = true;
                    }
                    if (!string.IsNullOrEmpty(player.SteamId) && player.SteamId == lowerSteamID)
                    {
                        exclude = true;
                    }

                    if (exclude)
                    {
                        Cache.ShouldCancel = true;
                        Output($"EXCLUDED: {lowerCloudID} | {lowerPlayerName} | {lowerSteamID}");
                        return false;
                    }
                }
                return true;
            }
            else if(Cache.Stream_Sniper_Options_Check_Include && Cache.Stream_Sniper_Options_Check_Exclude && !targetFoundLocally)
            {
                foreach (Player player in includeList)
                {
                    bool include = false;

                    if (!string.IsNullOrEmpty(player.CloudId) && player.CloudId == lowerCloudID)
                    {
                        include = true;
                    }
                    if (!string.IsNullOrEmpty(player.PlayerName) && lowerPlayerName.Contains(player.PlayerName))
                    {
                        include = true;
                    }
                    if (!string.IsNullOrEmpty(player.SteamId) && player.SteamId == lowerSteamID)
                    {
                        include = true;
                    }

                    if (include)
                    {
                        Cache.ShouldCancel = false;

                        foreach (Player excludedplayer in excludeList)
                        {
                            bool exclude = false;

                            if (!string.IsNullOrEmpty(excludedplayer.CloudId) && excludedplayer.CloudId == lowerCloudID)
                            {
                                exclude = true;
                            }
                            if (!string.IsNullOrEmpty(excludedplayer.PlayerName) && lowerPlayerName.Contains(excludedplayer.PlayerName))
                            {
                                exclude = true;
                            }
                            if (!string.IsNullOrEmpty(excludedplayer.SteamId) && excludedplayer.SteamId == lowerSteamID)
                            {
                                exclude = true;
                            }

                            if (exclude)
                            {
                                Cache.ShouldCancel = true;
                                return false;
                            }
                        }

                        if (!Cache.ShouldCancel)
                        {
                            return true;
                        }
                    }
                }
            }
            else if(!targetFoundLocally && Cache.Stream_Sniper_Options_Check_Include)
            {
                foreach (Player player in includeList)
                {
                    bool include = false;

                    if (!string.IsNullOrEmpty(player.CloudId) && player.CloudId == lowerCloudID)
                    {
                        include = true;
                    }
                    if (!string.IsNullOrEmpty(player.PlayerName) && lowerPlayerName.Contains(player.PlayerName))
                    {
                        include = true;
                    }
                    if (!string.IsNullOrEmpty(player.SteamId) && player.SteamId == lowerSteamID)
                    {
                        include = true;
                    }

                    if (include)
                    {
                        Cache.ShouldCancel = false;
                        return true;
                    }
                }
            }
            else if (targetFoundLocally)
            {
                return true;
            }
            return false;
        }
        
        static async Task<bool> IsChannelLive(string streamerLogin)
        {
            try
            {
                if (streamerLogin.StartsWith("https://www.twitch.tv/") || streamerLogin.StartsWith("http://www.twitch.tv/"))
                {
                    var uri = new Uri(streamerLogin);
                    streamerLogin = uri.AbsolutePath.Trim('/');
                }
                else
                {
                    return false;
                }
                using (var client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync($"https://www.twitch.tv/{streamerLogin}");
                    string responseText = await response.Content.ReadAsStringAsync();

                    return responseText.Contains("isLiveBroadcast");
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error occurred (isChannelLive): " + ex.Message);
            }
            return false;
        }

        
        public async Task<(bool live, string link)> IsStreamLiveAPI(string streamerLogin)
        {
            string link = streamerLogin;
            try
            {
                if (streamerLogin.StartsWith("https://www.twitch.tv/") || streamerLogin.StartsWith("http://www.twitch.tv/"))
                {
                    var uri = new Uri(streamerLogin);
                    streamerLogin = uri.AbsolutePath.Trim('/');
                }
                else
                {
                    return (false, string.Empty);
                }

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Client-ID", Cache.twitch_Client_ID);
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Cache.twitch_Access_Token}");

                    var response = await client.GetAsync($"https://api.twitch.tv/helix/streams?user_login={streamerLogin}");
                    var content = await response.Content.ReadAsStringAsync();
                    // Console.WriteLine(content);
                    if (JObject.Parse(content).ContainsKey("data"))
                    {
                        return (content.Contains("\"type\":\"live\""), link);
                    }
                }
            }
            catch (Exception)
            {
            }

            return (false, string.Empty);
        }
        
        static string EnsureUrl(string input)
        {
            string pattern = @"^(http://|https://)";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);

            if (!regex.IsMatch(input))
            {
                input = "https://" + input;
            }
            else if (input.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                input = "https://" + input.Substring("http://".Length);
            }

            return input;
        }
        
        private async Task<List<string>> CheckForLinksAsync(string url, string searchLink)
        {
            List<string> foundLinks = new List<string>();

            try
            {
                // Create an HttpWebRequest
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";

                // Get the response
                using (WebResponse response = await request.GetResponseAsync())
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            // Read the HTML content
                            string htmlContent = await reader.ReadToEndAsync();

                            // Find all links manually
                            foundLinks = ExtractLinks(htmlContent, searchLink);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return foundLinks;
        }

        
        private List<string> ExtractLinks(string htmlContent, string searchLink)
        {
            List<string> links = new List<string>();
            string searchPattern = "href=\"";
            int index = 0;

            while ((index = htmlContent.IndexOf(searchPattern, index)) != -1)
            {
                index += searchPattern.Length;
                int endIndex = htmlContent.IndexOf("\"", index);
                if (endIndex == -1)
                {
                    break;
                }

                string hrefValue = htmlContent.Substring(index, endIndex - index);

                // Remove protocol if present
                if (hrefValue.StartsWith("https://steamcommunity.com/linkfilter/?u="))
                {
                    string encodedUrl = hrefValue.Substring("https://steamcommunity.com/linkfilter/?u=".Length);
                    hrefValue = WebUtility.UrlDecode(encodedUrl);
                }
                else if (hrefValue.StartsWith("https://steamcommunity.com:/linkfilter/?url="))
                {
                    string encodedUrl = hrefValue.Substring("https://steamcommunity.com:/linkfilter/?url=".Length);
                    hrefValue = WebUtility.UrlDecode(encodedUrl);
                }

                hrefValue = RemoveProtocol(hrefValue);
                
                if (hrefValue.Contains(searchLink))
                {
                    links.Add(hrefValue);
                    break;
                }
            }

            return links;
        }
        
        static string RemoveProtocol(string url)
        {
            if (url.StartsWith("http://"))
            {
                return url.Substring("http://".Length);
            }
            else if (url.StartsWith("https://"))
            {
                return url.Substring("https://".Length);
            }
            else if (url.StartsWith("http://www."))
            {
                return url.Substring("http://www.".Length);
            }
            else if (url.StartsWith("https://www."))
            {
                return url.Substring("https://www.".Length);
            }
            else if (url.StartsWith("www."))
            {
                return url.Substring("www.".Length);
            }
            return url;
        }
        
        static string FormatMilliseconds(double milliseconds)
        {

            TimeSpan timeSpan = TimeSpan.FromMilliseconds(milliseconds);


            int hours = timeSpan.Hours;
            int minutes = timeSpan.Minutes;
            double seconds = timeSpan.Seconds + timeSpan.Milliseconds / 1000.0;


            string formattedTime = "";

            if (hours > 0)
            {
                formattedTime += $"{hours} h ";
            }

            if (minutes > 0 || hours > 0)
            {
                formattedTime += $"{minutes} m ";
            }

            if (seconds > 0 || formattedTime == "")
            {
                formattedTime += $"{seconds:F2} s";
            }


            return formattedTime.Trim();
        }
        
        private void ResetState()
        {
            Cache.bhvrSession = "";
            //Cache.LastBhvrSession = "";
            Cache.queueRequest = "";
            Cache.queueResponse = "";
            Cache.TargetQueueData = "";
            Cache.WaitOthersForMatch = "";
            Cache.TargetFound = false;
            Cache.ShouldCancel = false;
            Cache.tasks = new List<Task<bool>>();
            Cache.lastLobby = Cache.currentLobby;
            Cache.currentLobby = null;
        }
    }
}
