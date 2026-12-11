# History changes

Any significant changes to `com.riseon.utils` are noted here. Format according
[Keep a Changelog]( https://keepachangelog.com/vi/1.1.0/ ), numbered accordingly
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [6.1.3] - 2026-12-11

### Fix

- Singleton consumers no longer receive a linker assembly attribute from the source generator; Unity retains the registration at Minimal and Low stripping, so multiple generators can coexist in one assembly.
- Consumers do not need to declare `AlwaysLinkAssembly`; remove any temporary consumer declaration after upgrading to this version.
- The shared generator regression now exercises all RiseOn generators in one aliased consumer assembly and checks the package metadata and C# byte contracts together.
## [6.1.2] - 2026-12-11

### Fix

- The developer selects in the popup as soon as the opening effect ends, receiving exactly one selection
  and the popup closes. The replaced callback does not stop or complete the new effect.
  The cancellation queue holds new requests arising from the previous cancellation callback.
- Dev refreshes the list while completing the layout and still receives the next update.
- Dev browses the folder, changes tabs or calls `Present` multiple times in the same picker
  The callback and content of the abandoned page are revoked, even if the fade is changed mid-stream.
- Dev closes popup while waiting for layout, opening list or loading section without error
  The task delays reopening the popup, resizing it, or gaining focus.
- The developer changes the focus request or the Package Manager job does not receive the old callback
  Complete new request; Deferred asset saving holds requests that arise while saving.

## [6.1.1] - 2026-12-10

### Fix

- Dev uses `Section` in Inspector and Project Settings to keep the correct value column
  between rows.  `Section` and `SettingsPage` restore label width mode
  caller, even if the context changes width within the same draw.
- Dev uses the section list, nested inspector and `DirectionExt` to get back the layout
  of the drawing area when the child drawer exits the GUI prematurely. enum select fields,
  dropdown and the drawfield via `RectFieldUtils` keep the value display state
  mixture of the outer drawing area.

- Dev uses the nested inspector to hide the title, keeping the original folded state of the page
  object when the object picker finishes drawing early.

## [6.1.0] - 2026-12-09

- The developer opens the DropdownField and receives the correct light/dark palette on the Unity overlay, including the shared panel; Changing the theme when the menu opens also updates the menu and removes the scope when closed.
- Dev uses UIToolkitTheme for all child controls of the runtime view, including scroll bars and checkboxes when changing light/dark. The emulated view no longer depends on the default light color of the Unity theme.

## [6.0.0] - 2026-12-08

### Fix

- Dev Preview/Refactor receives compiler and scanner progress tracked by CPU time and output progress; A job in progress may run for more than 60 seconds. Editor has a progress bar with a Cancel button; cancel and stop the process, wait for the recall and then report `OperationCanceledException` , do not write the project script.
- Dev running batchmode gets a clear crash error when there is no CPU or stdout/stderr progresses for 300 seconds, with PID, time and final output. This is a silence that is refreshed by activity, not a total time limit. Scanner detects assembly, context and script milestones according to actual work.
- Maintainers share supervisor with Python compiler/scanner/generator; supervisor monitors both the CPU process tree and the declared log file, supports Ctrl+C and revokes child processes. Test scripts no longer have a fixed deadline of 60/90 seconds.

- Dev refactor uses file-based reference metadata; scanner does not copy the entire PE of every DLL to the heap, reducing I/O and unnecessary memory needed for semantic binding.

- Dev uses Preview/Refactor with the same key as the valid overload group in `nameof` to get the correct references of the target type; Unrelated groups remain the same. Preview still rejects binding that is ambiguous, unresolved, or different between conditional branches.

### Change

- Tool writer switches to Utils 6: `CodeRename.Plan` checks the entire script before Apply; Preview merges Editor, Player, rejected scripts and all conditional branches (maximum 10 symbols per file). Dev gets new preview when any script changes. Packs share process supervision, workstation GC and rollback.
- The test writer references `RiseOn.Utils.TestSupport` to use `FileGuard` ; No need to enable Utils testables. Helper restores bytes/meta and only deletes folders created by scope.


## [5.1.3] - 2026-12-07

### Fix

- Dev uses `CodeRename` (rename key, ID in settings) to receive analysis process
  running GC workstation: peak memory on 32 core machine reduced from about 4.5 GiB to
  0.65 GiB, initial run when the disk cache is cold no longer exceeds the 60 second limit.

## [5.1.2] - 2026-12-07

Dev upgraded patch 5.1.2 keeping the public API intact.

### Fix

- The developer chooses the package version that receives the SDF caret balanced between the click area and tooltip;
  dev opens submenu of `SearchWindow` to get anti-aliased vector triangle, change color
  according to theme Editor. Dev reads the path in the search results with the mark `/` .
- Dev uses `SettingsTree.Draw`, `SettingsTree.Begin` / `End` or Odin wrap
  in `SettingsPage.Begin` get shortened long label using ellipsis and tooltip
  contains the full name and original description. Dev uses `Section` to receive and process the bar
  Usually, foldout and bar have checkboxes; The value range and operations remain the same.
- Dev uses `[ValueDropdown]` with `[LabelText]` / `[Tooltip]` in receive settings
  shortened label and full tooltip; Inspector normally keeps the label intact.
- The maintainer ran the singleton test over two Play sessions without reloading the receiving domain
  check and wait to cancel the duplicate with deadline according to frame, keep checking the first instance,
  interface keys, number of Awake and reset/registration times in the second session.
- The maintainer importing Core metadata receives the file with the last newline, preserving the GUID.
- The maintainer runs the EditMode test to check the actual Odin drawer string and run the test
  PlayMode has graphics to check vector triangles in two themes with anti-aliased pixels.

## [5.1.1] - 2026-12-05

### Fix

- Dropdown `SearchWindow` only expands to a maximum of twice the width of the open button, within the limit
  The work area of ​​the screen containing the host. The name is too long and shows three dots when approved
  and search; The style column and label chip are still visible, and the short name page remains the same
  width.

## [5.1.0] - 2026-12-05

### Thêm

- `SearchNode` and `SearchChoice<T>` have optional properties `SecondaryLabel` and
  `BadgeLabel` .  `SearchWindow` aligns plain text sub-columns and label chips to each
  page, keep the metadata next to the shortened name, search for metadata after the name and add content
  This content is added to the line's tooltip.
- The preview of `CodeRename` provides `ReferenceCounts` file by file and
  `TotalReferences` is immutable. The count is taken from the recorded positions associated with the symbol
  in external tools, including XML cref, for testing and validation
  correct scope before writing the script.

### Fix

- `SearchWindow` shortens long names with ellipsis when the window reaches the screen limit
  image; standard hover color and different colors selected by keyboard. The metadata text is clear
  than in both themes, even when hovering or selecting, but still secondary to the name.
- Changing metadata after the first search will update the key and re-filter the results while keeping it the same
  query. Enables or disables the last draggable item in `OpenOrder` to be visible or hidden
  tie the handle immediately.
- Non-finite column measurements use spare widths and can only be retested a maximum of three times;
  Wait until the font is not ready, change the list size or allow the font to measure again.

## [5.0.0] - 2026-12-05

### Change

- Dev uses Singleton to receive registration `ISingleton<T>` with type from source generator,
  includes many keys and legacy keys. The runtime does not detect interfaces using reflection.
- The upgraded dev sets the singleton key and the class containing the key at `internal` or `public` ,
  use close key; The abstract generic base can still be used through closed child components.
  Generator reports `RISEONUTILS004` if the component cannot be assigned to the key and
  `RISEONUTILS005` if the key cannot be accessed by the generated registration class.
- The publisher chooses **major 5.0.0** for the compile constraint of the singleton key;
  The calls `Ins` , `HasIns` , `ExistIns` and lifecycle remain the same.

### Fix

- Dev uses `CodeRename.Preview` to get real results when the child process exits
  Just in time for the waiting period to expire. The suspended process is terminated and revoked before reporting
  `TimeoutException` ; process end error is kept in `InnerException` .
- The publisher specifically classifies the process management fix as **patch**;
  `CodeRename`'s public API remains the same.

## [4.2.0] - 2026-12-05

### Thêm

- Dev writes UI runtime, simulation or Settings using UI Toolkit using `IconElement`
  with `IconShape` , `style.color` and `DiskColor` to draw icons with round, scaled strokes
  according to the content area and optional circular disk, regardless of the font's glyph.
- The maintainer uses a common internal path definition for UI Toolkit and uGUI
  friend assembly Utils.UI; test EditMode checks center, bounds and stroke width.
- Publisher selected minor **4.2.0** for additional icon API; The old call site remains the same.

### Fix

- Dev sets a semi-transparent tint for `IconElement` to receive even alpha at the intersection
  strokes; The tip of the line and the connecting corner are still rounded.

## [4.1.0] - 2026-12-04

### Thêm

- The picker writer transmits `tooltip` separately to each `SearchChoice<T>` ; tree line and
  Search results use the same plain text tooltip. Omitting this parameter then tooltip
  Use label without formatting tag. The existing calling API remains the same.
- The publisher uses minor **4.1.0** for the new optional parameter.

## [4.0.2] - 2026-12-04

### Fix

- Dev reads ObjectSearchWindow's XML summary using US and English spelling `labeled` .

## [4.0.1] - 2026-12-03

### Fix

- Dev drags objects to the SectionList header when multi-edit will add the end of each list, preserving object order and an Undo/Redo operation for every target; drop between rows using valid positions of each list.
- Maintainers use local const PascalCase in Section; Values, API and serialize data remain the same.

## [4.0.0] - 2026-12-03

### Thêm

- Dev creates a Custom direction using `new DirectionExt(customAngle)` with an angle in degrees, counterclockwise from the right; This public constructor is included with the next Core major release.

### Fix

- Dev adds enum using SectionList when multi-edit will add each missing target, keeping enum order and not creating duplicate values; menu selects missing values ​​in at least one target, including aliases with the same value.
- Dev uses SectionList.New to receive factories for each owner when clicking + or selecting None; Each target receives its own instance and the same Undo/Redo operation.
- Utils installers use current registry, Git or local instructions; README removes outdated pending 2.2.0 release status.

### API changes and upgrades

- The next Core major upgrade dev does not reference the Editor implementations that have been converted to internal: AllowGenericsAttributeDrawer/Processor, ChoiceEnumDrawer/PropertyDrawer, ValueDropdownChoiceDrawer, DirectionExtDrawer, EnumLabelAttributeDrawer, RecursiveFoldoutDrawer, ScriptFieldAttributeDrawer, ReplaceTypeMenuDrawer, SectionGroupAttributeDrawer, SectionListAttributeDrawer and SectionReferenceAttributeDrawer.
- Dev continues to use attributes on data to let Odin/Unity choose the drawer; Use the Find References In Scene BETTER menu and Replace Component instead of calling FindReferencesTool/ReplaceComponentTool directly. Other public bases, hooks, and utilities keep the current contract.

## [3.0.0] - 2026-12-02

### General synchronization

- Maintainers use the launcher, checklist and lint/release workflow along with UPM revisions with SHA/digest checks. Dev runs `python tools/riseon.py check` under CONTRIBUTING; The source repo holds tooling outside the archive package.

- The user looks up the source repository from the metadata package and installs the correct version of the manifest in the README example. Maintainers check C# bytes in worktree, Git blob and archive before release; version remains the same until release.

### Maintenance

- Maintainers exporting tarballs from subfolders retain source format thanks to each package's attributes; Document links between packages use independent URLs.

- The maintainer receives the metadata repository in the correct directory and the C# source has BOM, CRLF, no last newline; The installation documentation uses the version in the manifest.

### Thêm

- `[SectionGroup(ToggleShuts = true)]` (and parameter `toggleShuts` of `Section.Foldout` ): cell
  If `Toggle` is not ticked, the item is completely closed, folded and cannot be opened; tick, the item opens and
  Fold and open as usual. For features whose settings are meaningless when turned off.

### Fix

- Dev uses CodeRename to receive a reference by the identity of the Roslyn symbol, including `using static` , alias, generic/nested, `nameof` , attribute argument and XML `cref` ; Selecting an enum in a closed generic type will change the member on all constructions of the same definition.
- The maintainer looks for a helper that only serves a function right at the end of that function as a static local that receives explicit context/data, including Editor, runtime and source generator helpers; callback holds the correct delegate when registering and removing the event.

- Devs naming the pause handler or namespace with the C# keyword will still receive a valid registration code; generator uses persistently encoded metadata names for hints and registration classes.
- Developers use CodeRename with an enum or enum/namespace type named keyword to receive full preview and only change members of the correct type in the correct assembly.
- Dev reads IntelliSense to receive complete XML comments; The HelpBox describes the auto-wrap button and the width used to calculate the layout, without committing to a minimum width.

- Dev locking the list with DisabledScope will block drop and cancel pending enum/object selection; re-enabling does not insert the old selection. Gap/highlight is cleared when disabled mid-drag.
- Dev drags object into list to receive gap and line offset by integer point in each animation frame; The easing state continues.
- Devs reading the documentation only get public API instructions; The child README holds the integration instructions in place of the parameter and default tables.

- Devs using Undo can separate the parent to the root; Replace Component checks the target field and retrieves the temporary object even if it fails.
- Developers using settings are informed of the correct nested Resources key/Editor and can move assets when the destination folder does not exist.
- Inspector multi-edit updates all targets; The picker holds both main/subasset and closing the ordered popup will remove the Undo event.
- Drawer flags handle ulong bit 63 and signed type; DirectionExt takes the preset angle when switching to Custom and does not fix it when disabled.
- Narrow settings line up HelpBox buttons; tabs/labels use ellipsis, layout animation receives integer points.
- Generator rejects protected/private protected constructor; Registering a duplicate pause handler reports an error instead of overwriting it.
- Capture Game View uses the RiseOn/Utils menu and is compiled for all Editors.

### API changes and upgrades

- Dev replaces `CodeRename.Find/Members(string, renames)` with `Preview(typeof(T), renames)` before regenerating T,
  display `plan.Paths` , then call `Apply(plan)` from the separate Refactor node. Import/Apply data does not automatically correct the script.
- Dev uses `AdditionalAttributes` on the wrapper instead of modifying `ForwardAttributeProcessor.ValueAttributes/CollectionAttributes`.
  Processor, HoverUtils and CaptureGameViewTool are internal Editor details.
- Dev uses callback `onFold(open, alt)` of foldout SessionState to propagate Alt+click to all children.
  The consumer must recompile because the SessionState overload takes an eighth callback parameter.
  Delegates holding a seven-parameter signature must wrap the call with a lambda or change to an eight-parameter signature with a callback.
- Dev inherits SearchWindow and overrides OnDestroy and must call base; No need to change serialize data.

## [2.1.0] - 2026-11-27

### Thêm

- `PlatformMarks` : Unity's Android and Apple icons (like Build Profiles), instead of text
  Android and iOS have the value of two platforms standing side by side;  `Width` is the width of the image
  icon's reality.
- `ChoiceSearchWindow.OpenOrder` : drop-down multiple selection in order, drag the line to change the order.
- `SearchWindow.AllowReorder` , `SearchWindow.MoveRows` : for individual windows, drag and change line order,
  the lines slide to new places.
- `RepaintUtils.Request()` : redraws the GUI drawing window at the next tick, including Project Settings.

### Fix

- Effects on the Project Settings page (fold open, slide tab, pair of Android/iOS tiles switching between one
  and two lines, rotation) stand midway until the mouse moves; Now it runs all the way through.

### Change

- `PlatformFieldUtils` puts the platform icon in front of each box instead of the words Android and iOS.
- `DeferredSave` waits while `SearchWindow`'s drop-down is open, so a series of changes in
  drop-down only writes the file once when it closes.

## [2.0.0] - 2026-11-26

Large version because `PackageJobs` and `PackAdapters` omit parameter `owner` (see Change): pack calls them
must correct.

### Thêm

- `IEditorPauseHandler` : stops the game in Editor where the real machine stops Unity. Pack called
  `IEditorPauseHandler.Pause()` / `Resume()` (nested counted); The game has no classes
  Otherwise, `Time.timeScale` goes to 0 and the sound stops. The game itself defines how to stop
  one layer installed `OnPause` / `OnResume` ; The pack's source generator finds and registers that class,
  The analyzer reports error `RISEONUTILS001` - `003`. Besides the Editor, the two functions do nothing, just print
  a warning every time it runs.
- `Section.CutLabel`: one-line label style, cut with "..." when narrow, let the text on the line be placed automatically.
  The waiting loop line when `PackageRow` is changing versions uses it instead of overflowing the line
  dòng.
- `[NoRowShade]` and `SectionRows.Shaded` : list of `[SectionList]` (or `EnumMap` of
  `com.riseon.serializables` ) without alternating stripes, for lines where each line is a separate item.
- This document records the current behavior and integration contract.
  one thing about how setup is running, not what's missing (like pack is running class
  default instead of a game class that does not exist), a box with an information icon, possibly with a button.
  This document records the current behavior and integration contract.
  from printed warnings.

