# Developing OpenSCCT Editor

How to build the editor, start it with options and make a map from the command line.

## Build from source

You need the .NET SDK 10.0.302 or newer (`global.json`), Git, PowerShell 7 (`pwsh`), and Windows for the app. The
editor builds against the Godot-free libraries of OpenSCCT at the commit in `openscct.ref`, always one on OpenSCCT's
public `main`. Clone both repositories side by side:

```
git clone https://github.com/OpenSCCT/OpenSCCT-Editor
git clone https://github.com/OpenSCCT/OpenSCCT
pwsh OpenSCCT/tools/Get-Godot.ps1
```

`Get-Godot.ps1` downloads the Godot .NET version OpenSCCT names in its `godot-version.txt` into
`OpenSCCT/tools/godot/`. The editor needs Godot 4.7.2 exactly (the version of the app's `Godot.NET.Sdk`): if your
clone has moved on to a newer Godot, install 4.7.2 and set `OSE_GODOT` to its `Godot_v4.7.2-stable_mono_win64.exe`.
Then double-click `OpenSCCT-Editor/Run-Editor.cmd`, or drop a `.osmap` folder on it. Each start runs
`tools\Sync-OpenScct.ps1`, which keeps a detached worktree of your OpenSCCT clone at `openscct.ref` in
`..\OpenSCCT-Editor-deps` (it never changes the clone's own working tree), builds the editor and opens it.

To build by hand (warnings are errors):

```
pwsh tools/Sync-OpenScct.ps1
dotnet build OpenScctEditor.slnx
dotnet build app/OpenScctEditor.csproj
```

If your OpenSCCT clone lives somewhere else, set `OSE_OPENSCCT_GIT` to it (Sync, the build, `Run-Editor.cmd`'s
Godot lookup and the editor's content lookup use it), or pass `-p:OpenScctRoot=C:/path/to/OpenSCCT/` to
`dotnet build`. `OSE_GODOT` names the Godot exe, `OSE_CONTENT` a content folder and `OSE_GAME_EXE` the game to play
in. A build from source never updates itself.

[docs/ARCHITECTURE.md](ARCHITECTURE.md) explains the layout, [docs/FORMAT.md](FORMAT.md) the project
format, [docs/SCREENSHOTS.md](SCREENSHOTS.md) the background mode and screenshot runs, and
[docs/RELEASING.md](RELEASING.md) how releases are packaged and how the updater works.

Bug reports, testing, clearer docs and code changes all help. Read [CONTRIBUTING.md](../CONTRIBUTING.md) before sending a
pull request. Original game files, converted maps and assets, and decompiled code stay outside Git (see OpenSCCT's
[provenance rules](https://github.com/OpenSCCT/OpenSCCT/blob/main/re/PROVENANCE.md)).

### App command line

Arguments after `--`:

| Argument | Does |
|---|---|
| `--open=<map.osmap>` | Opens a project (or a file an importer reads). |
| `--run=<id>,<id>...` | Runs editor actions by id once the window is up. Each result goes to the log. |
| `--changes=<file>` | A change document for `live.previewFile` to show as a ghost proposal. |
| `--asset=<path>` | Selects an asset in the Assets panel. |
| `--asset-import=<file>` | The mesh `assets.importMesh` imports, instead of asking. |
| `--background` | Background mode: off-screen, never focused. Start it with `tools/Start-BackgroundEditor.ps1` ([docs/SCREENSHOTS.md](SCREENSHOTS.md#background-mode)). |
| `--shots=<script.json\|tour:full\|tour:quick>` | Takes screenshots from a script, writes a manifest and a contact sheet, then quits. |
| `--shots-out=<folder>` | Where the screenshots go. |

The command palette (Ctrl+Shift+P) lists every action with its id; F1 lists every shortcut. A check without a window:

```
Godot_v4.7.2-stable_mono_win64_console.exe --headless --path app --log-file C:/temp/check.log --quit-after 400 -- --open=MyMapD.osmap --run=edit.selectAll,build.check
```

## A first map from the command line

`ose` is `ose\ose.exe` in a release, or `dotnet src/OpenScct.Editor.Cli/bin/Debug/net10.0/ose.dll` from source.
`camera.json` holds a change document:

```json
{"label":"camera","ops":[{"op":"create","class":"SCamera","at":"Room0@center","wall":"+x","lift":128}]}
```

```
ose new MyMapD.osmap --title "My map"
ose apply MyMapD.osmap camera.json --save
ose check MyMapD.osmap
ose build MyMapD.osmap
ose play MyMapD.osmap --side spy
```

To edit the map open in the running editor from a script, use `ose serve --live` ([docs/SCRIPTING.md](SCRIPTING.md)).
