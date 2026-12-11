# Change history

Any significant changes to `com.riseon.utils.network` are noted here. Format
according to [Keep a Changelog]( https://keepachangelog.com/vi/1.1.0/ ), numbered accordingly
[Semantic Versioning]( https://semver.org/lang/vi/ ).

## [Unreleased]

## [2.0.3] - 2026-12-03

### Maintenance

- Maintainer uses local const `TransmitTimestampOffset` according to PascalCase; values, NTP protocol and API remain the same.

## [2.0.2] - 2026-12-03

### General synchronization

- Maintainers use the launcher, checklist and lint/release workflow along with UPM revisions with SHA/digest checks. Dev runs `python tools/riseon.py check` under CONTRIBUTING; The source repo holds tooling outside the archive package.

- Users look up the source repository from the metadata package and install the correct version of the manifest in the README example. Maintainers check C# bytes in worktree, Git blob and archive before release; version remains the same until release.

### Maintenance

- Maintainers exporting tarballs from subfolders still retain source format thanks to each package's attributes; Document links between packages use independent URLs.

- Maintainer receives metadata repository in correct directory and C# source with BOM, CRLF, no last newline; The installation documentation uses the version in the manifest.

### Edit

- Caller canceling NetworkTime in DNS/socket will receive OperationCanceledException; socket is waiting to be closed.
- Caller only receives NTP hours from stratum 1–15; error attempt to keep stratum intact was rejected.
- Caller is instructed to correct exception when Connectivity timeout is invalid.

## [2.0.1] - 2026-11-20

### Change

- Need Unity 6000.3, the version being used for development: `package.json` is written as `unity` , so Package
  Manager does not install packs into older Unity projects.

## [2.0.0] - 2026-11-20

### Change

- Needs Odin Inspector like all RiseOn packs: all assemblies only compile when available
   `ODIN_INSPECTOR` , if Odin is missing, the project reports a word error
   `RiseOn.Utils.Network.Requirements` . Pack does not use Odin; general law to all
  pack installs the same.

## [1.0.2] - 2026-10-14

### Change

- The name displayed in Package Manager is `RiseOn Utils Network`, to avoid confusion with another package also named `Utils`.

## [1.0.1] - 2026-09-23

### More

- WebGL support for `NetworkTime.NowAsync` and `Connectivity.HasNetworkAsync`: passed
   `UnityWebRequest` to endpoints that allow the browser to read (`cdn-cgi/trace`'s
  Cloudflare, `timeapi.io` ). Additional dependency on module `com.unity.modules.unitywebrequest`.

### Change

- Rename `Connectivity.HasNetwork` to `IsNetworkReachable` , `HasInternetAsync` 
  to `HasNetworkAsync` .
- Check the platform at runtime instead of `#if UNITY_WEBGL` , so that Editor compiles all branches.

## [1.0.0] - 2026-09-23

### More

- `NetworkTime.NowAsync`: UTC time from NTP, backed up by HTTPS header `Date`.
  In place of `SerMoment.NowNetwork` of `com.riseon.serializables` , add the milli part
  seconds, past the 2036 NTP overflow milestone, destroyed by `CancellationToken` , and
  Overdue HTTP requests are canceled instead of continuing in the background.
- `Connectivity.HasNetwork`: Does the device have any network connection? No request sent.
- `Connectivity.HasInternetAsync`: Can I really access the internet? Can I recognize it?
  wifi requires login.
