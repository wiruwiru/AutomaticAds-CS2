# Messages

[← Back to README](../README.md) · [Getting Started](getting-started.md) · [Configuration](configuration.md) · **Messages** · [Examples](examples.md)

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
| `{prefix}` | Your `ChatPrefix` | `[AutomaticAds]` |
| `{playername}` | Name of the player who sees the message | `Player` |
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

Only in join and leave messages:

| Variable | Replaced with | Example |
|---|---|---|
| `{id64}` | Player's SteamID64 | `76561198000000000` |
| `{country}` | Player's country | `Uruguay` |
| `{country_code}` | Player's country code | `UY` |

> [!TIP]
> Write variables exactly as shown, in lowercase and with the braces: `{playername}`, not `{PlayerName}`.

## Colors
Put a color before the text you want to paint. Colors work in `Chat` messages and in `ChatPrefix`.

`{WHITE}` `{RED}` `{LIGHT_RED}` `{DARK_RED}` `{GREEN}` `{LIME}` `{OLIVE}` `{BLUE}` `{LIGHT_BLUE}` `{DARK_BLUE}` `{BLUE_GREY}` `{YELLOW}` `{LIGHT_YELLOW}` `{GOLD}` `{ORANGE}` `{PURPLE}` `{LIGHT_PURPLE}` `{MAGENTA}` `{GREY}` `{SILVER}` `{NORMAL}`

```json
{ "message": "{prefix} {RED}Restart in {YELLOW}5 minutes{WHITE}, finish your round!" }
```

## Line breaks
Use `\n` to split a chat message into several lines:

```json
{ "message": "{prefix} {GREEN}Server rules:\n{WHITE}1. No cheating\n{WHITE}2. Be respectful" }
```

## Multiple languages
Instead of a single text, `message`, `WelcomeMessage`, `JoinMessage` and `LeaveMessage` accept one text per language:

```json
{
  "message": {
    "en": "{prefix} {WHITE}Join our {GREEN}Discord{WHITE}!",
    "es": "{prefix} {WHITE}¡Únete a nuestro {GREEN}Discord{WHITE}!",
    "pt": "{prefix} {WHITE}Entre no nosso {GREEN}Discord{WHITE}!"
  }
}
```

**How the language is chosen**
1. The plugin detects the player's country from their IP (using the included GeoLite2 database) and picks that country's main language. A player from Brazil gets `pt`, one from Spain gets `es`.
2. If your message has that language, the player sees it.
3. If not, they see the `en` version.
4. If there is no `en` version either, they see the first language in the list.

If the country cannot be detected, `DefaultLanguage` is used instead of step 1.

Use two-letter language codes: `en`, `es`, `pt`, `fr`, `de`, `ru`, `pl`, `tr`, `zh`...

> [!TIP]
> Always include an `en` version. It is the fallback for every player whose language you did not write.

Set `"UseMultiLang": false` to skip the detection and always use `DefaultLanguage`.

## Display types
Choose where an ad appears with `displayType`:

| Type | Where it appears | Good for |
|---|---|---|
| `Chat` (default) | Chat | Most ads |
| `Center` | Plain text in the center of the screen | Short alerts |
| `CenterHtml` | Center of the screen, with HTML styling | Eye-catching announcements |
| `Screen` | Floating text at a position you choose | Info that stays on one spot |

### Chat
```json
{ "message": "{prefix} {BLUE}Welcome to our server!" }
```

### Center
```json
{ "message": "Server restart in 5 minutes!", "displayType": "Center" }
```

### CenterHtml
Uses HTML instead of color codes. It stays on screen for `CenterHtmlDisplayTime` seconds.

```json
{
  "message": "<font class='fontSize-l' color='red'>IMPORTANT</font><br><font color='white'>Server rules apply!</font>",
  "displayType": "CenterHtml"
}
```

### Screen

> [!CAUTION]
> `Screen` does not work as well as it did before the 07/28/2025 CS2 update. Avoid it until a more stable method is available.

Shows the text at `positionX` / `positionY` for `ScreenDisplayTime` seconds. Without them, `GlobalPositionX` / `GlobalPositionY` are used.

- `positionX`: from `-5.0` (left) to `5.0` (right)
- `positionY`: from `-3.0` (bottom) to `3.0` (top)

```json
{
  "message": "Players: {players}/{maxplayers}",
  "displayType": "Screen",
  "positionX": 3.0,
  "positionY": 2.0
}
```

`Screen` text is only shown to living players: it disappears when the player dies, and a `Screen` ad opened with `triggerAd` by a dead player is sent to the chat instead.
