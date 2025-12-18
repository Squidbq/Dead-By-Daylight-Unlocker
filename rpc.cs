using System;
using System.Net;
using System.Windows.Forms;
using DiscordRPC;
using Button = DiscordRPC.Button;
 
namespace GhostCosmetics
{
    internal class Rpc
    {
        private static readonly int DiscordPipe = -1;
        // TODO: Replace with your Discord application ID
        private static DiscordRpcClient Client = new DiscordRpcClient("YOUR_DISCORD_CLIENT_ID_HERE", DiscordPipe);

        public static void Init()
        {
            // Check if Cache.RPC is set to true
            if (!Cache.RPC)
            {
                // If Cache.RPC is false, instantly dispose of the client and disable it
                ClearPresence();
                return;
            }
            if (Client.IsDisposed)
            { 
                // TODO: Replace with your Discord application ID
                Client = new DiscordRpcClient("YOUR_DISCORD_CLIENT_ID_HERE", DiscordPipe);
            }
            // Initialize the presence if RPC is enabled
            Presence();
        }

        public static void Presence()
        {
            Client.Initialize();

            var discordAuthName = Account.Username;
            var statePhrase = "User: " + discordAuthName;
            // TODO: Replace with your website URL
            var discordInvite = "https://YOUR_WEBSITE_URL_HERE";

            Client.SetPresence(new RichPresence
            {
                Details = "GhostCosmetics Premium",
                State = statePhrase,
                Timestamps = Timestamps.Now,
                Assets = new Assets
                {
                    LargeImageKey = "ghost",
                    LargeImageText = "GhostCosmetics Premium",
                    SmallImageKey = "warden",
                    SmallImageText = "Safe Unlocker"
                },
                Buttons = new[]
                {
                    new Button { Label = "Buy GC Premium", Url = discordInvite }
                }
            });
        }

        public static void ClearPresence()
        {
            Client.Dispose();
        }
    }
}
