# Testing and verification

There is no test project or test framework at the inspected revision. No tests were supplied or executed. For a requested new suite, prefer compatible xUnit v3 under the owner's general preference, but choose and verify the actual package/runtime/runner combination for net48 and Windows. Do not declare a version installed or migrate production to a modern target simply to run tests. Use an SDK-style test project referencing production or extracted pure conversion core where justified. Register in the actual solution. Do not copy production algorithms into a test harness as a substitute for exercising real code. Keep C# tests idiomatic, independent, deterministic; use temporary roots and restore shared state. Keep assertions meaningful and no broad exception swallowing.

## Proposed regression matrix
| Area | Independent fixture and observable result |
| --- | --- |
| Known valid layout | Synthetic three raw tracks with different sector patterns; exact GDI count, order, LBA, type, quoted filename and offset. README example 0/1744/45000 can be modeled with synthetic bytes. |
| Full copy | Compare exact output bytes and length; source unchanged. One INDEX 01 at zero. |
| Gap copy | INDEX 00 plus INDEX 01 with known skip; distinct prefix and suffix bytes; exact expected suffix and LBA. Test 00:01:00 = 75 sectors, 00:59:74/01:00:00 boundary and no overflow. |
| Density marker | Exact per-track REM association, previous end below/equal/above 45000; following row changes only when appropriate. Global or case-variant comments should not be assumed equivalent. |
| Malformed CUE | Blank, no tracks, missing FILE, missing/zero/multiple unsupported indices, malformed quotes, bare directive, tab-separated commands, unknown mode, shared FILE; explicit diagnostics, no output mutations. |
| Raw sector validation | Partial sector, negative/out-of-file offsets, huge arithmetic, zero remaining bytes, invalid MSF; validate before any output. |
| Path safety | Synthetic traversal/rooted/drive-relative/UNC/device/ADS names, same-basename inputs, mixed case, trailing dots/spaces, symlink/junction where supported; sentinel bytes unchanged. No real device or network access. |
| Collision and retry | Existing longer gap output, existing descriptor, duplicate output names, input/output alias, concurrent destination creation; never overwrite existing valid results by default. |
| Failure recovery | Later-track missing, injected short read/write error, disk full, publish conflict, cancellation before/after commit; no false success, owned cleanup only, originals unchanged. |
| Parser compatibility | BOM/legacy encoding, quoted spaces and Unicode, CRLF/LF, culture such as tr-TR, unknown tokens, bounds and struct semantics. Preserve upstream behavior where not intentionally fixed. |
| CLI process | No dialogs for CLI; codes 0/1/2, invalid extension/missing file, valid synthetic conversion, working directory independent of CUE, repeated run. No-args GUI startup tested separately; use bounded concurrent stdout/stderr reads and process-owned cleanup. |
| UI | STA, actual drag/drop payload validation, single operation, success/error state, second drop, close during work, progress monotonicity, no worker access after disposal. Visual verification on Windows is separate. |

Assert real bytes, descriptor text and filesystem effects before/after. Tests must detect regressions, not supply their own replacement comparator/parser or validate only the framework. For arithmetic overflow use pure helpers and small fixtures rather than giant files. For path tests use isolated directories, inert names, and never create actual device paths or follow outside links. A synthetic image fixture checks file layout, not emulator playback. Emulator integration requires authorized images in an isolated directory and actual observed results; do not ship commercial images.

## Verification commands (Windows, developer environment; not executed here)
Run from repository root with Visual Studio MSBuild, net48 targeting pack and NuGet available. Inspect any required project changes before running. Respect explicit static-only requests.
```powershell
$solution = 'Source\gdidrop.sln'
nuget restore $solution
if ($LASTEXITCODE -ne 0) { throw 'NuGet restore failed.' }
msbuild $solution /t:Rebuild /p:Configuration=Release /p:GenerateResourceUsePreserializedResources=true
if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }
```
This matches the resource setting in Sonar, not necessarily every existing build configuration. Verify ordinary AppVeyor-style build separately if changing resources. Once a test project exists, run its actual configured runner and capture real test reports (TRX when supported), checking pass/fail/skip totals and exit status; no fictional test commands targeting a nonexistent project. Distinguish pure logic, Windows integration and native GUI/emulator tests. Never call a build a test run or Sonar success. Do not claim native behavior from Linux/Mono or a portable source-linked harness.
