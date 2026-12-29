# Features in detail

Everything the editor does, in more depth than the [README](../README.md).

New users start in a **Simple workspace** with one large 3D view and a **Building** palette. Open the optional
**Your first map** guide from **Help > Your First Map**. It starts closed; middle-click its tab or right-click >
Close to dismiss it. Name and save your map, explore the starter room, build a doorway, corridor and room with the
highlighted Surface tool and wall '+' menu, position the teams and drag in an objective computer, then check and
play. The checklist follows the map as you edit, undo and reopen it. Gameplay pieces include their connections and explain any missing
content before placement. Objective computers include an activating Story mission so their laptops appear during
play. Hover over common settings for plain-language explanations.

The double-chevron button at the right of the bottom status bar expands or collapses the workspace. Up chevrons show
all tools and panels; down chevrons return to the simpler layout. These choices are also in **View > Workspace**. Each workspace
remembers its view, dock sizes and tabs separately. Existing settings keep the full workspace. Default tool keys
are **S** Select, **M** Move, **R** Rotate, **Shift+S** Scale and **Shift+M** Measure; custom bindings and explicit
preset assignments take precedence. Shared initials use Shift for the secondary tool.

The editor is usable for blockout and gameplay work, with gaps. [docs/PARITY.md](PARITY.md) has every feature of
the stock ChaosTheory_Editor and of [RE+](https://github.com/OpenSCCT/SCCT_Versus_Reloaded_Editor) with where it
lives here and whether it is built; [docs/ROADMAP.md](ROADMAP.md) has what comes next.

- **Projects.** `.osmap` project folders made for version control, undo and redo, autosave, crash recovery and
  rotating save backups.
- **Open maps.** Open a locally built Steam map or an approved community-created map as an unsaved project.
  Choose **Save As** to keep your edits.
- **Import and export.** OpenSCCT's converted maps, T3D from the stock editor, and `.sdc` map packages (static lights
  and editable brushes recovered from cooked copies). Export to T3D, to `.sdc` written natively, or to a folder with
  the steps for RE+.
- **Build and play.** A compiler to OpenSCCT's SVMap format (CSG, BSP, zones, collision, lightmaps, vertex-lit
  meshes), checked with OpenSCCT's own loader. **Play in Godot** and **Play in Unreal** build the current map
  with your play options. Unreal opens the build folder even when a cooked map has the same ID. Install a version
  with editor map support from the launcher's Unreal tab. For a local Unreal build, set `OSE_UNREAL_EXE` to its
  executable. When using `UnrealEditor.exe`, also set `OSE_UNREAL_PROJECT` to the game's `.uproject`.
  Headless test rounds support bots, a scripted route or a host and a joining client.
- **Doors.** The [Doors palette](DOORS.md) creates six styles of framed doors with hinged, sliding or raised
  movement. Preview wall cuts, edit dimensions and opening behaviour in Inspector, and resize with viewport handles.
  Built-in tutorials cover placement, editing and switches. Editable doors build for OpenSCCT.
- **Windows and glass.** The [Windows palette](WINDOWS.md) places scalable glass or complete framed windows
  in six shapes and three finishes. Framed windows cut editable walls; right-click inside an existing frame to fit
  linked breakable glass. These windows build for OpenSCCT and require Editor 0.2.5 or newer to reopen.
- **Light palette.** Drag ceiling, wall and portable fixtures from the Lights dock to place a mesh and editable
  light together, with one undo step. Raw Lights offers point, spot, local ambient fill, sunlight, colored and
  animated presets. Fixture choices use the installed map content; edit each light in Inspector and rebuild static
  lighting after changes.
- **The app.** Four views with wireframe, brush colour, textured, lit preview and lightmap density modes; Outliner,
  Layers, Inspector, Map, Surface, History, Log, Map Check, Classes, Bookmarks, Assets, Prefabs and References panels;
  select, move, rotate, scale, place, builder brush, face, vertex, clip, measure, GE and security tools; neighbour
  snap; a storey slider; rebindable shortcuts with stock, RE+, Hammer and Blender-like presets.
- **Geometry palettes and builder preview.** Open **Geometry** from Building or the builder toolbar for common
  floor slabs, walls, rooms, passages and other shapes. Drag a preset into a view or use **Use builder preview**.
  In **Builder Brush** (B), arrows move, square handles resize a dimension with the opposite face fixed, and circles
  adjust radii. **Place Here** previews surface contact; **Draw Box** draws a cube in a 2D view. **Add/Subtract** commits
  the preview; **Escape** restores the state before a gesture. The separate **Stairs** palette creates editable stair assemblies.
- **Side handles.** Select one brush in Select, Move or Scale and a blue handle shows on each of its sides. Drag a
  handle to push that side out or pull it in, with grid and neighbour snapping, while the other sides stay put: the
  way to resize a room, an opening, a window or a doorway. A side cut into several faces moves as one.
- **Surface connectors.** In Surface mode (U), hover an editable wall, floor or ceiling and click its '+' badge.
  Floors and ceilings offer hatch openings, shafts, rooms above/below and stair connections. Openings cut through
  the actual editable slab thickness. Connect Stairs seeds the first floor connection; choose another above or below.
