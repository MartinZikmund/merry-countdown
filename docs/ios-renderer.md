# iOS renderer

The iOS head draws through Uno's **WebGPU** renderer (wgpu on Metal), with Skia as the fallback. Every other head uses
Skia. This page says why, and how to switch back.

## Why not Skia

Skia on Metal builds a new shader the first time it meets each kind of content: a rounded card cut by the edge of the
screen, text inside a rounded clip, a gradient behind it. Each build takes about 10 ms, and it happens in the middle of
a frame. Settings scrolled for the first time built about 100 of them, which shows as a second of stutter. Later
scrolls are smooth because the shaders are kept until the app quits. iOS also keeps them on disk, so the first launch
after an install or update is the worst.

WebGPU builds its small, fixed set of shaders once at startup and none after.

Measured in November 2026 on the iPhone 17 simulator, Release build, Uno 7.1.0-dev, scrolling Settings for the first
time:

| | Skia | WebGPU |
| --- | --- | --- |
| Frames over 16 ms, opening Settings | 3 (worst 400–700 ms) | 0 |
| Frames over 16 ms, first scroll | 12–14 | 0–1 |
| Shaders built after startup | 160–180 | 0 |

The other heads don't show it as much: Vulkan and OpenGL compile shaders far faster than Metal compiles its source.

## Where it's set

`src/MerryCountdown/Platforms/iOS/Main.iOS.cs` registers the backends in order of preference, and the iOS
`UnoFeatures` in `MerryCountdown.csproj` add `WebGpu`. If WebGPU can't start, the app uses Skia.

To go back to Skia, remove the `WebGpu` feature and the `WebGpuBackend` line.

## What to watch

- Startup: WebGPU builds its shaders before the first frame. On a cold start the simulator spent about 1.7 s on them.
- Anything that looks different from the other heads. WebGPU in Uno is newer than Skia; report differences to
  [unoplatform/uno](https://github.com/unoplatform/uno).
- The scenes (`SKCanvasElement`) still render under WebGPU; checked on the simulator.
