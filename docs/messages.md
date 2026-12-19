# Messages

[← Back to README](../README.md) · [Getting Started](getting-started.md) · [Configuration](configuration.md) · **Messages** · [Panorama](panorama.md) · [Examples](examples.md)

Everything about writing the text of your ads, welcome and join/leave messages.

- [Variables](#variables)
- [Colors](#colors)
- [Line breaks](#line-breaks)
- [Multiple languages](#multiple-languages)
- [Display types](#display-types)

## Variables
Write a variable inside your message and the plugin replaces it with the real value when the message is sent.

| Variable | Replaced with | Example |
|---|---|---|
| `{prefix}` | Your `Prefix` | `[AutomaticAds]` |
| `{hostname}` | Server name | `My CS2 Server` |
| `{ip}` | Server IP and port | `192.168.1.100:27015` |
| `{port}` | Server port | `27015` |
| `{map}` | Current map | `de_dust2` |
| `{time}` | Server time | `14:30` |
| `{date}` | Server date | `2026-01-15` |
| `{players}` | Players online | `16` |
| `{maxplayers}` | Server slots | `32` |
| `{admincount}` | Admins online (players with `AdminFlag`) | `2` |
| `{adminnames}` | Names of the admins online | `Admin1, Admin2` |

Player variables describe the player who sees the message. In join and leave messages they describe the player who joins or leaves.

| Variable | Replaced with | Example |
|---|---|---|
| `{playername}` | Player's name | `Player` |
| `{id64}` | Player's SteamID64 | `76561198000000000` |
| `{country}` | Player's country | `Uruguay` |
| `{country_code}` | Player's country code | `UY` |

> [!TIP]
> Write variables exactly as shown, in lowercase and with the braces: `{playername}`, not `{PlayerName}`.

## Colors
Put a color before the text you want to paint. Colors work in `Chat` messages and in `Prefix`. They are CounterStrikeSharp's standard color names and are not case-sensitive (`{Red}`, `{RED}` and `{red}` are the same).

`{Default}` `{White}` `{Red}` `{LightRed}` `{DarkRed}` `{Green}` `{Lime}` `{Olive}` `{Blue}` `{LightBlue}` `{DarkBlue}` `{BlueGrey}` `{Yellow}` `{LightYellow}` `{Gold}` `{Orange}` `{Purple}` `{LightPurple}` `{Magenta}` `{Grey}` `{Silver}`

```json
{ "Message": "{prefix} {Red}Restart in {Yellow}5 minutes{White}, finish your round!" }
```

## Line breaks
Use `\n` to split a chat message into several lines:

```json
{ "Message": "{prefix} {Green}Server rules:\n{White}1. No cheating\n{White}2. Be respectful" }
```

## Multiple languages
Instead of a single text, `Message`, `JoinMessage` and `LeaveMessage` accept one text per language:

```json
{
  "Message": {
    "en": "{prefix} {White}Join our {Green}Discord{White}!",
    "es": "{prefix} {White}¡Únete a nuestro {Green}Discord{White}!",
    "pt": "{prefix} {White}Entre no nosso {Green}Discord{White}!"
  }
}
```

**How the language is chosen**
1. The plugin detects the player's country from their IP (using the included GeoLite2 database) and picks that country's main language. A player from Brazil gets `pt`, one from Spain gets `es`.
2. If your message has that language, the player sees it.
3. If not, they see the `Language.Default` version.
4. If there is no `Language.Default` version either, they see the first language in the list.

If the country cannot be detected, `Language.Default` is used instead of step 1. Countries whose main language is English, and countries the plugin does not know, get `en`.

Use two-letter language codes: `en`, `es`, `pt`, `fr`, `de`, `ru`, `pl`, `tr`, `zh`...

> [!TIP]
> Always include a version in your `Language.Default`. It is the fallback for every player whose language you did not write.

Set `"Language": { "Enabled": false }` to skip the detection and always use `Language.Default`.

## Display types
Choose where an ad appears with `DisplayType`:

| Type | Where it appears | Good for |
|---|---|---|
| `Chat` (default) | Chat | Most ads |
| `Center` | Plain text in the center of the screen | Short alerts |
| `CenterHtml` | Center of the screen, with HTML styling | Eye-catching announcements |
| `Panorama` | A notification card in the position you choose | Polished notifications. Players need the [layout addon](panorama.md) |

### Chat
```json
{ "Message": "{prefix} {Blue}Welcome to our server!" }
```

### Center
```json
{ "Message": "Server restart in 5 minutes!", "DisplayType": "Center" }
```

### CenterHtml
Uses HTML instead of color codes. It stays on screen for the ad's `DisplayTime`, or `CenterHtml.DisplayTime` when the ad has none.

```json
{
  "Message": "<font class='fontSize-l' color='red'>IMPORTANT</font><br><font color='white'>Server rules apply!</font>",
  "DisplayType": "CenterHtml",
  "DisplayTime": 8
}
```

### Panorama
A card with an optional title, the message and a progress bar. Colors are removed; the card uses its theme and accent. See [Panorama](panorama.md) for the options and how players get the layout.

```json
{ "Message": "Join our Discord: discord.gg/example", "Title": "Community", "DisplayType": "Panorama", "Position": "BottomLeft" }
```
