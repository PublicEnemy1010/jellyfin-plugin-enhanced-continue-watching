# Enhanced Continue Watching

## A Jellyfin Plugin

A Jellyfin plugin that replaces the Continue Watching (resume) row with one that behaves the way
you expect:

- One entry per series, which moves on to the next unwatched episode.
- **Remove from Continue Watching** takes an item off the row without touching its watch progress
  or played state.
- Marking an episode or movie played or unplayed updates the row at once.
- Play counts are accurate, and Jellyfin's redundant Next Up list can be hidden.

The server builds the list, so the row works in every Jellyfin client (Jellyfin Web, the TV
and mobile apps, Moonfin, Wholphin) without client patches.

### Compared with similar plugins

- **Continue Watching** (tim-vu) is the upstream plugin. This fork adds the changes listed below.
- **Discontinue Watching** and **Dedupe Continue Watching** filter Jellyfin's built-in resume list.
  This plugin replaces that list, so the two approaches compete for it. Use one of them, not both.
- **Jellyfin Enhanced** is a large bundle of Jellyfin Web features. If you only want a better
  Continue Watching row, this plugin does that one job.

## Credits

This is a fork of [Continue Watching](https://github.com/tim-vu/jellyfin-plugin-continue-watching)
by [tim-vu](https://github.com/tim-vu). The original plugin, its design, and the full
upstream commit history are their work; this fork branches from upstream `v1.0.1.0`. All credit for
the original plugin goes to them. Please report issues with unmodified behavior upstream.

### Changes in this fork

- Home videos are tracked alongside movies and series.
- Marking an item played or unplayed updates Continue Watching immediately, advances to the next
  unwatched episode, and resurfaces finished shows when new episodes arrive.
- "Remove from Continue Watching" in the card and details-page menus.
- Play counts accumulate correctly, count one viewing once, and survive an unwatch.
- Entries that haven't been played in 180 days drop off automatically.
- Resume positions and played state are cleared correctly when rewatching or marking watched.
- Hardening so plugin event handlers and incomplete episodes can't crash Jellyfin.
- Fewer redundant Continue Watching refreshes in Jellyfin Web.
- Jellyfin's Next Up list is hidden by default, since Continue Watching already shows each
  series' next episode. Turn it back on from the plugin's settings page.

## Features

- Tracks movies and series.
- One entry per in-progress series.
- Home Screen Sections integration.
- No separate client patching required.

## Installation

### Prerequisites

- Jellyfin `12.0.0` or later
- Optional: the [File Transformation](https://github.com/IAmParadox27/jellyfin-plugin-file-transformation)
  plugin, for the "Remove from Continue Watching" menu entry and instant row refreshes in Jellyfin
  Web. Without it the resume list still works in every client.

### Steps

1. In the Jellyfin dashboard, open the plugin repository settings and add this repository:

   ```text
   https://plugins.enemyvault.com/manifest.json
   ```

2. Install `Enhanced Continue Watching` from the plugin catalogue.
3. Restart Jellyfin.
4. The Continue Watching section will only reappear once you start watching a movie or series.

### Switching from upstream Continue Watching

This fork has its own plugin ID, so it installs separately. Uninstall `Continue Watching` and restart
Jellyfin before installing `Enhanced Continue Watching`; running both at once is not supported. Your
existing Continue Watching entries carry over.

### Home Screen Sections

If you use Home Screen Sections, use the new `Continue Watching` section at the bottom instead of the built-in `Continue Watching` up top.

---

This project is licensed under the GPL-3.0 License, as is the upstream project it is derived from.
See the [LICENSE](LICENSE) file for details. Original work © tim-vu; modifications © PublicEnemy1010.

AI was used to aid the development of the project.
