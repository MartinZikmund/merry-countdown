# Merry Countdown on Xbox

Run the app on an Xbox in Developer Mode (and on a Windows PC) through Uno's Skia UWP CoreWindow host. The head lives in
[`src/MerryCountdown.Uwp`](../src/MerryCountdown.Uwp). It is a test-signed sideload, not a Store build: its identity is
`UnoPlatform.MerryCountdown.Uwp`, never the real Store one.

## How it works

`MerryCountdown` is a single-project Uno.Sdk app whose target frameworks a UWP project can't reference. So:

1. `build-local.ps1` publishes the `net10.0-desktop` target framework-dependent (the "payload") into
   `src/MerryCountdown.Uwp/obj/MerryPayload/`.
2. The UWP head packages the payload as content. `Program.cs` loads its assemblies through
   `AssemblyLoadContext.Resolving`.
3. Every Uno assembly is built from a checkout of the host branch (`-UnoHostSrcDir`), not from the Uno.WinUI package the
   payload compiled against. Both have assembly version 255.255.255.255, so the head's copy wins.

`global.json` pins Uno.Sdk 7.1.0-dev.61 to match the host branch. Move it back when the host ships in a release.

## Build and run

Needs Developer Mode, Visual Studio's MSBuild, and a checkout of `unoplatform/uno` on the UWP host GPU branch.

```powershell
cd src\MerryCountdown.Uwp
.\build-local.ps1 -UnoHostSrcDir D:\Work\uno\uno-worktrees\skia-uwp-host-merry\src   # loose layout, registered and launched
.\build-local.ps1 -Msix                                                              # signed .msix under AppPackages
.\deploy-xbox.ps1 -XboxIp <console ip>                                               # install, launch, screenshot
.\deploy-xbox.ps1 -XboxIp <console ip> -SkipInstall -LaunchArgs display=1           # straight into the Family Display
```

`-Msix` signs with a `CN=UnoUwpHostSampleTest` certificate from `CurrentUser\My`; install it into the console's trusted
people (or use Device Portal, which accepts it) first.

## What the Xbox gets

- Rendering is GPU (ANGLE) with a software fallback. `deploy-xbox.ps1 -RenderStats` logs frame times.
- The shell pads itself with `VisibleBoundsPadding`, which is how the TV safe area reaches the app.
- Verified on a Series X: the safe area is respected, Home is focused for the gamepad on launch, and the scene runs smoothly.
- Store, billing and the parent gate behave as on desktop: no billing, so everything is free.
- Sound effects go through `MediaPlayer`, which has no backend here. They fail quietly (see `MediaSoundOutput`).
