# Examples

[← Back to README](../README.md) · [Getting Started](getting-started.md) · [Configuration](configuration.md) · [Messages](messages.md) · **Examples**

Copy the parts you need into the `Ads` list of your config.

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
{ "message": "{prefix} {BLUE}Join our Discord: discord.gg/example", "interval": 300 },
{ "message": "{prefix} {GREEN}Visit our website: example.com", "interval": 400 }
```

## Commands players can type
Shown only when a player types `!discord` or `!dc`, never automatically:

```json
{
  "message": "{prefix} {BLUE}Our Discord: discord.gg/example",
  "triggerAd": ["discord", "dc"],
  "disableInterval": true,
  "disableSound": true
}
```

## VIP messages
One message for VIPs, and a different one for everyone else:

```json
{
  "message": "{prefix} {GOLD}Thanks for supporting the server, {playername}!",
  "viewFlag": "@css/vip",
  "interval": 600
},
{
  "message": "{prefix} {BLUE}Want VIP perks? Visit our store!",
  "excludeFlag": "@css/vip",
  "interval": 300
}
```

## Map tips
```json
{ "message": "{prefix} {RED}Dust2: watch out for long A!", "map": "de_dust2", "interval": 180 },
{ "message": "{prefix} {BLUE}Mirage: control connector and palace!", "map": "de_mirage", "interval": 180 },
{ "message": "{prefix} {YELLOW}Hostage maps: protect the hostages!", "map": "cs_*", "interval": 240 }
```

## Warmup, spectators and dead players
```json
{
  "message": "{prefix} {GREEN}Good luck and have fun!",
  "onlyInWarmup": true,
  "interval": 60
},
{
  "message": "{prefix} {GREY}Spectating? Pick a team and join the action!",
  "onlySpec": true,
  "interval": 120
},
{
  "message": "<font class='fontSize-m' color='orange'>You died!</font><br><font color='white'>Check out our Discord while you wait</font>",
  "displayType": "CenterHtml",
  "onDead": true
}
```

## Full config
A complete `AutomaticAds.json` using the main features:

```json
{
  "ChatPrefix": "[{GREEN}AutomaticAds{WHITE}]{WHITE}",
  "GlobalPlaySound": "ui/panorama/popup_reveal_01",
  "GlobalInterval": 60,
  "GlobalPositionX": -1.5,
  "GlobalPositionY": 1.0,
  "AdminFlag": "@css/generic",
  "SendAdsInOrder": true,
  "UseWelcomeMessage": true,
  "JoinLeaveMessages": true,
  "WelcomeDelay": 3,
  "CenterHtmlDisplayTime": 5,
  "ScreenDisplayTime": 5,
  "UseMultiLang": true,
  "DefaultLanguage": "en",
  "Welcome": [
    {
      "WelcomeMessage": {
        "en": "{prefix} {BLUE}Welcome {playername}! {WHITE}Playing {map} with {players}/{maxplayers} players.",
        "es": "{prefix} {BLUE}¡Bienvenido {playername}! {WHITE}Jugando {map} con {players}/{maxplayers} jugadores."
      }
    }
  ],
  "JoinLeave": [
    {
      "JoinMessage": "{BLUE}{playername} {GREEN}joined from {country}! {WHITE}Online: {players}/{maxplayers}",
      "LeaveMessage": "{BLUE}{playername} {RED}left the server."
    }
  ],
  "Ads": [
    {
      "message": "{prefix} {RED}Welcome to {hostname}!",
      "interval": 120
    },
    {
      "message": {
        "en": "{prefix} {WHITE}Join our {GREEN}Discord{WHITE}: discord.gg/example",
        "es": "{prefix} {WHITE}Únete a nuestro {GREEN}Discord{WHITE}: discord.gg/example"
      },
      "interval": 180
    },
    {
      "message": "{prefix} {GOLD}Thanks for supporting the server!",
      "viewFlag": "@css/vip",
      "interval": 600,
      "disableOrder": true
    },
    {
      "message": "{prefix} {YELLOW}Admins online: {admincount} ({adminnames})",
      "triggerAd": ["admins"],
      "disableInterval": true,
      "disableSound": true
    },
    {
      "message": "<font class='fontSize-l' color='red'>IMPORTANT</font><br><font color='white'>Server rules apply!</font>",
      "displayType": "CenterHtml",
      "interval": 900
    }
  ],
  "ConfigVersion": 1
}
```

## Tips
- Keep intervals reasonable. Too many ads in a row feel like spam.
- Turn off the sound (`disableSound`) on frequent ads.
- Short messages with one or two colors are easier to read than long, colorful ones.

## Troubleshooting

| Problem | What to check |
|---|---|
| An ad never shows up | Its `map`, `viewFlag`, `excludeFlag`, `onlyInWarmup` and `onlySpec`. Also check that `disableInterval` is not `true`. |
| Ads come out in a different order or timing | `SendAdsInOrder`, each ad's `interval` and `disableOrder`. |
| No sound | `GlobalPlaySound` or `playSoundName` is not empty, and `disableSound` is not `true`. |
| A variable shows up as text | It is spelled exactly as in [Variables](messages.md#variables), in lowercase. |
| Everyone sees the English version | The message has no version in their language. See [Multiple languages](messages.md#multiple-languages). |
| `{country}` shows `Unknown` | `GeoLite2-Country.mmdb` is inside the plugin folder. |
| Changes do not apply | Run `!ads_reload` or restart the server. |
