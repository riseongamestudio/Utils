# Change history

Any significant changes to `com.riseon.utils.ui` are noted here. Format according
[Keep a Changelog]( https://keepachangelog.com/vi/1.1.0/ ), numbered accordingly
[Semantic Versioning]( https://semver.org/lang/vi/ ).

## [Unreleased]

## [2.1.2] - 2026-12-09

- Dev installs Utils at least 5.1.3 for extensions used in the module.

## [2.1.1] - 2026-12-07

### Depends

- Dev installs Utils 5.1.1 from the registry to use the same integrated version compiled and tested in this round.

## [2.1.0] - 2026-12-05

### More

- Dev needs uGUI icon to use `IconGraphic` with `IconShape`, `color` and `DiskColor`;
  Core path reading shader, pixel-wise anti-aliasing and Mask/RectMask2D support.
- Dev installs Core **4.2.0** from the registry to use the common icon set; UI adds compatibility API
  minor **2.1.0** should be used.

### Check

- Maintainer runs PlayMode test with graphics to compare alpha at intersections
  and in the middle of the UI Toolkit/uGUI icon branch on a light/dark background.

## [2.0.0] - 2026-12-04

### More

- Dev places `SafeArea` on stretchable content container to avoid safe area in each
  Edge, Reference Orientation and Alignment correspond to uGUI 2.6 components. Poll
   `UnityEngine.Device.Screen` each frame receives both 180° rotation and resizing;
  Scaled anchors are available with CanvasScaler modes.
- SafeArea consumes the applied inset, including Alignment; remaining edges
  calculated according to the father's screen portion. There is an EditMode/PlayMode test that simulates the device,
  lifecycle, nesting, driver, serialization and CanvasScaler.
- README clearly states the temporary component for Unity 6000.3 and how to replace it
   `UnityEngine.UI.SafeArea` when upgraded to Unity 6.7, including prefab override and nesting notes.

### Edit

- SafeArea keeps the disabled edge according to the parent panel boundary when the panel slides, even when Edges and
  Alignments are all equal to 0. Only effective edges that have not been consumed by the father are converted
  from screen to parent rect; The edge reflected by Alignment is still applied.
- Test EditMode/PlayMode checks whether the panel slides horizontally/vertically, Top and unchecked
  edge, Alignment, motion bridge and Unity find RaycastBlocker's custom editor.

### Change

- `RaycastBlockerEditor` is internal detail (`internal`). This is a recommended API change
  upgraded major version; Unity still chooses its own Inspector for `RaycastBlocker`. Dev does
  Private editor needs to inherit `UnityEditor.UI.GraphicEditor` and register CustomEditor
  for your component, instead of referencing or inheriting the package's internal editor.

- Depends on `com.riseon.utils` to 4.0.2, latest Utils 4 version on RiseOn registry
  at 2026-12-04. Devs using projects installed locally/git need to allow resolve Utils 4;
  Other packs using Utils also need to be compatible with the Utils 4 API.

## [1.1.0] - 2026-12-03

### General synchronization

- Maintainers use the launcher, checklist and lint/release workflow along with UPM revisions with SHA/digest checks. Dev runs `python tools/riseon.py check` under CONTRIBUTING; The source repo holds tooling outside the archive package.

- Users look up the source repository from the metadata package and install the correct version of the manifest in the README example. Maintainers check C# bytes in worktree, Git blob and archive before release; version remains the same until release.

### Maintenance

- Maintainers exporting tarballs from subfolders still retain source format thanks to each package's attributes; Document links between packages use independent URLs.

- Maintainer receives metadata repository in correct directory and C# source with BOM, CRLF, no last newline; The installation documentation uses the version in the manifest.

### More

- Dev inheriting RebuildLayoutFixer can override Update; Call base.Update to keep the layout editing operation.

### Change

- Helper waits for layout in the next frame in Start; The child document holds instructions for choosing when to rebuild.

## [1.0.6] - 2026-11-20

### Change

- Need Unity 6000.3, the version being used for development: `package.json` write `unity` , so Package
  Manager does not install packs into older Unity projects.
- RiseOn depends on the same release: `com.riseon.utils` 1.0.18.

## [1.0.5] - 2026-10-21

### Change

- Inspector of `RaycastBlocker` removed the Script box, leaving only *Raycast Target* and *Raycast Padding*.

## [1.0.4] - 2026-10-21

### Edit

- `RaycastBlocker` is required to have `CanvasRenderer`. UGUI 2.0 only adds this component when Graphics is needed,
  so the disabled blocker is in a prefab that doesn't have it, and Prefab Mode doesn't consider that prefab a UI.

### More

- Inspector of `RaycastBlocker` only shows *Raycast Target* and *Raycast Padding*, removing Color and Material
  because the blocker doesn't draw anything. Located in the new assembly `RiseOn.Utils.UI.Editor`.

## [1.0.3] - 2026-10-14

### More

- `RaycastBlocker`: transparent area receives raycast but does not draw anything, to block clicks on elements behind.

### Change

- The name displayed in Package Manager is `RiseOn Utils UI` .

## [1.0.2] - 2026-09-25

### Edit

- The package itself uses Odin so it has its own assembly `RiseOn.Utils.UI.Requirements`: missing Odin Inspector,
  or is missing define `ODIN_INSPECTOR` on the selected platform, an error is reported stating that this pack requires Odin.

## [1.0.1] - 2026-09-25

### Edit

- Assemblies using Odin have the addition of `defineConstraints: ODIN_INSPECTOR`: if Odin is missing, then they are
  is ignored, and the error interpretation lies at `RiseOn.Utils.Requirements` .
- Minimum dependencies `com.riseon.utils` 1.0.1.

## [1.0.0] - 2026-09-23

### More

- `AspectRatioFitterElement` : layout element keeps aspect ratio in layout group.
- `RebuildLayoutFixer`: force layout to rebuild when enabled.
- `ImageUtils` ( `SetColorR/G/B/A` , `SetColor(index, value)` ).
- Depends on UniTask (`com.cysharp.unitask` 2.5.11), used to wait for frames in
   `AspectRatioFitterElement` .
