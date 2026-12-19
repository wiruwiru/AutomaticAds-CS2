# AutomaticAds CS2
This plugin allows you to schedule and display announcements in the chat at customizable intervals. Each announcement is accompanied by a brief sound effect to capture players' attention seamlessly.

> [!WARNING]
> **Updating from 1.x?** AutomaticAds 2.0.0 uses a new config format and will not load with a 1.x `AutomaticAds.json`. Back up your config, delete it so the plugin creates a new one, and copy your messages over following [Moving from 1.x](docs/getting-started.md#moving-from-1x). 2.0.0 also needs CounterStrikeSharp 1.0.381 or newer with a matching Metamod, uses CounterStrikeSharp's color names (`{LightRed}` instead of `{LIGHT_RED}`) and no longer has the `Screen` display type. The new `Panorama` display type needs its layout in a Workshop addon your server mounts: see [Panorama](docs/panorama.md).

https://github.com/user-attachments/assets/aae16cc4-7c67-477a-8c89-437d5c035211

## Features
- Ads on a timer, in order or each on its own interval
- Chat, center and HTML center messages, plus Panorama notification cards in the position you choose
- Colors, line breaks and live variables (`{map}`, `{players}`, `{playername}`...)
- Messages in each player's language, detected from their country
- Ads for VIPs, specific maps, warmup, spectators or dead players
- Chat commands that show an ad on demand (`!discord`, `!rules`...)
- Welcome, join and leave messages

## Quick install
1. Install [Metamod:Source](https://www.sourcemm.net/downloads.php/?branch=master) and [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp).
2. Download the latest release from [Releases](https://github.com/wiruwiru/AutomaticAds-CS2/releases/latest).
3. Upload the `AutomaticAds` folder to `addons/counterstrikesharp/plugins/`.
4. Start the server and edit `addons/counterstrikesharp/configs/plugins/AutomaticAds/AutomaticAds.json`.

## Documentation

| Page | What you will find |
|---|---|
| [Getting Started](docs/getting-started.md) | Installation, your first ads and commands |
| [Configuration](docs/configuration.md) | Every option, with its default value |
| [Messages](docs/messages.md) | Variables, colors, languages and display types |
| [Panorama](docs/panorama.md) | Notification cards and how to put their layout in your Workshop addon |
| [Examples](docs/examples.md) | Ready-to-copy ads, a full config and troubleshooting |

## More
- **[🤝 Contributing](CONTRIBUTING.md)** - Guidelines for contributing to the project
- **[📝 TO-DO](TODO.md)** - Upcoming tasks and features
- **Support** - Report issues or ask for features on [GitHub Issues](https://github.com/wiruwiru/AutomaticAds-CS2/issues)

## Acknowledgments
This product uses GeoLite2 data created by MaxMind, available from [MaxMind](https://www.maxmind.com).
