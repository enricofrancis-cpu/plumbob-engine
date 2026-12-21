# Plumbob Engine — Intel Mac (experimental)

This fork's `feature/intel-macos-x64` branch adds an **Intel x86-64** macOS build.
The upstream project's `Plumbob-Engine-macOS-arm64.zip` is **Apple Silicon only**.
Do not try to use that build on a 2019 Intel MacBook Pro.

## Download the Intel test build

1. Open **Actions** in this repository and select **Intel Mac build (Plumbob Engine)**.
2. Choose a successful run on the `feature/intel-macos-x64` branch.
3. Under **Artifacts**, download `Plumbob-Engine-macOS-x64`. The Actions artifact ZIP contains a second ZIP; extract both.
4. Move `Plumbob Engine.app` into Applications. Control-click and select **Open** the first time, if Gatekeeper blocks an unsigned app.
5. When prompted, select a **copy** of the original Sims 1 Complete Collection installation directory containing `GameData` and `UIGraphics`. The game assets are not included in this build.
6. Preserve the original game files and Parallels installation. Engine saves are kept separately at `~/Library/Application Support/PlumbobEngine`.

This is an experimental build, not a verified playability guarantee. Test launch, neighborhood selection, loading a lot, saving/reloading, textures, audio, and Metal lighting on the actual Intel Radeon Pro Mac.

If the app fails, press **Cmd+Shift+L** to open logs when possible, or inspect `~/Library/Application Support/PlumbobEngine`. Attach `latest.log` to a GitHub issue without including personal paths or game assets.

## Build locally on an Intel Mac

Requires macOS 14+, .NET 9 SDK, Homebrew and SDL3.
```bash
brew install sdl3
MACOS_RUNTIME_ID=osx-x64 bash tools/package_release.command 0.9.9
```
Output: `dist/Plumbob-Engine-macOS-x64.zip`. Both the game executable and bundled SDL3 dylib are validated as x86-64 Mach-O files. The ARM64 release remains the packaging script's default.

## Notes

- Uses SDL3's macOS Metal GPU backend rather than Windows graphics wrappers.
- Existing `.metallib` / `.msl` shaders are included but gameplay rendering on an Intel Radeon Pro has **not** been confirmed.
- No redistributable Sims 1 copyrighted content is embedded.
- This branch does not change upstream main's release workflow.

## Intel Mac performance build (December 21, 2026)

Three player logs showed the previous Intel version used **pixelDensity=2** in
an initial 1160x820 window, rendering **2320x1640** pixels, and as many as
**4096x2560** pixels when enlarged. Lot performance was usually **19–48 FPS**
with most frame time in `swapchain`. The engine also reported occasional
multi-hundred-millisecond input/UI stalls, plus a ~25-second lot-loading UI
stall. The latter may require separate work if it persists.

To avoid unnecessary GPU work, the **Intel macOS build now defaults to standard
1x backing resolution**, reducing framebuffer pixels by approximately 75% at
the same logical window size. This leaves Metal, lighting, shadows, seasons,
character rendering and 2x MSAA **unchanged** for a clean comparison.

Other platforms (including Apple Silicon macOS) retain their previous
high-density default. To opt back in to Retina on Intel, launch the executable
with `--retina` or `PLUMBOB_MAC_RETINA=1`; `--no-retina` or
`PLUMBOB_MAC_RETINA=0` explicitly requests standard density. CLI switches
override the environment variable.

To compare, run the **same house, zoom, window size, and graphics options** for
at least one minute, then press **Cmd+Shift+L**. Check `latest.log` for
`Window pixel density preference`, `First frame presented`, and
`Performance:` (FPS, `swapchain`, `encode`, stalls). Remember the current build
is experimental: the reduction in GPU work is predictable, but actual FPS,
cursor scaling and fullscreen behavior still need testing on the owner's Mac.
