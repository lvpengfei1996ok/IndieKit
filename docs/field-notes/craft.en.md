# From a gesture to a spoken line

[IndieKit](../../README.en.md) · [简体中文](craft.md) · [Gameplay](gameplay.en.md) · [Hardware](hardware.en.md)

Watch [Xiyin thank the player for a pearl](https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/xiyin.mp4) in the V0.65 development build. Listen for the short pause before “谢谢你” and watch the jaw return to rest. The shot uses the in-game camera, the shipped Mandarin line and its mouth data. The recording workflow dates to V0.41 and the art notes cover work through V0.64.1. The examples omit audition files, model weights and game voice banks.

## Art and modeling

| Symptom | Production change | Check in motion |
| --- | --- | --- |
| Faces wash out when orbiting the camera. Snow is too bright. | V0.42 shared seasonal colors across renderers and tuned direct light, ambient light and shadows separately for Metal and OpenGL. A material tag protects pale fur. | Use the same angle at dawn, noon, sunset and on a snowy night. Check that blush stays distinct from white fur. Inspect highlights on wet paths. |
| Watered plants move like rigid panels. | V0.57 grouped foliage, young fruit and fruit clusters separately. Reduce sway near the root, delay the fruit behind the branch and bend leaves on impact before they spring back. | Pick a tomato, pull a radish and carry a pumpkin. Wet marks may linger. Read watering status from the new crop’s own state. |
| Idle gestures interrupt a gift. The camera cuts off the umbrella. | V0.53 and V0.58 prioritized work, umbrellas and conversation over glances, pats and yawns. Show the crop the player selected. | Leave headroom for the umbrella in a rainy two-shot. Cancel the pose when walking away. A character facing away can skip a gesture. Charge the gift once. |
| Mug handles look angular. Highlights break up on fruit. | V0.64.1 chose tessellation by part size at load time and used analytic normals for spheres, rings and rounded blocks. Retain bones, pivots and clips. | Orbit under fixed light. Inspect cup rims, eyes, piped frosting and backlit fruit. Validate attachment points after reordering parts. Fall back to drawing the whole plant on mismatch. |

**Seven surfaces.** Show seams on floorboards, fiber direction on rugs, uneven curves in loose soil and fine bright edges on glaze. Cake layers, piped frosting and cushions each need a distinct profile. The game reserves negative U ranges on dedicated meshes for a shared shader to identify surfaces. Use a custom vertex channel if imported models already use negative UVs for tiling. Project window light indoors and use outdoor light on the terrace. Keep trim on chairs and tables clear of collision, grid and serving rules.

**Repeat the shot.** Lock camera, weather, time, scale and animation phase. Keep a Metal capture before the change, a Metal capture after it and a compatibility capture. The V0.64.1 review selected 13 sets of three, 39 images at 1440 × 900, native scale and 4× MSAA. The first wet soil boundary looked too straight. The team curved the edge and repeated the shot. Poses still varied slightly and shadows were deeper indoors in compatibility mode. Inspect close-ups after checking dimensions and duplicate frames.

## Producing Mandarin dialogue

```mermaid
flowchart LR
  A["Cast and subtitles"] --> B["Auditions"]
  B --> C["Record individual takes"]
  C --> D["Blind transcription and listening"]
  D -->|Misreading or voice drift| C
  D -->|Approved| E["Mix, encode and decode"]
  E --> F["Voice banks and index"]
  F --> G["Playback, pan and mouth motion"]
```

