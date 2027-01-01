# VEGAS Pro 23 Steam Edition on Linux

**English** · [Português (Brasil)](README.pt-BR.md)

[![Eclipse, a four-shot editing preview for the VEGAS Pro 23 compatibility project on Linux](preview.jpg)](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)

**[Download the interactive preview](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)** · [Test results](#test-results) · [Wine patches](consertos/README.md) · [Known issues](consertos/README.md#known-issues)

This project adapts Wine in Proton to run [VEGAS Pro 23 Steam Edition](https://store.steampowered.com/app/4006040/) on Linux. The patches address window visibility, file handling in KDE Dolphin, freezes during editing, OpenCL effects and playback after export.

**Experimental build.** You need your own Steam copy of VEGAS. This repository contains patches, modified Wine sources, build scripts and tests. An installer puts them in place. No VEGAS file is distributed here.

## Install

You need an NVIDIA card with its driver and OpenCL package, Steam as a native package, Python 3.10 or newer and `cabextract`.

1. In Steam, install VEGAS Pro 23 and **Proton 11.0** (Library › Tools).
2. In VEGAS Pro 23 › Properties › Compatibility, choose **Proton 11.0** and start VEGAS once. Steam runs the VEGAS setup at this point. The editor may close with an error, which is expected. Close it if it stays open.
3. Run the installer:

```sh
git clone https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port.git
cd Vegas-Pro-23-Steam-Edition-Linux-Port
./instalar.py
```

4. Restart Steam and change the compatibility setting to **Proton Vegas**.

The .NET step takes a few minutes and downloads about 120 MB from Microsoft.

The installer copies your Proton 11.0-3 and replaces nine Wine files in the copy. Your original Proton stays as it is. In the VEGAS prefix it installs Microsoft .NET 4.8, the signature fix and the NVIDIA video decoding libraries, then repeats the registration step that Steam runs when it installs VEGAS. It also converts the AI Smart Mask model to use less video memory and keeps the original file.

| Command | What it does |
| --- | --- |
| `./instalar.py --verificar` | Checks the installation without changing anything |
| `./instalar.py --remover` | Removes the Proton copy and restores the AI Smart Mask model |
| `./instalar.py --pastas` | Also links Desktop, Documents, Downloads and media folders in VEGAS to your Linux folders |
| `./instalar.py --sem-mascara` | Skips the AI Smart Mask conversion |

Run it again after Steam updates or verifies VEGAS. The installer was tested on one computer, with Bazzite and a GeForce RTX 3060. VEGAS opened from the new setup and completed an automated editing round with GPU effects. Flatpak Steam, AMD and Intel cards have not been tested.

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

AI Smart Mask at high precision needs the model conversion that the installer runs. See the [technical notes](consertos/README.md) for what each patch changes, how the three deadlocks occur.

## Repository guide

| Path | Contents |
| --- | --- |
| [instalar.py](instalar.py) | Installer. The compiled Wine files are in [pacote/](pacote/) |
| [consertos/](consertos/README.md) | Six Wine patches, their test results and limitations |
| [fontes/](fontes/) | Modified Wine source files for NVIDIA video decoding and text handling |
| [construir/](construir/) | Build scripts for the original Fedora container |
| [testes/](testes/) | Deadlock reproducer and editor test runner |
| [docs/](docs/) | Source for the interactive preview |

To edit the preview, open [docs/index.html](docs/index.html) locally. Run `python3 empacotar.py` from the repository root to rebuild the standalone HTML file.

This is an independent compatibility project. The Wine patches and derivative sources are covered by the [LGPL 2.1 or later](consertos/LICENCA-LGPL-2.1.txt). The preview includes [Inter under the SIL Open Font License 1.1](docs/assets/Inter-OFL.txt).
