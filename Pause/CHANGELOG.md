#Changelog

Log for installers and upgraders, according to Keep a Changelog.

## [Unreleased]

## [1.0.5] - 2026-12-11

- The pause-handler generator no longer inserts a linker assembly attribute, so multiple RiseOn generators can run in one assembly without duplicates.
- Consumers do not need to declare `AlwaysLinkAssembly` ; remove any temporary consumer declaration after upgrading to this version.
- Pause generator and analyzer contracts now use Roslyn symbol identity for seams, framework types, and required members instead of rendered type names.

## [1.0.3] - 2026-12-09

- Dev installs Utils at least 5.1.3 for extensions used in the module.

## [1.0.2] - 2026-12-06

### Edit

- Dev installed with Audio uses the existing AudioPauseHandler and handler template, do not add a second handler that causes PAUSE002; Developers only use Utils.Pause to write their own audio adapter.
- Reviewer runs the default PlayMode test with isolated state, even if the project has Audio installed and an audio adapter has been registered.
- Installers using Utils 5.1.1 have been tested with the same package; The pause and PAUSE004 APIs remain the same.

## [1.0.1] - 2026-12-05

### Edit

- The maintainer runs the ScriptReload fixture which checks both the custom and default output paths with the deprecated getter `#else` ; File names and gameplay/audio recovery checks remain the same.

## [1.0.0] - 2026-12-04

### More

- Provides two independent seam pauses for gameplay and sound; Pause works on all platforms, EditorPause only takes effect in Editor.
- Keep the request with IDisposable, restore after the last handle and disable the handle of the old Play session, even when turning off domain reload.
- Register one realization per seam using the source generator; Block invalid or duplicate implementations before Play/build, warn about direct recording of timeScale/listener.
- Provide Project Settings > RiseOn > Pause page to see the implementation and try pausing in Play.


### Edit

- Developers editing scripts in Play can restore the gameplay/audio state before the assembly reload and reuse the pre-existing handler registration after reload; The owner needs to pause to get a new handle.
- Dev catches the OnResume error and can safely take a new request: Dispose the consumed handle and do not drop a new request. Error checking status before release can still be corrected and then try Dispose again.
- Dev browses the repo and finds Pause with its own dependencies and tags in the original README.
