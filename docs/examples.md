# Examples

[← Back to README](../README.md) · [Getting Started](getting-started.md) · [Configuration](configuration.md) · [Messages](messages.md) · [Panorama](panorama.md) · **Examples**

Copy the parts you need into `Ads.List` in your config.

- [Community links](#community-links)
- [Commands players can type](#commands-players-can-type)
- [VIP messages](#vip-messages)
- [Map tips](#map-tips)
- [Warmup, spectators and dead players](#warmup-spectators-and-dead-players)
- [Full config](#full-config)
- [Tips](#tips)
- [Troubleshooting](#troubleshooting)

## Community links
```json
{ "Message": "{prefix} {Blue}Join our Discord: discord.gg/example", "Interval": 300 },
{ "Message": "{prefix} {Green}Visit our website: example.com", "Interval": 400 }
```

## Commands players can type
Shown only when a player types `!discord` or `!dc`, never automatically:

```json
{
  "Message": "{prefix} {Blue}Our Discord: discord.gg/example",
  "Commands": ["discord", "dc"],
  "SendAutomatically": false,
  "PlaySound": false
}
```

## VIP messages
One message for VIPs, and a different one for everyone else:

```json
{
  "Message": "{prefix} {Gold}Thanks for supporting the server, {playername}!",
  "ViewFlag": "@css/vip",
  "Interval": 600
},
{
  "Message": "{prefix} {Blue}Want VIP perks? Visit our store!",
  "ExcludeFlag": "@css/vip",
  "Interval": 300
}
```

## Map tips
```json
{ "Message": "{prefix} {Red}Dust2: watch out for long A!", "Map": "de_dust2", "Interval": 180 },
{ "Message": "{prefix} {Blue}Mirage: control connector and palace!", "Map": "de_mirage", "Interval": 180 },
{ "Message": "{prefix} {Yellow}Hostage maps: protect the hostages!", "Map": "cs_*", "Interval": 240 }
```

## Warmup, spectators and dead players
```json
{
  "Message": "{prefix} {Green}Good luck and have fun!",
  "OnlyInWarmup": true,
  "Interval": 60
},
{
  "Message": "{prefix} {Grey}Spectating? Pick a team and join the action!",
  "OnlySpectators": true,
  "Interval": 120
},
{
  "Message": "<font class='fontSize-m' color='orange'>You died!</font><br><font color='white'>Check out our Discord while you wait</font>",
  "DisplayType": "CenterHtml",
  "DisplayTime": 8,
  "OnDeath": true
}
```

## Full config
A complete `AutomaticAds.json` using the main features:

```json
{
  "Language": { "Enabled": true, "Default": "en" },
  "Ads": {
    "Interval": 60,
    "SendInOrder": true,
    "Sound": "ui/panorama/popup_reveal_01",
    "List": [
      {
        "Message": "{prefix} {Red}Welcome to {hostname}!",
        "Interval": 120
      },
      {
        "Message": {
          "en": "{prefix} {White}Join our {Green}Discord{White}: discord.gg/example",
          "es": "{prefix} {White}Únete a nuestro {Green}Discord{White}: discord.gg/example"
        },
        "Interval": 180
      },
      {
        "Message": "{prefix} {Gold}Thanks for supporting the server!",
        "ViewFlag": "@css/vip",
        "Interval": 600,
        "IgnoreOrder": true
      },
      {
        "Message": "{prefix} {Yellow}Admins online: {admincount} ({adminnames})",
        "Commands": ["admins"],
        "SendAutomatically": false,
        "PlaySound": false
      },
      {
        "Message": "<font class='fontSize-l' color='red'>IMPORTANT</font><br><font color='white'>Server rules apply!</font>",
        "DisplayType": "CenterHtml",
        "Interval": 900
      }
    ]
  },
  "Welcome": {
    "Enabled": true,
    "Delay": 3,
    "Messages": [
      {
        "Message": {
          "en": "{prefix} {Blue}Welcome {playername}! {White}Playing {map} with {players}/{maxplayers} players.",
          "es": "{prefix} {Blue}¡Bienvenido {playername}! {White}Jugando {map} con {players}/{maxplayers} jugadores."
        }
      }
    ]
  },
  "JoinLeave": {
    "Enabled": true,
    "JoinMessage": "{Blue}{playername} {Green}joined from {country}! {White}Online: {players}/{maxplayers}",
    "LeaveMessage": "{Blue}{playername} {Red}left the server."
  },
  "CenterHtml": { "DisplayTime": 5 },
  "Prefix": "[{Green}AutomaticAds{White}]{White}",
  "AdminFlag": "@css/generic",
  "EnableDebug": false,
  "ConfigVersion": 2
}
```

## Tips
- Keep intervals reasonable. Too many ads in a row feel like spam.
- Turn off the sound (`"PlaySound": false`) on frequent ads.
- Short messages with one or two colors are easier to read than long, colorful ones.

## Troubleshooting

| Problem | What to check |
|---|---|
| The plugin does not load after updating to 2.0.0 | Your `AutomaticAds.json` is still in the 1.x format. See [Moving from 1.x](getting-started.md#moving-from-1x). |
| An ad never shows up | Its `Map`, `ViewFlag`, `ExcludeFlag`, `OnlyInWarmup` and `OnlySpectators`. Also check that `SendAutomatically` is not `false`. |
| Ads come out in a different order or timing | `Ads.SendInOrder`, each ad's `Interval` and `IgnoreOrder`. |
| No sound | `Ads.Sound` or the ad's `Sound` is not empty, and `PlaySound` is not `false`. |
| A color shows up as text | It is one of the names in [Colors](messages.md#colors). Names with `_` like `{LIGHT_RED}` are from 1.x. |
| A variable shows up as text | It is spelled exactly as in [Variables](messages.md#variables), in lowercase. |
| Players see the wrong language | The message has no version in their language, so they get `Language.Default`. See [Multiple languages](messages.md#multiple-languages). |
| `{country}` shows `Unknown` | `GeoLite2-Country.mmdb` is inside the plugin folder. |
| Changes do not apply | Run `!ads_reload` or restart the server. |
