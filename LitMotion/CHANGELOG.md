# Change history

Any significant changes to `com.riseon.utils.litmotion` are noted here. Format according
[Keep a Changelog]( https://keepachangelog.com/vi/1.1.0/ ), numbered accordingly
[Semantic Versioning]( https://semver.org/lang/vi/ ).

## [Unreleased]

### Edit

- Dev tweaked `EaseExt` in Inspector to see that the following rows keep the correct indentation when the Ease or Curve field exits the GUI prematurely.

### Depends

- Dev installs minimum Utils `6.1.0` when using LitMotion module.

## [2.0.2] - 2026-12-09

- Dev installs Utils at least 5.1.3 for extensions used in the module.

## [2.0.1] - 2026-12-07

### Depends

- Dev installs Utils 5.1.1 from the registry to use the same integrated version compiled and tested in this round.

## [2.0.0] - 2026-12-03

### API changes and upgrades

- Dev upgrading to LitMotion major next does not reference EaseExtDrawer which has changed to internal; Declare the EaseExt field so that Odin can choose the drawer itself. The EaseExt API and serialize data remain the same.

## [1.1.1] - 2026-12-03

### General synchronization

- Maintainers use the launcher, checklist and lint/release workflow along with UPM revisions with SHA/digest checks. Dev runs `python tools/riseon.py check` under CONTRIBUTING; The source repo holds tooling outside the archive package.

- Users look up the source repository from the metadata package and install the correct version of the manifest in the README example. Maintainers check C# bytes in worktree, Git blob and archive before release; version remains the same until release.

### Maintenance

- Maintainers exporting tarballs from subfolders still retain source format thanks to each package's attributes; Document links between packages use independent URLs.

- Maintainer receives metadata repository in correct directory and C# source with BOM, CRLF, no last newline; The installation documentation uses the version in the manifest.

### Edit

- Dev reads IntelliSense and receives the full curve description of EaseExt; The API and serialize data remain the same.

## [1.1.0] - 2026-12-01

### More

- `new EaseExt(ease, curve)` : set the curve used when easing to `CustomAnimationCurve` , instead
  for curve `EaseInOut` that `new EaseExt(ease)` pre-assigned.

## [1.0.2] - 2026-11-26

### Change

- RiseOn depends on the same release: `com.riseon.utils` 2.0.0.

### Edit

- The label of cell `EaseExt` in a narrow window cuts with "..." on a line, instead of overflowing
  line.

## [1.0.1] - 2026-11-20

### Change

- Need Unity 6000.3, the version being used for development: `package.json` write `unity` , so Package
  Manager does not install packs into older Unity projects.
- RiseOn depends on the same release: `com.riseon.utils` 1.0.18.

## [1.0.0] - 2026-10-29

### More

- `EaseExt` : a `Ease` from LitMotion, or a self-drawn `AnimationCurve` when selected
   `CustomAnimationCurve` . Odin's Inspector draws on one line; The curve box only shows the same row,
  Split the value column in half, when selecting `CustomAnimationCurve` .