- **Gameplay.** Ledge detection, flush and corner joins, GE IDs; event wiring and the event graph; missions; the
  mover, SMagicEvent, camera network, property set, zone action and zone tip workbenches; player-count rules, map
  outfits, native conveyors and crawlspaces for spies; the map's name, dossier, places, pictures and translations.
  **Link missions & objectives** in Building or Inspector opens the Missions panel in either workspace. Choose a
  mission while an objective or its device is selected to link that objective; choose an objective while devices
  are selected to link them. Without a compatible selection, the choosers just change the viewed target. Existing
  links are preserved and each edit can be undone.
  Use **Add objectives…** to check several existing objectives for a mission, then choose an objective and
  **Add devices…** to connect its computers, bomb targets or disks. Search keeps checked items when filtered.
  The chain-link icons add selected actors to the named target. **New mission**, **New objective** and **New device…**
  build a chain; the integrated Objectives palette also lets you drag devices into a view, linked to the chosen objective.
  Right-click a mission, objective or device in the map, Outliner or Missions tree and choose **Link to…** to search
  compatible actors, review the proposed links and create them together. Tree × buttons unlink without deleting actors; arrows change objective order for chained
  missions. Missions are **chained by default**: only the first objective is available, then each completion unlocks
  the next. The visible **Chained: one at a time** checkbox switches to allowing objectives together. Numbered tree
  rows show play order and availability. Mode, objectives to win and random selection are beside the checkbox;
  win and random counts are ignored while chained. The chosen objective's **Show on HUD** and **Award score** flags
  are also visible in Missions. Every edit can be undone. **Completion actions** reveals doors, messages and timing.
  **Hide while inactive** is off by default: inactive or unlinked devices remain visible in OpenSCCT, but cannot be
  used until activated. Set it for the chosen objective, or select a device to override that device alone. It also
  applies to devices linked later. Shared devices remain visible if any owner leaves hiding off, unless the device
  has its own override. Original-game exports keep the original game's visibility rules.
  **New zone…** creates a named sub-mission with a required objective count and an explicit **Unlock zones one at
  a time** choice. Its objectives are available together, and its parent activates it. For example, chain two zones
  in a Story mission, set Zone 1 to win after 2 of its 3 objectives, then Zone 2 unlocks when those 2 are complete.
  The tree shows the full nested hierarchy; select a zone to add its objectives or change its count, and use
  **Parent mission** to return and add another zone. Zones group gameplay logically; doors and routes can be opened
  using their Completion actions.
  The Classes panel also supports dragging actors into any view. Class names display in English; search accepts
  both the English name and original class path, which remains available in tooltips.
  GE dots use grid and neighbour snapping when moved or resized; ladder and pipe facing dots use rotation and
  neighbour angle snapping. The Move, Rotate and Scale tools snap GE selections too. Hold Alt to invert neighbour snapping.
- **Analysis.** Map Check with stable rule codes and fixes, a deep check of the compiled map (leaks, void, floating
  meshes, collision caps), the stealth light map, reachability and routes for each side, and the bots' nav graph.
- **Assets and prefabs.** An asset catalogue of the materials, meshes, textures and sounds a map can use, glTF and OBJ
  mesh import with generated collision, and 42 built-in prefabs with shaded previews, category/library filters,
  favourites and remembered settings. The common furniture, storage and industrial kit includes its own finishes.
  The editor indexes the prepared Steam assets and installed community map content for authoring. Open **Tools > Emitter Library** to browse,
  preview and place the 37 RE+ stock effects from installed OpenSCCT maps, save your own effects or import RE+ effect packs.
  Placed effects animate in the perspective viewport; **View > Show** includes particle visibility, pause and replay.
- **Sound authoring.** The toolbar's sound-library button opens **Sounds**: search installed sounds (including composite
  cues), import WAV/OGG files, preview with a waveform/timeline, seek, pause and loop, then place a source at the builder
  brush or drag a sound into a viewport. Edit volume, pitch and radius, use reach presets, or apply settings to multiple
  selected actors in one undo step. **In This Map** lists existing sources; double-click to frame one. Selected sources
  show their radius, and the Inspector's **Edit Sound…** opens the sound controls. **Listen in Map** previews distance and
  panning from the perspective camera, with **Solo Selected** for isolating sources; gameplay's zone occlusion and reverb
  are heard in Play. The toolbar's speaker button mutes every editor preview and remembers its state. Sound imports and
  their dependencies are included in SVMap builds; retained imported maps also use edited sound settings.
- **Find anything and guided lessons.** Ctrl+Shift+P searches commands, controls, placeables, classes, installed
  assets, prefabs and presets. Search **Laptop** to reveal its tile, or **tutorial** for 39 cancellable lessons with
  highlighted controls. Favourites, saved lesson progress and **Show me** help you find the next step.
  See [the command-palette guide](COMMAND-PALETTE.md).
- **Command line, scripting and MCP.** Everything the app does is also an `ose` command
  ([docs/CLI.md](CLI.md)). Scripts edit maps through change documents and queries, one shot or over a JSON-lines
  server, and can edit the map open in the editor as ghost proposals to accept or reject
  ([docs/SCRIPTING.md](SCRIPTING.md)). MCP clients can use the same tools through `ose mcp`.
  The editor can copy its [MCP configuration](SCRIPTING.md#mcp-for-mapping-agents).

## Texture and material authoring

See [Advanced materials](ADVANCED-MATERIALS.md) for texture-set import, animated textures, PBR/depth controls, optional displaced collision and the actual original-game compatibility matrix.

Sound rays can be toggled in **Sounds > Sound Rays** or **View > Show > Sound Rays**. The spherical radius guide stays visible for selected sources, and the ray setting is remembered between sessions.

## Original maps and updates

Importing or exporting an original PC map (`.sdc`) uses your own copy of Splinter Cell Chaos Theory Versus.
To use a local PS2 objective library, set `OSE_PS2_OBJECTIVES` to its folder. The [PS2 objective notes](PS2-OBJECTIVES.md) describe the ND133 and vial presets.

The editor updates itself. A few seconds after it starts it asks GitHub whether a newer version is out (Edit >
Preferences > General turns this off) and shows a link in the status bar; Update now downloads it in the background
and restarts into it with your map. Help > Check for Updates asks at any time.