1. **Separate identity, text and pronunciation.** V0.41 kept 473 recordings and added 3,617. The 4,090 clips represent 4,062 distinct character and text pairs. Explicitly map world, mail and cast IDs to disambiguate names. The game looks up the speaker and exact subtitle including punctuation and line breaks. For a new project, consider stable role and line IDs as in the sample, with a separate subtitle revision history.
2. **Cast each voice.** The offline workstation used Qwen3-TTS VoiceDesign for original fictional characters and the Base model with approved original auditions. Give several characters the same neutral line. Try names, unstressed syllables, long letters and changes of mood. Keep the authorized reference, provenance and version. A seed alone cannot guarantee the same voice on another machine. Human recordings can enter the same editing process.
3. **Keep a separate reading script.** Keep the subtitle “雨小了，去看看新开的花吧。” while testing a different pause pattern such as “雨小了。去看看，新开的花吧。” Increment the take number. Keep originals and the chosen take. Trim any pronunciation cue and listen for a clipped onset. Resume from a list of failed lines.
4. **Transcribe blind, then listen.** Run local Qwen3-ASR without supplying the expected text. Compare syllables, unusual pauses, pace and voice similarity to prioritize review. Check names, sound words and characters with multiple readings first. Have a person judge homophones, short utterances and strong emotions. Listen at normal speed, alongside neighboring lines and in the scene.
5. **Decode the shipped audio.** Edit mono audio at 24 kHz. Adjust pauses, reduce excessive breath, preserve pitch during timing changes and set gain per line. Encode one MP3 per line. Decode it and check rate, sample count, finite values, correlation above 0.94 with the source and peak at most 0.997. These thresholds are specific to this pipeline. Listening remains essential.
6. **Ship the results.** The new recordings use 35 character banks. Index role, line, byte offset, length, purpose and optional mouth data. Verify bounds, total length, counts and checksums. Decode on demand with a 24-entry FIFO cache. Each of 21 residents has 60 openings and 24 seasonal or weather endings for 30,240 possible greetings. Try a whole line first. Join only pairs explicitly marked for composition.

## Keep the voice with the speaker

[VoiceMix.cs](../../examples/gameplay/VoiceMix.cs) works in the horizontal plane. Place the listener at the player and pass the camera’s normalized horizontal right vector. Keep full gain within 2.5 world units and fade to zero at 14. Project onto the right vector and limit pan to ±0.66. Smooth with `1 − exp(−14 × dt)`. Orbiting reverses the stereo image. Zoom alone should leave gain unchanged.

- Follow street speakers in space. Center choices and narrated letters. Cancel old narration on page turns, letter close or area exit, clearing speaker and pan. Keep captions long enough for speech while allowing input.
- Three underwater characters use energy from the decoded audio every 25 ms, or 600 samples at 24 kHz. Append a closed frame. Interpolate at the actual playback position and animate only the active speaker’s jaw. Keep gestures and expressions when muted. Energy estimates openness only and cannot identify phonemes.
- To extend [IndieKit’s Sound.cs](../../Template/Runtime/Sound.cs), add a dedicated Voice bus and volume control alongside Music, Ambience and Effects. Duck music during speech and restore it on completion or interruption. Preload common greetings silently before entering a scene.

## Try it locally

Run from the repository root with Python 3.11+ and the standard library. These commands validate data without downloading models or generating speech.

```bash
python3 examples/voice/voice.py examples/voice/lines.json
python3 -B -m unittest discover -s examples/voice -v
```

The [sample sheet](../../examples/voice/lines.json) contains original placeholder dialogue. The first command checks the sheet alone and prints `VOICE_SHEET_OK 2`. For your own recordings, copy the sheet outside the repository and place files at the relative paths. Set `reviewed` to `true` for each take after checking permission and listening to it.

```bash
mkdir -p ../voice-work/keeper ../voice-work/post
cp -n examples/voice/lines.json ../voice-work/lines.json
# Put approved WAVs in keeper and post. Update paths and review flags in the copy.
python3 examples/voice/voice.py ../voice-work/lines.json --audio ../voice-work --out ../voice-work/index.json
```

The [tool](../../examples/voice/voice.py) checks role and line keys, path containment, review flags, truncation, duration, sample rate, level and clipping risk. Supply mono 24 kHz PCM16 WAVs up to 30 seconds. JSON retains relative paths, subtitles, modes, peaks, sample counts and mouth data. Reading scripts and take numbers stay out. Existing output files are protected. The example handles WAVs only. It omits the original MP3 packer, transcription system and models. After the five synthetic tests, listen on headphones for distance, turns, joined lines, interruption and muting.
