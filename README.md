# VEGAS Pro 23 Steam Edition on Linux

**English** · [Português (Brasil)](README.pt-BR.md)

[![Eclipse, a four-shot editing preview for the VEGAS Pro 23 compatibility project on Linux](preview.jpg)](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)

**[Download the interactive preview](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)** · [Test results](#test-results) · [Wine patches](consertos/README.md) · [Known issues](consertos/README.md#known-issues)

This project adapts Wine in Proton to run [VEGAS Pro 23 Steam Edition](https://store.steampowered.com/app/4006040/) on Linux. The patches address window visibility, file handling in KDE Dolphin, freezes during editing, OpenCL effects and playback after export.

**Experimental build.** You need your own Steam copy of VEGAS. This repository contains patches, modified Wine sources, build scripts and tests. It does not distribute VEGAS or a ready-to-use installer.

## Try the 16-second preview

Download **VEGAS.html** and open it in a browser. Pick a shot or drag the playhead to explore a wide shot, a cut, a dissolve and a color grade. Press Space to play or pause. The preview works offline. Switch to **PT-BR** at any point.

*Eclipse* is a browser demo. The results below come from separate tests in the editor.

## Test results

The December 31, 2026 tests used Bazzite, KDE, a GeForce RTX 3060 with 12 GB of VRAM and a custom build of Proton 11.0-3.

| Test | Observed behavior |
| --- | --- |
| Launch | The main window appeared on **24 of 24** launches after the fix. It had stayed hidden on 3 of 24. |
| Editing | The first run of round 10 included 15 play/stop cycles, 20 applications of the same transition and 20 cut/delete operations. |
| File handling | The test system could open `.veg` projects from Dolphin and reveal source media in its folder from VEGAS. |
| Effects | Round 10 completed twice. The third run froze on Motion Blur, and a separate Z-Depth test reported an error. |
| Freeze regression tests | **6 of 6** effect-switching runs and **57 of 57** combinations of transitions, video effects and audio effects completed during playback. |
| Playback after export | Without a microphone, playback resumed after audio and video exports in every patched run. Every unpatched run failed. A connected microphone has yet to be tested. |

AI Smart Mask at high precision needs the model conversion described in the technical notes. See the [technical notes](consertos/README.md) for what each patch changes, how the three deadlocks occur and which parts of the setup still need documentation.

## Repository guide

| Path | Contents |
| --- | --- |
| [consertos/](consertos/README.md) | Four Wine patches, their test results and limitations |
| [fontes/](fontes/) | Modified Wine source files for NVIDIA video decoding and text handling |
| [construir/](construir/) | Build scripts for the original Fedora container |
| [testes/](testes/) | Deadlock reproducer and editor test runner |
| [docs/](docs/) | Source for the interactive preview |

To edit the preview, open [docs/index.html](docs/index.html) locally. Run `python3 empacotar.py` from the repository root to rebuild the standalone HTML file.

This is an independent compatibility project. The Wine patches and derivative sources are covered by the [LGPL 2.1 or later](consertos/LICENCA-LGPL-2.1.txt). The preview includes [Inter under the SIL Open Font License 1.1](docs/assets/Inter-OFL.txt).
