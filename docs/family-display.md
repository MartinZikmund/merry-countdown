# Family Display

The full-screen mode for a TV, a tablet or a phone left on all advent: the scene, the countdown sign, the date and
the time, drifting gently so nothing burns in. It is `Views/DisplayView.xaml` with `DisplayViewModel` in Core, started
from Settings or with `--display` (desktop) and `?display=1` (web).

## Layout

The view is designed once at 1920x1080 and scaled to the screen with a `Viewbox`. When the screen is taller than it
is wide (a phone held upright), the `Portrait` visual state switches the same pieces to a 1080x1920 canvas: the sign
moves down below the date and time, and the kids are listed under each other. `OnSizeChanged` picks the state.

The scene fills the whole screen, under the status bar and the home indicator too. Only the text and the buttons keep
to the safe area. For that, the shell pads only `AppContent` (`VisibleBoundsPadding`), not the Family Display.

The how-to-leave hint appears on any touch, mouse move or key, and hides again after a few seconds. On phones it asks
for taps (`DisplayHintTouch`); everywhere else it names the keys (`DisplayHint`).

## What it shows

| Piece | Where | Setting | Default |
| --- | --- | --- | --- |
| Fun fact of the day | right under the sign | `DisplayShowsFact` | on |
| Each kid's wish count | along the bottom | `DisplayShowsWishes` | off |
| Changing the scene every 30 minutes | | `DisplayRotatesScenes` | on |

The settings live in `FamilySettings` and are switched in Settings > Family Display. A family whose settings were
saved before an option existed gets its default: JSON without the field keeps the property's initial value.
