# Getting Started

[← Back to README](../README.md) · **Getting Started** · [Configuration](configuration.md) · [Messages](messages.md) · [Examples](examples.md)

## Requirements
- [Metamod:Source](https://www.sourcemm.net/downloads.php/?branch=master)
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) (API version 369 or newer)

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
Open `AutomaticAds.json` and replace the `Ads` list with your own messages. This is enough to get started:

```json
{
  "ChatPrefix": "[{GREEN}AutomaticAds{WHITE}]",
  "GlobalInterval": 60,
  "Ads": [
    { "message": "{prefix} {BLUE}Welcome to our server!" },
    { "message": "{prefix} {GOLD}Join our Discord: discord.gg/example" }
  ]
}
```

Every option you leave out keeps its default value. See [Configuration](configuration.md) for the full list.

## Apply your changes
Type `!ads_reload` in chat. Only players with `@css/root` can use it. Restarting the server also works.

## Commands

| Command | Who can use it | What it does |
|---|---|---|
| `!ads_reload` | `@css/root` | Reloads the plugin and its config |
| Any command in `triggerAd` | Everyone | Shows that ad to the player who typed it (see [triggerAd](configuration.md#ads)) |
