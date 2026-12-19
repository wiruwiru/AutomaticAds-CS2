# Getting Started

[← Back to README](../README.md) · **Getting Started** · [Configuration](configuration.md) · [Messages](messages.md) · [Panorama](panorama.md) · [Examples](examples.md)

## Requirements
- [Metamod:Source](https://www.sourcemm.net/downloads.php/?branch=master)
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) (API version 381 or newer). Recent CounterStrikeSharp builds need a recent Metamod: update both together.

## Installation
1. Download the latest `AutomaticAds-vX.Y.Z.zip` from [Releases](https://github.com/wiruwiru/AutomaticAds-CS2/releases/latest).
2. Extract it. You get an `AutomaticAds` folder.
3. Upload that folder to `addons/counterstrikesharp/plugins/` on your server.
4. Start (or restart) the server. The plugin creates its config file at:

```text
addons/counterstrikesharp/configs/plugins/AutomaticAds/AutomaticAds.json
```

> [!NOTE]
> The `GeoLite2-Country.mmdb` file must stay inside the plugin folder. It is used to detect each player's country for `{country}`, `{country_code}` and multi-language messages.

## Your first ads
Open `AutomaticAds.json` and replace `Ads.List` with your own messages. This is enough to get started:

```json
{
  "Ads": {
    "Interval": 60,
    "List": [
      { "Message": "{prefix} {Blue}Welcome to our server!" },
      { "Message": "{prefix} {Gold}Join our Discord: discord.gg/example" }
    ]
  },
  "Prefix": "[{Green}AutomaticAds{White}]"
}
```

Every option you leave out keeps its default value. See [Configuration](configuration.md) for the full list.

## Apply your changes
Type `!ads_reload` in chat. Only players with `@css/root` can use it. Restarting the server also works.

## Commands

| Command | Who can use it | What it does |
|---|---|---|
| `!ads_reload` | `@css/root` | Reloads the plugin and its config |
| Any command in an ad's `Commands` | Everyone | Shows that ad to the player who typed it (see [Commands](configuration.md#ads)) |

## Moving from 1.x
AutomaticAds 2.0.0 uses a new config format and does not read 1.x configs: with an old `AutomaticAds.json` the plugin fails to load.

1. Back up your current `AutomaticAds.json`.
2. Delete it and start the server, so the plugin creates a new one.
3. Copy your messages into the new file using the tables below.

**General options**

| 1.x | 2.0.0 |
|---|---|
| `ChatPrefix` | `Prefix` |
| `UseMultiLang`, `DefaultLanguage` | `Language.Enabled`, `Language.Default` |
| `GlobalInterval`, `SendAdsInOrder`, `GlobalPlaySound` | `Ads.Interval`, `Ads.SendInOrder`, `Ads.Sound` |
| `Ads` (list) | `Ads.List` |
| `UseWelcomeMessage`, `WelcomeDelay`, `Welcome` (list) | `Welcome.Enabled`, `Welcome.Delay`, `Welcome.Messages` |
| `JoinLeaveMessages`, `JoinLeave` (list) | `JoinLeave.Enabled`, `JoinLeave` (one object) |
| `CenterHtmlDisplayTime` | `CenterHtml.DisplayTime` |
| `GlobalPositionX`, `GlobalPositionY`, `ScreenDisplayTime` | Removed with the `Screen` display type |

**Ads and welcome messages**

| 1.x | 2.0.0 |
|---|---|
| `message`, `WelcomeMessage` | `Message` |
| `displayType`, `interval`, `map` | `DisplayType`, `Interval`, `Map` |
| `viewFlag`, `excludeFlag`, `onlyInWarmup` | `ViewFlag`, `ExcludeFlag`, `OnlyInWarmup` |
| `onlySpec`, `onDead` | `OnlySpectators`, `OnDeath` |
| `triggerAd` | `Commands` |
| `disableInterval: true` | `SendAutomatically: false` |
| `disableOrder` | `IgnoreOrder` |
| `playSoundName` | `Sound` |
| `disableSound: true` | `PlaySound: false` |
| `positionX`, `positionY`, `"displayType": "Screen"` | Removed |

**Colors** now use CounterStrikeSharp's names: `{LIGHT_RED}` becomes `{LightRed}`, `{DARK_BLUE}` becomes `{DarkBlue}`, `{NORMAL}` becomes `{Default}`. Single-word colors like `{RED}` keep working. See [Colors](messages.md#colors).
