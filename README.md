<p align="center">
  <img src="docs/images/icon.png" width="128" height="128" alt="Merry Countdown icon: a snowy Christmas tree with a gold star on top" />
</p>

<h1 align="center">Merry Countdown</h1>

<p align="center">
  <b>How many sleeps until Christmas? 🎄</b><br />
  A big, cosy countdown, an advent calendar with a surprise behind every door,<br />
  and a wish list for every kid in the family.
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PBWQ0DVQ3F3"><img src="https://get.microsoft.com/images/en-us%20dark.svg" height="58" align="middle" alt="Download from the Microsoft Store" /></a>
  <a href="https://play.google.com/store/apps/details?id=dev.mzikmund.merrycountdown"><img src="https://play.google.com/intl/en_us/badges/static/images/badges/en_badge_web_generic.png" height="86" align="middle" alt="Get it on Google Play" /></a>
</p>

<p align="center">
  <sub>No ads. No accounts. No tracking. Just Christmas. &nbsp;·&nbsp; <a href="https://mzikmund.dev/Apps/MerryCountdown">Take the full tour at mzikmund.dev</a></sub>
</p>

<p align="center">
  <img src="docs/images/home.webp" width="820" alt="The Merry Countdown home screen: a wooden sign reading 13 sleeps hangs over a snowy village at night" />
</p>

<p align="center">
  <img src="docs/images/phone-sleeps.webp" width="190" alt="The countdown on a phone: 13 sleeps above the snowy village, with two family events listed" />
  <img src="docs/images/phone-doors.webp" width="190" alt="Advent doors on a phone, 11 of 24 opened, with a switch between Emma and Leo" />
  <img src="docs/images/phone-door.webp" width="190" alt="An opened door on a phone revealing a kind thing to do" />
  <img src="docs/images/phone-wishes.webp" width="190" alt="Emma's wish list on a phone: a letter to Santa with four wishes" />
</p>

## What's inside

Five little doors worth opening:

- 🌙 **Count the sleeps.** A big animated scene kids can read before they can read. Tap the snowy village and it
  reacts. Tap anywhere else and you get sparkles, because of course you do.
- 🚪 **A little surprise every day.** 24 advent doors hide jokes with a hidden punchline, festive facts, little
  missions, kind deeds and Christmas videos. Every opened door keeps its sticker, the doors shuffle themselves every
  year, and they wait patiently if you miss a day.
- 💌 **A letter from every kid.** To Santa or to Ježíšek, whoever does the deliveries at your place. Write a wish, or
  pick pictures if you can't write yet, sign the letter and watch it fly away.
- 📺 **Family Display.** Leave it running on a TV or tablet all advent: the scene, the sleeps, the clock and a card for
  every kid. It keeps the screen awake and drifts gently to protect the panel.
- 🪟 **Christmas in the corner of your screen.** On Windows, a small always-on-top window keeps the countdown going
  during homework, games and, allegedly, work.

<p align="center">
  <img src="docs/images/doors.webp" width="355" alt="The advent doors screen with 24 colourful arched doors, some open with a sticker inside, the rest locked" />
  <img src="docs/images/wishes.webp" width="455" alt="The wish list screen: a letter starting Dear Santa with four wishes and a grid of pictures to pick from" />
</p>

<p align="center">
  <img src="docs/images/family-display.webp" width="427" alt="Family Display in full screen: the countdown sign, the date and time, and cards for Emma and Leo above a fact of the day" />
  <img src="docs/images/mini.webp" width="380" alt="The mini countdown window showing 13 sleeps and a ticking clock" />
</p>

### Pick a scene

The snowy village and a snow globe you can shake are free. Northern lights, a cosy fireplace and a toy train come
with Pro.

<p align="center">
  <img src="docs/images/scene-village.webp" width="198" alt="Snowy village scene with lit houses and a decorated tree under a full moon" />
  <img src="docs/images/scene-aurora.webp" width="198" alt="Northern lights scene: green and purple aurora above a snowy cabin" />
  <img src="docs/images/scene-fireplace.webp" width="198" alt="Fireplace scene: a brick fireplace with three stockings and presents on the floor" />
  <img src="docs/images/scene-train.webp" width="198" alt="Toy train scene: a colourful steam train rolling through snowy hills" />
</p>

### Made for little ones

- ⭐ **Nothing leaves your device.** Names, wishes and photos stay put unless a grown-up shares them.
- 🔒 **A grown-up check.** Purchases, videos and sharing sit behind a multiplication question. Kids are smart, but
  times tables still work.
