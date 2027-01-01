# Wine patches for VEGAS Pro 23 on Linux

**English** · [Português (Brasil)](README.pt-BR.md) · [Project overview](../README.md)

These changes target the Wine tree from Proton 11.0-3, `proton-wine-11.0-3` at commit `957ac7c` in [ValveSoftware/wine](https://github.com/ValveSoftware/wine). The repository contains no VEGAS application files.

| File | What it addresses |
| --- | --- |
| [01-uso-igual-ao-windows.patch](01-uso-igual-ao-windows.patch) | A black window on launch, a hidden main window, dragging files from Dolphin, accented filenames and opening a folder in the Linux file manager. |
| [02-travas-do-vegas.patch](02-travas-do-vegas.patch) | A crash when a transition receives an empty frame, access to freed effect memory and three deadlocks that freeze the editor. |
| [03-opencl-placa-de-video.patch](03-opencl-placa-de-video.patch) | GPU effects via OpenCL and notification when work completes through `clSetEventCallback`. |
| [04-tocar-depois-de-exportar.patch](04-tocar-depois-de-exportar.patch) | Playback after exporting audio or video on a computer with no microphone. |
| [05-nome-ao-salvar.patch](05-nome-ao-salvar.patch) | The Save As window opened with the focus on “Copy media with project”, so typing a file name had no effect. The name field now gets the focus. |
| [06-assinatura-dos-plugins.patch](06-assinatura-dos-plugins.patch) | VEGAS checks the second signature of its plugins and stopped with error -57. Wine now finds the certificate of that signature. |
| [mascara.py](../fontes/mascara/mascara.py) | AI Smart Mask at high precision, which crashed the editor on a 12 GB graphics card. |
| [nvcuda](../fontes/nvcuda/) and [msvcrt](../fontes/msvcrt/) | Modified Wine sources for GPU video decoding and a missing text function. |

## How the editor freezes

1. The main thread holds the project lock while waiting for an effect. The effect tries to acquire that lock 10,000 times at 10 ms intervals, freezing the editor for 100 seconds. That pattern appears 159 times in `vegas230.exe` version 23.0, build 302.
2. One thread holds the image memory lock while waiting for the GPU. A second thread holds the GPU lock while waiting for the image memory. Neither can proceed.
3. The preview thread keeps the GPU lock while it waits for a frame. The thread that reads that frame needs the same lock. Changing projects then waits for the preview forever.

The deadlock fix is limited to `vegas230.exe` and intervenes only when the threads are known to be waiting on each other.

## Playback after export

On the test system, Wine advertised “PulseAudio Input” even when no microphone was connected. After exporting, VEGAS tried to reopen that input. The request failed, leaving audio closed and preventing playback.

> An error occurred while starting playback. The request is not enabled for this device.

The patch makes Wine expose that input only when a capture source is available. **This change affects every application using the same Proton build.**

## AI Smart Mask at high precision

High precision is the default setting. Its model uses 32-bit numbers and needs about 7 GB of VRAM, plus what the editor already uses. [mascara.py](../fontes/mascara/mascara.py) converts the model that ships with your own copy of VEGAS and keeps the original next to it. It fixes the internal image size, resolves the shape calculations once and moves the 32 transformer blocks to 16 bits. The final layers square their values and exceed the 16-bit limit, so they stay in 32 bits.

```
pip install onnx onnxruntime numpy
python3 fontes/mascara/mascara.py aplicar "PATH_TO_VEGAS/App/models"
python3 fontes/mascara/mascara.py voltar  "PATH_TO_VEGAS/App/models"   # undo
```

Across 48 clicks on 4 images, the masks matched the original model by 99.97% at the median and 99.1% in the worst case. Each image took about 30% less time on the GPU.

## Test results

The December 31, 2026 tests ran on a separate copy of VEGAS under Bazzite and KDE, using a GeForce RTX 3060 with 12 GB of VRAM.

| Test | Result |
| --- | --- |
| Deliberate deadlocks in [prova.c](../testes/prova.c) | Resolved in about 0.5 seconds. Without the fix, the first wait ran to its timeout and the second never ended. |
| Forced GPU lock held by the preview thread | The editor froze without the fix. With it, 26 of 26 new projects opened and the longest pause was 1 second. |
| Mouse and keyboard editing | Cut, delete, undo, redo, move, trim, play, stop, drag media, effects and transitions, save and close. |
| AI Smart Mask, AI Auto Reframe, Color Match, LUT Filter, Scene Detection, Mesh Warp, Motion Tracker | Each one used through its own window, with a visible result. |
| Switching effects | 6 of 6 runs completed without freezing. |
| Combining transitions, video effects and audio effects during playback | 57 of 57 combinations completed. |
| Sequence that previously froze in 3 of 4 runs | Passed every retry. |
| Playing after audio and video exports without a microphone | Passed every patched run and failed every unpatched run. A connected microphone was not tested. |

The [editor test runner](../testes/robo/) also checks playback before export, after an audio export and again after a video export.

## Known issues

- AI Smart Mask at high precision can still crash VEGAS if the model has not been converted with `mascara.py`.
- VEGAS keeps rendered frames in VRAM and fills the card during long sessions. It frees them when memory runs out. In a test with 11.8 of 12 GB in use, AI Smart Mask at high precision still finished and produced a correct mask, but the first analysis took about 30 seconds instead of 7.
- The empty-frame guard did not trigger during testing. The original crash did not recur, so this test did not exercise the guard directly.
- The [installer](../instalar.py) was tested on one computer. Flatpak Steam, AMD and Intel cards have not been tested.

## Build environment

The [build scripts](../construir/) were written for a Fedora 45 container with `mingw64-gcc`. They expect the Wine source in `/b/src`, with the patches already applied using `git apply`, and the build tree in `/b/o`.

## License

The patches and the derivative Wine source files are licensed under the [GNU Lesser General Public License, version 2.1 or later](LICENCA-LGPL-2.1.txt).
