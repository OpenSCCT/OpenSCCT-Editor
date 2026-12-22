<img align="right" src="app/branding/icon.svg" width="88" alt="OpenSCCT Editor logo">

# OpenSCCT Editor<br clear="right">

Make your own Spies vs. Mercenaries maps for **Tom Clancy’s Splinter Cell Chaos Theory**.
You can play them in [OpenSCCT](https://github.com/OpenSCCT/OpenSCCT) or export them for the original PC game.

[![Latest release](https://img.shields.io/github/v/release/OpenSCCT/OpenSCCT-Editor?style=for-the-badge&label=Download&color=2ea44f)](https://github.com/OpenSCCT/OpenSCCT-Editor/releases/latest)

[Website](https://master.lumbridge.co.uk) ·
[OpenSCCT](https://github.com/OpenSCCT/OpenSCCT) ·
[All features](docs/FEATURES.md) ·
[Report a bug](https://github.com/OpenSCCT/OpenSCCT-Editor/issues)

## Get it

You need 64-bit Windows 10 or 11 and Chaos Theory installed from Steam. The editor uses the original maps, models and sounds from your copy. Setup doesn't accept other copies of the game yet.

The easiest way is through the OpenSCCT launcher:

1. Download **OpenSCCT.Launcher.exe** from the [OpenSCCT releases](https://github.com/OpenSCCT/OpenSCCT/releases/latest) and put it in its own folder.
2. Open it, go to **Tools** and choose **OpenSCCT Editor**.
3. Press **Set up Editor**. When it finishes, press **Open Editor**.

<details>
<summary>Install it without the launcher</summary>

1. Download the ZIP from the [latest release](https://github.com/OpenSCCT/OpenSCCT-Editor/releases/latest).
2. Extract all of it to a folder you can write to, such as Documents.
3. Open **OpenSCCT Editor.exe**.
4. Choose **Tools > Content Packs** and press **Build from Steam**.

You still need OpenSCCT Godot or OpenSCCT Unreal to play your maps.

</details>

Windows may show "Windows protected your PC" the first time, because the editor isn't signed yet. Choose **More info** and then **Run anyway**.
The editor tells you when an update is ready.

## Make your first map

Choose **Help > Your First Map**. The guide walks you through building a room, adding a doorway, placing the two teams and adding an objective. Then you play it.

You don't need any mapping experience. The editor starts with a simple layout and has 39 built-in lessons. Press **Ctrl+Shift+P** and search for "tutorial" to find them.

## What can I do?

- build rooms, corridors, stairs, doors and windows
- drop in ready-made furniture, lights and gameplay pieces
- set up objectives and missions
- add your own models, textures and sounds
- open the original maps and change them
- check your map for mistakes
- play it straight away with **Play in Godot** or **Play in Unreal**
- make character animations in the [Animation Studio](docs/ANIMATION-STUDIO.md)

Some things are still missing. [What works and what doesn't](docs/PARITY.md)

## Want to help?

You don't need to be a programmer. Making maps, testing and [reporting bugs](https://github.com/OpenSCCT/OpenSCCT-Editor/issues) all help.
To work on the code, start with the [contributing guide](CONTRIBUTING.md).
Never upload original game files. [Full rules](https://github.com/OpenSCCT/OpenSCCT/blob/main/re/PROVENANCE.md)

### Build from source

Follow the [development guide](docs/DEVELOPMENT.md). You can also control the editor with [commands](docs/CLI.md) and [scripts](docs/SCRIPTING.md).

## Legal

OpenSCCT Editor is a fan project. It is not affiliated with or endorsed by Ubisoft.
Splinter Cell and Chaos Theory are trademarks of Ubisoft Entertainment.

[Third-party notices](THIRD-PARTY-NOTICES.md)