### Change

- Items with tick boxes on the bar ( `Section.Foldout` with `toggle` , `Toggle` of
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  plan collapsible): click on the empty part of the title column after the name box that also folds open, like a bar
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- `PackageJobs` : pressed button (Install, Update, Uninstall, Update All, select version) rotates
  This document records the current behavior and integration contract.
  separate waiting loop in the drop section. The start button changes the package drawn with
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  `PackageJobs.Button`.

### Fix

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.18] - 2026-11-20

### Change

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.17] - 2026-11-20

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

### Fix

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.16] - 2026-11-20

### Fix

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.15] - 2026-11-19

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  [Trang settings](Editor/Utils/README.md#trang-settings).
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  component.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

### Change

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  `HelpBoxUtils`.
- This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  `ForwardAttributeProcessor.ValueAttributes`/`CollectionAttributes`.

## [1.0.14] - 2026-11-06

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.13] - 2026-10-30

### Fix

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.

## [1.0.12] - 2026-10-29

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.11] - 2026-10-23

### Thêm

- This document records the current behavior and integration contract.
  thay vì `-1`: `if (list.TryIndexOf(item, out var index))`.

## [1.0.10] - 2026-10-21

### Change

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  `return false.WithLogError("...")`.
- This document records the current behavior and integration contract.

