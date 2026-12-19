# Configuration

[← Back to README](../README.md) · [Getting Started](getting-started.md) · **Configuration** · [Messages](messages.md) · [Examples](examples.md)

All settings live in `addons/counterstrikesharp/configs/plugins/AutomaticAds/AutomaticAds.json`. Every option is optional: anything you leave out uses the default shown below.

- [General options](#general-options)
- [Ads](#ads)
- [Welcome message](#welcome-message)
- [Join and leave messages](#join-and-leave-messages)
- [Values the plugin corrects](#values-the-plugin-corrects)

## General options

| Option | Default | What it does |
|---|---|---|
| `ChatPrefix` | `"[{GREEN}AutomaticAds{WHITE}]{WHITE}"` | Text that replaces `{prefix}` in your messages. Supports colors. |
| `GlobalPlaySound` | `"ui/panorama/popup_reveal_01"` | Sound played with every ad that has no `playSoundName`. Leave it empty (`""`) for no sound. |
| `GlobalInterval` | `30` | Seconds between ads that have no `interval` of their own. |
| `GlobalPositionX` | `-1.5` | Horizontal position of `Screen` ads that have no `positionX`. From `-5.0` (left) to `5.0` (right). |
| `GlobalPositionY` | `1.0` | Vertical position of `Screen` ads that have no `positionY`. From `-3.0` (bottom) to `3.0` (top). |
| `AdminFlag` | `"@css/generic"` | Who counts as an admin for `{admincount}` and `{adminnames}`. |
| `SendAdsInOrder` | `true` | `true`: ads are sent one after another, in the order of the list. `false`: each ad runs on its own timer. |
| `UseWelcomeMessage` | `true` | Turns the [welcome message](#welcome-message) on or off. |
| `JoinLeaveMessages` | `true` | Turns the [join and leave messages](#join-and-leave-messages) on or off. |
| `WelcomeDelay` | `3` | Seconds to wait after a player joins before showing the welcome message. |
| `CenterHtmlDisplayTime` | `5` | Seconds a `CenterHtml` ad stays on screen. |
| `ScreenDisplayTime` | `5` | Seconds a `Screen` ad stays on screen. |
| `UseMultiLang` | `true` | Shows each player the message in their language when you provide it. See [Multiple languages](messages.md#multiple-languages). |
| `DefaultLanguage` | `"en"` | Language used when the player's country cannot be detected. |
| `Welcome` | One example | List of [welcome messages](#welcome-message). |
| `JoinLeave` | One example | List of [join and leave messages](#join-and-leave-messages). |
| `Ads` | Some examples | List of [ads](#ads). |
| `ConfigVersion` | `1` | Used by CounterStrikeSharp. Do not change it. |

## Ads
Each entry in `Ads` is one ad. Only `message` is required.

| Option | Default | What it does |
|---|---|---|
| `message` | — | The text to show. Supports [variables](messages.md#variables), [colors](messages.md#colors) and [multiple languages](messages.md#multiple-languages). |
| `displayType` | `"Chat"` | Where it appears: `Chat`, `Center`, `CenterHtml` or `Screen`. See [Display types](messages.md#display-types). |
| `interval` | `GlobalInterval` | Seconds between sends of this ad. From `10` to `3600`. |
| `map` | `"all"` | Map where the ad is shown. Use `"all"` for every map, an exact name like `"de_dust2"`, or a prefix ending in `*` like `"de_*"`. |
| `viewFlag` | `"all"` | Only players with this flag see the ad. `"all"` means everyone. |
| `excludeFlag` | `""` | Players with this flag do **not** see the ad. Empty means nobody is excluded. |
| `onlyInWarmup` | `false` | Only send the ad during warmup. |
| `onlySpec` | `false` | Only send the ad to spectators. |
| `onDead` | `false` | Send the ad to a player when they die, and to dead players while they wait to respawn. |
| `triggerAd` | none | Chat commands that show this ad to whoever types them, e.g. `["discord", "dc"]` makes `!discord` and `!dc` work. |
| `disableInterval` | `false` | Never send the ad automatically. Useful with `triggerAd`. |
| `disableOrder` | `false` | Send this ad on its own timer, outside the order of `SendAdsInOrder`. |
| `playSoundName` | `GlobalPlaySound` | Sound for this ad only. |
| `disableSound` | `false` | Play no sound for this ad. |
| `positionX` | `GlobalPositionX` | Horizontal position. Only for `Screen` ads. |
| `positionY` | `GlobalPositionY` | Vertical position. Only for `Screen` ads. |

```json
{
  "message": "{prefix} {GOLD}Thanks for supporting the server, {playername}!",
  "viewFlag": "@css/vip",
  "map": "de_*",
  "interval": 300,
  "disableSound": true
}
```

## Welcome message
Shown privately to each player a few seconds (`WelcomeDelay`) after they join. Turn it off with `"UseWelcomeMessage": false`.

| Option | Default | What it does |
|---|---|---|
| `WelcomeMessage` | — | The text to show. Supports variables, colors and multiple languages. |
| `viewFlag` | `"all"` | Only players with this flag see it. |
| `excludeFlag` | `""` | Players with this flag do not see it. |
| `disableSound` | `false` | Play no sound. |

```json
"Welcome": [
  {
    "WelcomeMessage": "{prefix} {BLUE}Welcome {playername}! {WHITE}Playing {map} with {players}/{maxplayers} players."
  }
]
```

## Join and leave messages
Shown to everyone when a player connects or disconnects. Turn them off with `"JoinLeaveMessages": false`.

| Option | What it does |
|---|---|
| `JoinMessage` | Text shown when a player joins. |
| `LeaveMessage` | Text shown when a player leaves. |

Both support variables, colors and multiple languages. On top of the [usual variables](messages.md#variables) they can use `{id64}`, `{country}` and `{country_code}`.

```json
"JoinLeave": [
  {
    "JoinMessage": "{BLUE}{playername} {GREEN}joined from {country}! {WHITE}Online: {players}/{maxplayers}",
    "LeaveMessage": "{BLUE}{playername} {RED}left the server."
  }
]
```

## Values the plugin corrects
If a value is out of range, the plugin adjusts it on load instead of failing:

| Option | Rule |
|---|---|
| `GlobalInterval`, `interval` | Kept between `10` and `3600` seconds. |
| `GlobalPositionX`, `positionX` | Kept between `-5.0` and `5.0`. |
| `GlobalPositionY`, `positionY` | Kept between `-3.0` and `3.0`. |
| `ChatPrefix` | Longer than 80 characters is replaced with `[AutomaticAds]`. |
| `CenterHtmlDisplayTime` | `0` or less becomes `5`. |
| `ScreenDisplayTime` | `0` or less becomes `5`; more than `30` becomes `30`. |
| `triggerAd` | Repeated commands are removed. |
