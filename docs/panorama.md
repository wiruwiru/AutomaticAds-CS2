# Panorama notifications

[← Back to README](../README.md) · [Getting Started](getting-started.md) · [Configuration](configuration.md) · [Messages](messages.md) · **Panorama** · [Examples](examples.md)

A `Panorama` ad shows a small notification card on the player's screen, with an optional title, the message and a bar that empties while it is visible. You choose where it appears and how it looks.

- [How it works](#how-it-works)
- [Configuration](#configuration)
- [Put the layout in your addon](#put-the-layout-in-your-addon)
- [Troubleshooting](#troubleshooting)

## How it works
The card is a custom HUD layout. The game draws it from files that every player must have, so they ship inside a Workshop addon that your server mounts and players download when they join.

AutomaticAds does not publish an addon. The layout files are in this repository, ready for you to add to your own addon:

```text
panorama/layout/custom_game/automaticads/notify.xml
panorama/styles/custom_game/automaticads/notify.css
```

> [!NOTE]
> A player who does not have the addon simply does not see `Panorama` ads. Every other ad keeps working.

## Configuration
The `Panorama` section sets the look for every card and the defaults for each ad:

```json
"Panorama": {
  "DisplayTime": 5,
  "Position": "TopRight",
  "Theme": "Dark",
  "Accent": "Blue",
  "Size": "Medium",
  "ShowProgressBar": true
}
```

| Option | Default | What it does |
|---|---|---|
| `DisplayTime` | `5` | Seconds the card stays on screen when the ad has no `DisplayTime` of its own. From `1` to `30`. |
| `Position` | `"TopRight"` | Where the card appears when the ad has no `Position` of its own. |
| `Theme` | `"Dark"` | Background and text: `Dark` or `Light`. |
| `Accent` | `"Blue"` | Color of the border, title and bar: `Blue`, `Green`, `Red`, `Gold`, `Purple` or `White`. |
| `Size` | `"Medium"` | `Small`, `Medium` or `Large`. |
| `ShowProgressBar` | `true` | Shows the bar that empties while the card is visible. |

Positions:

| | Left | Center | Right |
|---|---|---|---|
| **Top** | `TopLeft` | `TopCenter` | `TopRight` |
| **Middle** | `CenterLeft` | `Center` | `CenterRight` |
| **Bottom** | `BottomLeft` | `BottomCenter` | `BottomRight` |

Each ad sets `"DisplayType": "Panorama"` and can add:

| Option | Default | What it does |
|---|---|---|
| `Title` | none | Optional title above the message. Supports variables and [multiple languages](messages.md#multiple-languages). |
| `Position` | `Panorama.Position` | Where this ad's card appears. |
| `DisplayTime` | `Panorama.DisplayTime` | Seconds this ad's card stays on screen. |

```json
{
  "DisplayType": "Panorama",
  "Title": { "en": "Discord", "es": "Discord" },
  "Message": { "en": "Join us at discord.gg/example", "es": "Únete en discord.gg/example" },
  "Position": "BottomLeft",
  "DisplayTime": 8
}
```

Colors (`{Red}`...) are removed from Panorama text, because the card uses its theme and accent instead. `\n` still makes a new line. Each position shows one card at a time, so ads in different positions appear together. If another `Panorama` ad arrives for a position that already has a card open, it waits underneath, slightly smaller and dimmed, and its time does not start yet. When the open card ends it fades out and the waiting one rises into its place. Up to 3 ads can wait per position; more are dropped.

## Put the layout in your addon
You need the **Counter-Strike 2 Workshop Tools** (in Steam: CS2 → Properties → DLC).

1. Open the Workshop Tools and create an addon, or open the one your server already uses.
2. Copy this repository's `panorama` folder into the addon's content folder, keeping its structure:
   ```text
   <CS2>/content/csgo_addons/<your addon>/panorama/layout/custom_game/automaticads/notify.xml
   <CS2>/content/csgo_addons/<your addon>/panorama/styles/custom_game/automaticads/notify.css
   ```
3. Compile the addon so the game gets `notify.vxml_c` and `notify.vcss_c` in `<CS2>/game/csgo_addons/<your addon>/`.
4. Publish the addon to the Steam Workshop from the Workshop Tools and note its Workshop ID.
5. Mount the addon on your server so players download it when they join. Servers usually do this with a Metamod plugin such as Multi Addon Manager, by adding the Workshop ID to its addon list.
6. Join the server and send yourself a `Panorama` ad (for example with a `Commands` entry) to check it.

When you update the layout files, compile and publish the addon again. Changing the `Panorama` section of the config needs no new addon.

## Troubleshooting

| Problem | What to check |
|---|---|
| No card appears for anyone | The addon is mounted on the server and contains the compiled `notify.vxml_c` and `notify.vcss_c` at the paths above. |
| Some players do not see it | They have not downloaded the addon. Players who reconnect after it is mounted get it. |
| The card shows no title | The ad has no `Title`, or it is empty in the player's language. |
| No bar | `ShowProgressBar` is `false`. |
| Still nothing | Look for `[AutomaticAds - Panorama]` errors in the server console and report them on [GitHub Issues](https://github.com/wiruwiru/AutomaticAds-CS2/issues). |
