# Development hardware and farm performance

[IndieKit](../../README.en.md) · [简体中文](hardware.md) · [Gameplay](gameplay.en.md) · [Art and voice](craft.en.md)

**Only the first row is needed for IndieKit.** The other rows document the game and the recording workstation to put the measurements in context. Minimum hardware requirements have yet to be measured.

| Use | Versions and tools | Scope |
| --- | --- | --- |
| IndieKit | Apple Silicon Mac, Apple Command Line Tools, Git, Python 3.11+, Godot 4.8 .NET arm64, .NET SDK 10.0.405, net10.0 | Generate projects, develop, run examples, build and test |
| *Tide Garden* development build | Godot 4.6.3 .NET, .NET SDK 8.0.428, net8.0, Newtonsoft.Json 13.0.3, Python 3.15.2, Bash | Game toolchain snapshot. The farm measurements used 4.6.3 |
| Local voice production | Python 3.12, MLX 0.32.5, mlx-audio 0.6.10, NumPy 2.5.5, SciPy 1.18.1, SoundFile 0.14.0, Transformers 5.27.1, FFmpeg, pypinyin 0.56.0 | Separate environment for Qwen3-TTS and Qwen3-ASR-0.6B-8bit. The client plays finished audio. The installer skips these tools |

## Workstation snapshot

- **Compute and memory** · Mac mini, Apple M6, arm64, 12 CPU cores (2 super, 4 performance and 6 efficiency), 12 GPU cores with Metal support, 24 GB unified memory.
- **OS and storage** · macOS 27.3. The project filesystem reports 931 GiB of capacity. This local installation of `.indie-tools` takes about 2.4 GiB, including 1.4 GiB of cached downloads. Budget separately for export templates, models, original audio, frame logs and backups.
- **Display and window** · The farm run used a 2560 × 1440 display at 144 Hz and a 2560 × 1288 game window targeting 60 FPS. The reference design size is 1360 × 850. Log the actual window size, render scale and refresh rate when profiling.

Run from the repository root. Initial setup needs network access and installs into `.indie-tools` beside the repository. For application export run `python3 setup.py --export` as well. Set `INDIE_TOOLS` if you move the tools. See the [quick start](../../README.en.md#quick-start).

```bash
uname -m
python3 --version
xcode-select -p
git --version
python3 setup.py
bash Template/Tools/dev.sh doctor
bash examples/check.sh
```

Look for `arm64`, `4.8.stable.mono` and `10.0.405`. Check GODOT, INDIE_TOOLS and PATH in the current shell if doctor picks up a different engine. Separate game, kit and studio dependencies before diagnosing version conflicts.

## How to repeat a farm run

These historical foreground measurements belong to *Tide Garden* V0.57 on one machine and one route. The published examples check rules and voice data. The farm scene and its sampler are outside their scope.

1. **Fix the workload.** Use an isolated save on a windy third day of spring. Fill 108 plots with 16 crop types. Keep normal view culling. Check that the player can water and harvest from the starting position and that inventory changes.
2. **Preserve quality and audio.** Use native scale, 4× MSAA, shadows, depth of field, reflections every frame, normal audio, VSync and a 60 FPS cap. Run the renderers sequentially with one foreground window.
3. **Follow the same route.** Capture 1,200 frames each of wind sway, repeated watering and continuous harvesting, 3,600 frames total. Rotate the camera by 0.0105, 0.0039 and 0.0039 radians per frame respectively. Use real time. Pause on focus loss and discard intervals and rolling windows across pauses. Avoid screenshots and forced collection during sampling.
4. **Check the work done.** Both final runs logged 22 waterings, 26 picks and 33 items added. Time between draw completion callbacks includes frame limiting, driver and synchronization waits. It cannot isolate GPU time or measure physical display presentation.

| Renderer and run | Sway FPS | Water FPS | Harvest FPS | Overall FPS | Frames over 19 / 25 ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| OpenGL original | 59.78 | 54.55 | 56.94 | 57.01 | 596 / 3 |
| OpenGL first optimization | 60.00 | 59.95 | 59.95 | 59.96 | 19 / 1 |
| OpenGL second run | 57.37 | 54.43 | 55.87 | 55.86 | 827 / 18 |
| OpenGL independent repeat of same build | 60.00 | 59.89 | 59.94 | 59.94 | 19 / 2 |
| Metal original | 59.94 | 60.00 | 60.00 | 59.98 | 2 / 1 |
| Metal first optimization | 59.93 | 60.00 | 60.00 | 59.98 | 1 / 1 |
| Metal repeat | 59.94 | 60.00 | 60.00 | 59.98 | 12 / 0 |

On this Mac, start with Metal and keep testing OpenGL. The same OpenGL build averaged 55.86 and 59.94 FPS on different runs. Report both. In the final watering phase, P95 / P99 / maximum frame intervals were 17.39 / 18.36 / 27.52 ms for OpenGL and 17.11 / 17.87 / 18.50 ms for Metal. A near-60 average can hide a visible hitch.

## Changes worth trying

- **Narrow occlusion work.** Reject objects far from the interaction with a bounding sphere, then check a box for large objects. Test camera, reflection and sunlight directions separately. Keep exceptions for fading canopies, underwater clipping and fishing. Orbit to check visibility of the spout, hand and fruit.
- **Preload the current character’s short lines and picking cues.** Use the existing cache when binding a save. Respect mute settings and never trigger playback. Between the original and final OpenGL runs, managed allocations on the first watering contact frame fell from 461,752 to 696 bytes. First harvest fell from 266,336 to 5,328 bytes. Figures include other work on those frames. Preloading shifts costs to loading. Retest character changes and cache eviction.
- **Check correctness, art and speed separately.** Test save migration, writing, restart and rollback on copies. Capture matching angles for visual review. Time a separate run. Remove local paths, hardware identifiers and save contents before sharing reports. For audio diagnostics, report mode, cache hits and latency.

Copy this header and log one phase of one run per row. Label cold starts and repeats. Record focus losses and the reasons for discarded runs.

```csv
build,os,chip,ram_gib,engine,renderer,viewport,scale,msaa,vsync,cap,audio,run,phase,frames,focus_losses,actions,items,fps,p95_ms,p99_ms,max_ms,over19,over25,allocated_bytes,notes
```
