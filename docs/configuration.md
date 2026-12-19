# Configuration

[← Back to README](../README.md) · [Getting Started](getting-started.md) · **Configuration** · [Messages](messages.md) · [Panorama](panorama.md) · [Examples](examples.md)

All settings live in `addons/counterstrikesharp/configs/plugins/AutomaticAds/AutomaticAds.json`. The file is split into sections, one per feature. Every option is optional: anything you leave out uses the default shown below.

- [Overview](#overview)
- [General options](#general-options)
- [Language](#language)
- [Ads](#ads)
- [Welcome](#welcome)
- [JoinLeave](#joinleave)
- [CenterHtml](#centerhtml)
- [Panorama](#panorama)
- [Values the plugin corrects](#values-the-plugin-corrects)

## Overview

```json
{
  "Language": { "Enabled": true, "Default": "en" },
  "Ads": {
    "Interval": 30,
    "SendInOrder": true,
    "Sound": "ui/panorama/popup_reveal_01",
    "List": [
      { "Message": "{prefix} {Blue}Welcome to our server!" }
    ]
  },
  "Welcome": { "Enabled": true, "Delay": 3, "Messages": [ { "Message": "{prefix} Hi {playername}!" } ] },
  "JoinLeave": { "Enabled": true, "JoinMessage": "{playername} joined.", "LeaveMessage": "{playername} left." },
  "CenterHtml": { "DisplayTime": 5 },
  "Panorama": { "DisplayTime": 5, "Position": "TopRight", "Theme": "Dark", "Accent": "Blue", "Size": "Medium", "ShowProgressBar": true },
  "Prefix": "[{Green}AutomaticAds{White}]{White}",
  "AdminFlag": "@css/generic",
  "EnableDebug": false,
  "ConfigVersion": 2
}
```

## General options

| Option | Default | What it does |
|---|---|---|
| `Prefix` | `"[{Green}AutomaticAds{White}]{White}"` | Text that replaces `{prefix}` in your messages. Supports colors. |
| `AdminFlag` | `"@css/generic"` | Who counts as an admin for `{admincount}` and `{adminnames}`. |
| `EnableDebug` | `false` | Writes extra details to the server console. Turn it on only to investigate a problem. |
| `ConfigVersion` | `2` | Used by CounterStrikeSharp. Do not change it. |

## Language

| Option | Default | What it does |
|---|---|---|
| `Enabled` | `true` | Shows each player the message in their language when you provide it. `false` always uses `Default`. See [Multiple languages](messages.md#multiple-languages). |
| `Default` | `"en"` | Language for players whose country cannot be detected, and for messages that lack the player's language. |

## Ads

| Option | Default | What it does |
|---|---|---|
| `Interval` | `30` | Seconds between sends for ads that have no `Interval` of their own. |
| `SendInOrder` | `true` | `true`: ads are sent one after another, in the order of the list. `false`: each ad runs on its own timer. |
| `Sound` | `"ui/panorama/popup_reveal_01"` | Sound played with every ad (and welcome message) that has no `Sound` of its own. Leave it empty (`""`) for no sound. |
| `List` | Some examples | The ads, described below. |

Each entry in `List` is one ad. Only `Message` is required.

| Option | Default | What it does |
|---|---|---|
| `Message` | — | The text to show. Supports [variables](messages.md#variables), [colors](messages.md#colors) and [multiple languages](messages.md#multiple-languages). |
| `Title` | none | Title of a `Panorama` card. See [Panorama](panorama.md). |
| `DisplayType` | `"Chat"` | Where it appears: `Chat`, `Center`, `CenterHtml` or `Panorama`. See [Display types](messages.md#display-types). |
| `DisplayTime` | the type's `DisplayTime` | Seconds a `CenterHtml` or `Panorama` ad stays on screen. |
| `Position` | `Panorama.Position` | Where a `Panorama` card appears. |
| `Interval` | `Ads.Interval` | Seconds between sends of this ad. |
| `Map` | every map | Map where the ad is shown: `"all"`, an exact name like `"de_dust2"`, or a prefix ending in `*` like `"de_*"`. |
| `ViewFlag` | everyone | Only players with this flag see the ad. `"all"` also means everyone. |
| `ExcludeFlag` | nobody | Players with this flag do **not** see the ad. |
| `OnlyInWarmup` | `false` | Only send the ad during warmup. |
| `OnlySpectators` | `false` | Only send the ad to spectators. |
| `OnDeath` | `false` | Send the ad to a player when they die, and to dead players while they wait to respawn. |
| `Commands` | none | Chat commands that show this ad to whoever types them, e.g. `["discord", "dc"]` makes `!discord` and `!dc` work. |
| `SendAutomatically` | `true` | `false` never sends the ad on a timer. Useful with `Commands`. |
| `IgnoreOrder` | `false` | Send this ad on its own timer, outside the order of `SendInOrder`. |
| `Sound` | `Ads.Sound` | Sound for this ad only. |
| `PlaySound` | `true` | `false` plays no sound for this ad. |

```json
{
  "Message": "{prefix} {Gold}Thanks for supporting the server, {playername}!",
  "ViewFlag": "@css/vip",
  "Map": "de_*",
  "Interval": 300,
  "PlaySound": false
}
```

## Welcome
Shown privately to each player a few seconds after they join.

| Option | Default | What it does |
|---|---|---|
| `Enabled` | `true` | Turns welcome messages on or off. |
| `Delay` | `3` | Seconds to wait after a player joins. |
| `Messages` | One example | The welcome messages, described below. |

| Message option | Default | What it does |
|---|---|---|
| `Message` | — | The text to show. Supports variables, colors and multiple languages. |
| `ViewFlag` | everyone | Only players with this flag see it. |
| `ExcludeFlag` | nobody | Players with this flag do not see it. |
| `PlaySound` | `true` | `false` plays no sound. The sound is `Ads.Sound`. |

```json
"Welcome": {
  "Enabled": true,
  "Delay": 3,
  "Messages": [
    { "Message": "{prefix} {Blue}Welcome {playername}! {White}Playing {map} with {players}/{maxplayers} players." }
  ]
}
```

## JoinLeave
Shown to everyone when a player connects or disconnects.

| Option | Default | What it does |
|---|---|---|
| `Enabled` | `true` | Turns join and leave messages on or off. |
| `JoinMessage` | One example | Text shown when a player joins. |
| `LeaveMessage` | One example | Text shown when a player leaves. |

Both support variables, colors and multiple languages. Player variables (`{playername}`, `{id64}`, `{country}`, `{country_code}`) describe the player who joins or leaves.

```json
"JoinLeave": {
  "Enabled": true,
  "JoinMessage": "{Blue}{playername} {Green}joined from {country}! {White}Online: {players}/{maxplayers}",
  "LeaveMessage": "{Blue}{playername} {Red}left the server."
}
```

## CenterHtml

| Option | Default | What it does |
|---|---|---|
| `DisplayTime` | `5` | Seconds a `CenterHtml` ad stays on screen when it has no `DisplayTime` of its own. |

## Panorama
The look of `Panorama` cards and the defaults for their ads. Players need the layout addon to see them: see [Panorama](panorama.md).

| Option | Default | What it does |
|---|---|---|
| `DisplayTime` | `5` | Seconds a card stays on screen when the ad has no `DisplayTime` of its own. |
| `Position` | `"TopRight"` | Default position: `TopLeft`, `TopCenter`, `TopRight`, `CenterLeft`, `Center`, `CenterRight`, `BottomLeft`, `BottomCenter` or `BottomRight`. |
| `Theme` | `"Dark"` | `Dark` or `Light`. |
| `Accent` | `"Blue"` | `Blue`, `Green`, `Red`, `Gold`, `Purple` or `White`. |
| `Size` | `"Medium"` | `Small`, `Medium` or `Large`. |
| `ShowProgressBar` | `true` | Shows the bar that empties while the card is visible. |

## Values the plugin corrects
If a value is out of range, the plugin adjusts it on load instead of failing:

| Option | Rule |
|---|---|
| `Ads.Interval`, ad `Interval` | Kept between `10` and `3600` seconds. |
| `CenterHtml.DisplayTime`, `Panorama.DisplayTime`, ad `DisplayTime` | Kept between `1` and `30` seconds. |
| `Prefix` | Longer than 80 characters is replaced with `[AutomaticAds]`. |
| `Commands` | Repeated commands are removed. |