## [1.0.9] - 2026-10-20

### Change

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.8] - 2026-10-20

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  `return false.LogError("Config is not loaded.");`.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  (`state.Exchange(next, out var previous)`).

### Change

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  `StructUtils.RaiseTo(ref x, y)`.

## [1.0.7] - 2026-10-14

### Change

- This document records the current behavior and integration contract.

## [1.0.6] - 2026-09-28

### Change

- This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.

## [1.0.5] - 2026-09-28

### Change

- This document records the current behavior and integration contract.

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.4] - 2026-09-26

### Change

- This document records the current behavior and integration contract.

### Thêm

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.3] - 2026-09-26

### Change

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  (*Destroy Game Object*).

## [1.0.2] - 2026-09-26

### Change

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.

## [1.0.1] - 2026-09-25

### Fix

- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  Các assembly dùng Odin có thêm `defineConstraints: ODIN_INSPECTOR`.

## [1.0.0] - 2026-09-23

### Thêm

- This document records the current behavior and integration contract.
- `Bounds2D`.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  Value (`Swap`, `RaiseTo`, `LowerTo`).
- This document records the current behavior and integration contract.
- Tool Editor: Capture Game View, Find References In Scene BETTER, Replace
  This document records the current behavior and integration contract.
  `PrefabUtils`.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
  This document records the current behavior and integration contract.
- This document records the current behavior and integration contract.
  menu Component.
