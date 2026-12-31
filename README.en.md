<div align="center">

# IndieKit

**A starter kit for cozy 3D life sims and exploration games** · Godot 4.8 .NET · C# · Apple Silicon Mac

[简体中文](README.md)　·　English　·　[Quick start](#quick-start)　·　[Architecture](#architecture)　·　[MIT](LICENSE)

![Tide Garden gameplay. A gardener meets a feathered mail carrier in the vegetable patch on Windbud Island.](docs/media/garden.webp)

**Tide Garden gameplay**　 [▶ 33 seconds with sound · MP4](https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/tide-garden.mp4)　·　[Footage credits](docs/media/README.md)

</div>

IndieKit collects development practices from *Tide Garden* (《潮汐小院》) in a runnable project. Start with a small space where a player can walk, gather items and turn in a quest. Bring in your own models, animation and sound as the game takes shape. The kit includes a project generator, save handling, regression tests and a local build pipeline.

## Tide Garden field notes

| Start with a question | Implementation and checks |
| --- | --- |
| [Who gets the last tart?](docs/field-notes/gameplay.en.md) | Breeding, beehives, fishing, aquariums, dinosaur companions, two dining rooms and four branches. Trace reservations, payouts and save migration |
| [How does a character speak in motion?](docs/field-notes/craft.en.md) | Mesh refinement, seven materials, gesture priority, Mandarin auditions and retakes, spatial voices and jaw motion |
| [Why can 60 FPS feel uneven?](docs/field-notes/hardware.en.md) | Development hardware, toolchains, seven farm runs, audio preloading, occlusion and a profiling worksheet |

These notes cover V0.39 through V0.64.1. After setup, run `bash examples/check.sh` from the repository root to exercise [game rules](examples/gameplay/Rules.cs), [voice positioning](examples/gameplay/VoiceMix.cs) and the [dialogue checker](examples/voice/voice.py). These standalone examples stay outside generated projects.

## From the garden to the sea

<table>
<tr>
<td width="50%"><img src="docs/media/harbor.webp" alt="The sail folds at the old pier, revealing the character on deck."></td>
<td width="50%"><img src="docs/media/whale.webp" alt="A rider circles a submerged palace on a blue whale. The saddle follows the curve of its back."></td>
</tr>
<tr>
<td><strong>The old pier · Environment art</strong><br>Red trim, a gold star and reflections in the shallows draw the eye to the landing. The sail folds to clear the view of the rider.</td>
<td><strong>Whale ride · Modeling and motion</strong><br>Follow the markings along the whale’s spine to the tail. The saddle straps and the rider follow the curve of its back through the turn.</td>
</tr>
</table>

**Try headphones.** The [gameplay reel](https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/tide-garden.mp4) keeps the original Mandarin voices, ambience and effects. Music was switched off during capture.

| Time | What to watch and listen for |
| --- | --- |
| 00:00 | Two residents speak. Watch their expressions and the coral artisan’s tiny hammer. |
| 00:10 | The rider mounts the whale as the camera swings from a gilded dome toward glowing rings. |
| 00:15 | The sounds of the waterfront give way to vendors calling across the market. |
| 00:25 | A whistle gives way to the rhythm of the wheels. Steam trails behind the train around a bend. |

> **What ships with IndieKit**　The footage comes from *Tide Garden*, a separate game. The repository includes the framework and a minimal interaction scene. The full game, character models, maps and audio source files stay with the creator. Your first launch opens the kit’s test scene.

## Quick start

### 1. Check your Mac

Use an Apple Silicon Mac with **Python 3.11 or later**, Git and Apple Command Line Tools. Confirm that the first command prints `arm64` and the other commands return versions or a developer tools path.

```bash
uname -m
python3 --version
git --version
xcode-select -p
```

If needed, run `xcode-select --install` and install a current [Python build for macOS](https://www.python.org/downloads/macos/).

### 2. Install the pinned toolchain

```bash
git clone https://github.com/lvpengfei1996ok/IndieKit.git
cd IndieKit
python3 setup.py
bash Template/Tools/dev.sh doctor
```

The first install needs internet access. The script checks download digests and installs tools in a hidden `.indie-tools` directory beside the repository. Your system SDK stays intact. Look for `4.8.stable.mono` and `10.0.405` in the output.

### 3. Generate a game

Run these commands from the **IndieKit root**. The Finder shortcut is named `创建新游戏.command`.

```bash
python3 create.py CloudPost "Cloud Post" --git --check
cd ../CloudPost
bash Tools/dev.sh run
```

`CloudPost` is the project and directory name. `Cloud Post` is the display title. The generator initializes a local Git repository and runs the build, rules and scene checks. Look for `INDIE_RULES_OK` and `INDIE_SCENE_OK`. If the directory already exists, choose another project name.

The starter UI and most command output are in Chinese. Move with **WASD / arrow keys**. Press **E / Space** near a pickup and return to the delivery point with all three items. **M** toggles mute, **Esc** pauses, **F5 / F9** save and load, and **Tab** cycles through three slots. Some Mac keyboards require Fn.

### 4. Add a fourth pickup

Stay in **CloudPost**. Quit the game, open `Content/level.json` and replace only the value of `Points` with this array.

```json
[
  { "Id": "cove",    "X": -4.6, "Z":  1.4 },
  { "Id": "hill",    "X": -2.8, "Z": -2.1 },
  { "Id": "pier",    "X":  4.7, "Z":  0.3 },
  { "Id": "orchard", "X":  2.5, "Z":  2.0 }
]
```

```bash
bash Tools/dev.sh full
bash Tools/dev.sh run
```

Switch to an unused slot. The target count should change from **3** to **4**, with a new pickup to the right of the spawn point. Saves track pickups by `Id`, so keep existing IDs when moving objects. Valid coordinates are X ±6 and Z ±3.5.

### 5. Bring in your art and sound

| Task | Start here | Check in play |
| --- | --- | --- |
| Lighting, palette and camera | [Island.Build](Template/Game/Island.cs) | Compare silhouettes and target readability from the same camera position. |
| Characters and props | Place a GLB in `Assets/`. Instantiate it under the relevant node in `Island.Build`, keeping the position updates in `Island.Update`. | Align the pivot at the feet, check forward direction, turn and walk to the boundary. |
| Effects and mixing | [Sound.Click](Template/Runtime/Sound.cs) supplies pickup and delivery cues. Route your streams to `Effects`, `Ambience` or `Music`. | Trigger pickups in succession, mute and restart. A completed quest should stay silent on a second turn-in. |

Open the editor with `bash Tools/dev.sh editor`. Run `bash Tools/dev.sh proof` to capture the start and finish in the printed `.work/` subdirectory. This check uses a silent audio driver. Use `bash Tools/dev.sh run` to listen.

### 6. Export a local Mac build

From **CloudPost**, with both projects still side by side, run the following commands. The first export setup downloads roughly 1.2 GB of templates plus the matching runtime packages.

```bash
python3 ../IndieKit/setup.py --export
bash Tools/dev.sh export
```

The script runs the full suite, writes `Builds/macOS.*/CloudPost.app`, launches it headlessly and rebuilds the development project. This targets local ARM64 playtesting. Plan for signing, notarization and testing on other machines before distribution.

## Architecture

![Controls and level data feed Main, which coordinates progress, persistence, the scene and sound. Separate checks cover rules, scenes and export.](docs/architecture.svg)

For each pickup, [Main.Interact](Template/Game/Main.cs) checks distance and [Progress.Collect](Template/Core/Progress.cs) rejects duplicate IDs. Only a successful state change triggers the sound and a [save](Template/Core/Storage.cs). The scene and HUD read that same state on the next frame. The rules have no Godot dependency and can be tested independently.

| Run in the generated project | Coverage |
| --- | --- |
| `bash Tools/dev.sh test` | [Pure C# rules](Template/Tests/Program.cs), migrations, backup recovery and protection against overwriting newer saves |
| `bash Tools/dev.sh check` | Build, rules and [headless Godot interactions](Template/Game/Checks.cs) |
| `bash Tools/dev.sh full` | Adds 1,000 seeded randomized rounds and repeated save operations |
| `bash Tools/dev.sh proof` | Windowed run with two screenshots |

<details>
<summary><strong>Troubleshooting</strong></summary>

- **Engine or SDK missing** – Run `python3 setup.py` from the kit root. For a project moved outside the original tree, set `export INDIE_TOOLS="/absolute/path/to/.indie-tools"` in your shell, then run `doctor` again.
- **Import hangs** – Check `import.log` in the printed log directory. The editor needs a local communication port. Screenshots also need a graphical desktop.
- **Changes seem to disappear after loading** – Try an empty slot. Development, automated tests and exported builds use separate `Development`, `Checks` and `Profiles` directories.

</details>

Further reading in Chinese · [Project manual](Template/README.md) · [Design notes](Template/Docs/设计.md) · [12 development prompts](Template/Prompts/提示词库.md) · [Contributor instructions](Template/AGENTS.md)

## License

The framework code, documentation and architecture diagram are available under [MIT](LICENSE). The creator retains rights to the [Tide Garden footage and recorded audio](docs/media/README.md). The bundled ZCOOL KuaiLe font uses [SIL OFL 1.1](Template/Assets/ZCool-OFL.txt).
