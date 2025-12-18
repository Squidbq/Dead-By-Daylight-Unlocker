# Dead By Daylight Unlocker

A Windows Forms application for Dead By Daylight that demonstrates various network interception and game modification techniques. This project is intended for **educational purposes only** to show how HTTP/HTTPS proxying, API response modification, and game client manipulation can work.

**Note**: This project was also known as **Ghost Cosmetics Premium** (GCP) in its original form.

**⚠️ Important Note**: This project is largely outdated and many features no longer work properly. The game has received numerous updates and patches that have broken or disabled most functionality. Stream sniping, in particular, has been patched by the developers. This repository is kept for educational and historical purposes.

## ⚠️ Disclaimer

**This software is provided for educational and research purposes only.** 

- Use of this software may violate the Terms of Service of Dead By Daylight
- The authors and contributors are not responsible for any consequences resulting from the use of this software
- Use at your own risk
- This project is not affiliated with, endorsed by, or associated with Behaviour Interactive or Dead By Daylight
- **Most features are broken or patched - this is primarily a code reference**

## Features (What It Could Do)

This application was designed to demonstrate various game modification techniques through network interception. Here's what it attempted to do:

### Cosmetic Unlocker
- **Full Inventory Unlock**: Attempted to unlock all cosmetics, characters, and items in the game
- **DLC-Only Mode**: Option to unlock only DLC content
- **Prestige Modification**: Set prestige levels for characters (fixed or random)
- **Unlink Sets**: Separate linked cosmetic sets
- **Special Events**: Bypass special event restrictions
- **Killswitch Bypass**: Attempt to bypass item killswitches
- **Bloodweb Modification**: Customize bloodweb progression

### Spoofing Features
- **Region Spoofing**: Change your displayed region to match different servers
- **Currency Spoofing**: Modify displayed amounts of:
  - Cells
  - Bloodpoints
  - Iridescent Shards
- **Level Spoofing**: Change your displayed level and devotion
- **Rank Spoofing**: Modify your displayed rank for both Killer and Survivor

### Player Customization
- **Name Changer**: Modify your displayed in-game name
- **Censor Remover**: Attempt to bypass Xbox Live name censorship

### Stream Sniping Tools (Patched)
- **Player Search**: Search for players by username across platforms
- **Lobby Information**: View detailed information about players in your current lobby
- **Include/Exclude Lists**: Maintain lists of players to target or avoid
- **Twitch Integration**: 
  - Check if players are streaming on Twitch
  - Find Twitch channels by player name
  - Link Steam profiles to Twitch accounts
- **Queue Manipulation**: Attempt to match with specific players (patched)
- **Player History**: Track players you've encountered in matches
- **Sound Notifications**: Audio alerts when target players are found

### Utility Features
- **Game Logs Blocking**: Block analytics and telemetry from being sent to game servers
- **Discord Rich Presence**: Display game status on Discord
- **Settings Persistence**: Save and load configuration settings
- **Friend Request System**: Send friend requests via Cloud ID

## How It Works

This application uses FiddlerCore to intercept and modify HTTP/HTTPS traffic between the Dead By Daylight client and game servers. It acts as a local proxy, allowing for real-time modification of API responses and requests. The application installs a root certificate to decrypt HTTPS traffic and modifies responses before they reach the game client.

## Current Status

**This project is no longer actively maintained and most features are broken.**

- Stream sniping functionality has been patched by the game developers
- Many unlocker features no longer work due to server-side validation
- The game's anti-cheat and security measures have been improved
- API endpoints and data structures have changed significantly

This codebase is preserved for educational purposes to demonstrate:
- Network traffic interception techniques
- HTTP/HTTPS proxy implementation
- API response modification
- Game client manipulation concepts
- Windows Forms application development

## Technical Details

- Built with .NET 8.0 and Windows Forms
- Uses FiddlerCore for network interception
- Implements SSL/TLS certificate management for HTTPS interception
- Discord Rich Presence integration via DiscordRPC
- Twitch API integration for stream checking
- JSON manipulation for API response modification

## Legal Notice

This software is provided as-is for educational purposes. Modifying game clients or intercepting network traffic may violate:

- Dead By Daylight's Terms of Service
- Local laws regarding computer fraud and abuse
- Digital Millennium Copyright Act (DMCA) provisions

Users are solely responsible for ensuring their use of this software complies with all applicable laws and terms of service.

---

**Remember**: This tool is for educational purposes only. Always respect game developers' terms of service and use responsibly. Most features don't work anymore anyway, so you're better off learning from the code rather than trying to use it.

