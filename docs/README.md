# Docs

One page per topic. Keep it that way — see [`.claude/rules/docs.md`](../.claude/rules/docs.md).

## Building & tooling

- [building.md](./building.md) — target frameworks, per-platform prerequisites, build and run commands.
- [worktree-identity.md](./worktree-identity.md) — per-worktree package identity, so two git worktrees can be installed and run side by side.
- [xaml-styler.md](./xaml-styler.md) — XAML formatting rules and how CI enforces them.

## Architecture

- [app-bar.md](./app-bar.md) — the sticker tabs at the top of the app, how they share the title bar on Windows, the customize button, and the badge that says a new door is waiting.
- [app-name.md](./app-name.md) — the English and Czech app name, and every place it lives: strings, Windows manifest, Android label, iOS bundle.
- [big-day.md](./big-day.md) — which day the countdown runs to: Christmas Eve, Christmas Day or a day of the family's own, and where it is set.
- [compact-overlay.md](./compact-overlay.md) — the small always-on-top countdown window, and why only WinUI offers it.
- [countdown-sign.md](./countdown-sign.md) — the choosable signs and countdown styles on Home and Family Display, and how to add a sign.
- [dialogs.md](./dialogs.md) — how every dialog gets the app look and the chosen theme, and why its template is a copy.
- [door-content.md](./door-content.md) — what is behind the doors, the rules for jokes, facts and videos, and Czech typography.
- [door-wall.md](./door-wall.md) — how the 24 doors are drawn, opened and fitted to the screen.
- [family-display.md](./family-display.md) — the full-screen mode for a TV or phone: how it fits landscape and portrait screens, the safe area, and the fun fact and wishes options.
- [ios-renderer.md](./ios-renderer.md) — why the iOS head draws through WebGPU instead of Skia, what was measured, and how to switch back.
- [json-aot-serialization.md](./json-aot-serialization.md) — `JsonSerializerContext` conventions for AOT-safe, trim-safe JSON serialization.
- [keep-screen-on.md](./keep-screen-on.md) — the setting that stops the screen sleeping, how it combines with Family Display and window visibility, and what each head uses.
- [localization.md](./localization.md) — adding strings, plural forms for counted things, names in Czech, and the Czech house style.
- [parent-gate.md](./parent-gate.md) — the grown-ups' question: what sits behind it, the 15-minute memory and the switch that turns it off.
- [performance.md](./performance.md) — how to measure scene frame times and the app's memory, what was found and fixed, and what is still unmeasured.
- [photos.md](./photos.md) — family photos behind the countdown: the Photos scene, the switch for any scene, and how old settings are carried over.
- [scene-drawing.md](./scene-drawing.md) — the layers a scene is painted in, the rules that keep it looking right at every size and in front of a photo, and how to look at it.
- [scene-shake.md](./scene-shake.md) — what each scene does when the device or the window is shaken, and how a shake is told apart from a drag.
- [scene-taps.md](./scene-taps.md) — what each scene does when tapped, and how to make something tappable.
- [sound-effects.md](./sound-effects.md) — which taps make which sounds, what plays them on each head, how to add one, and who made them.
- [views.md](./views.md) — `ViewBase<TViewModel>`, `IViewBase`, and how views resolve their view models.
- [welcome-tips.md](./welcome-tips.md) — the two tips a new family sees once, when they show and how to add one.
- [wish-letter.md](./wish-letter.md) — the Wishes page: the pinned add bar, picture-first wishes, undo, and what sending needs.
- [wish-pictures.md](./wish-pictures.md) — the picture picker on the Wishes page, and how to add a picture to it.

## Release

- [android-packaging.md](./android-packaging.md) — building the Google Play `.aab`, the first manual upload, signing secrets and the version code.
- [ios-packaging.md](./ios-packaging.md) — building the App Store `.ipa`, TestFlight uploads, signing secrets and the Xcode version.
- [store-art.md](./store-art.md) — the screenshot and key art templates, how to capture the app for them, and `render.py`.
- [store-listing.md](./store-listing.md) — the store text in English and Czech, and how the Microsoft Store, Google Play and App Store graphics are made.
- [store-setup.md](./store-setup.md) — what to create in each store before the full version can be sold, and how to test the paywall without one.
- [versioning.md](./versioning.md) — the Dev/Prod channel model, git-height versions, side-by-side identity.
- [versioning-migration.md](./versioning-migration.md) — applying that model to an existing app.
- [windows-packaging.md](./windows-packaging.md) — building the Store `.msixupload`, and what keeps the Windows package small.

## Design history

- [superpowers/](./superpowers/) — specs and implementation plans kept for context on why things are shaped the way they are. Not reference documentation.