- 🧸 **No reading required.** Pictures and big buttons, and a number of sleeps anyone understands.
- 🔔 **Your kind of Christmas.** English and Czech, Santa or Ježíšek, Christmas Eve or Christmas Day.

### Free and Pro

Free for the whole advent, with one optional upgrade. It's a single purchase, not a subscription, so there's nothing
to renew.

| | Free | Pro |
| --- | :---: | :---: |
| Countdown, 24 doors, Family Display | ✓ | ✓ |
| A wish list and doors for every kid | ✓ | ✓ |
| Christmas Eve or Day, Santa or Ježíšek | ✓ | ✓ |
| Scenes | 2 | 5 |
| Your own photos as a slideshow | | ✓ |
| Personal messages behind doors | | ✓ |
| Countdowns to birthdays and family events | | ✓ |
| Exact time of the big moment | | ✓ |

## Where to get it

| Platform | |
| --- | --- |
| 🪟 Windows | [Microsoft Store](https://apps.microsoft.com/detail/9PBWQ0DVQ3F3) |
| 🤖 Android | [Google Play](https://play.google.com/store/apps/details?id=dev.mzikmund.merrycountdown) |
| 🍎 iPhone and iPad | On its way. The App Store listing isn't live yet. |
| 🐧 macOS, Linux and the web | No store listing, but the code is right here: [build it yourself](#build-from-source). There's no billing there, so everything is unlocked. |

All of it comes from one C# and XAML codebase, built with [Uno Platform](https://platform.uno) 7. The scenes are
drawn with SkiaSharp, so the snow falls the same everywhere.

## Build from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The Uno.Sdk version is pinned in
[`global.json`](global.json) and restores from NuGet on its own.

```bash
git clone https://github.com/MartinZikmund/merry-countdown.git
cd merry-countdown
dotnet tool restore

# Desktop (Windows, macOS, Linux): the quickest head to build
dotnet run --project src/MerryCountdown/MerryCountdown.csproj -f net10.0-desktop

# Unit tests
dotnet test tests/MerryCountdown.Core.Tests/MerryCountdown.Core.Tests.csproj
dotnet test tests/MerryCountdown.Scenes.Tests/MerryCountdown.Scenes.Tests.csproj
```

The same project builds the other heads when you swap the target framework:

| Target framework | Platform | Also needs |
| --- | --- | --- |
| `net10.0-desktop` | Windows, macOS, Linux | Nothing else |
| `net10.0-browserwasm` | WebAssembly | Nothing else |
| `net10.0-windows10.0.26100` | Windows (WinAppSDK) | Windows and the Windows SDK |
| `net10.0-android` | Android | The Android workload |
| `net10.0-ios` | iPhone and iPad | The iOS workload and a Mac |

Always pass `-f`. More in [docs/building.md](docs/building.md), and the rest of the docs are indexed in
[docs/README.md](docs/README.md).

Two tricks for the impatient:

- **December on demand:** set `MERRY_FAKE_DATE=2026-12-05` in a debug build.
- **Straight to the big screen:** `MerryCountdown --display` on desktop, or `?display=1` on the web.

## Feedback and contributing

Found a bug, or have an idea that would make the wait for Christmas even better?
[Open an issue](https://github.com/MartinZikmund/merry-countdown/issues). Pull requests are welcome too. For anything
bigger than a small fix, an issue first saves us both some wrapping paper.

## Credits

Built from [uno-app-template](https://github.com/MartinZikmund/uno-app-template). Fonts are
[Baloo 2](https://github.com/EkType/Baloo2) and [Patrick Hand](https://fonts.google.com/specimen/Patrick+Hand), both
under the SIL Open Font License (`src/MerryCountdown/Assets/Fonts`). The settings controls are a temporary source copy
from the [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows), MIT licensed.

## License

[MIT](LICENSE). Take it, learn from it, build your own countdown to something.

<p align="center">
  <img src="docs/images/star.svg" width="36" alt="" />
  <img src="docs/images/gift.svg" width="36" alt="" />
  <img src="docs/images/teddy.svg" width="36" alt="" />
  <img src="docs/images/reindeer.svg" width="36" alt="" />
  <img src="docs/images/candy.svg" width="36" alt="" />
  <img src="docs/images/bell.svg" width="36" alt="" />
  <img src="docs/images/snowman.svg" width="36" alt="" />
  <img src="docs/images/gingerbread.svg" width="36" alt="" />
</p>

<p align="center">
  Made with ❤️ by <a href="https://mzikmund.dev">Martin Zikmund</a>
</p>
