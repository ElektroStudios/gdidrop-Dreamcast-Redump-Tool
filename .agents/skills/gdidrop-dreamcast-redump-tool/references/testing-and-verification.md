# Testing and verification

## Actual suite (1.1.1)
`Source/gdidrop.Tests/gdidrop.Tests.csproj` is net10.0 SDK-style Exe with xunit.v3 4.0.3, VS runner 4.0.1 and Test SDK 18.12.0. It links the three non-UI production sources, not a copy or the application assembly. Registered in Source/gdidrop.sln. Preserve xUnit v3, C# idioms, Trait("Category", "General"), portable source-linked coverage and net48 compatibility of linked production code. Do not use net10-only APIs in production because they compile in tests. No test run was performed for this skill update; attribute counts are static, not TRX results.

| Class | Actual coverage |
| --- | --- |
| CommandLineTests | Invalid path/extension/directory -> 1 with unchanged files; uppercase .CUE reaches failing conversion -> 2. Calls Run with StringWriter, not actual subprocess. |
| ConversionFileTests | Empty/unaligned/exhausted tracks after valid one, invalid names/directory references, missing later file and exclusive reopen, existing descriptor/full/gap output preservation (7000-byte sentinel), case-insensitive basename collision across directories, output alias to source, duplicate input via ./, late conflicts at final staging callback, concurrent same-CUE runs, injected exception after staging and handle cleanup. |
| ConversionGeometryTests | 4499/4500 MSF boundary, exact patterned suffix and Unicode name; tab/lowercase/bare REM and en-US/tr-TR; density marker below/equal/above threshold and exact GDI rows. |
| CueValidationTests | Malformed quotes/directives, unsupported modes/types, missing/shared FILE, malformed/invalid INDEX, nonzero gaps, 100th track rejection, duplicate/skipped/out-of-range TRACK numbers, no mutations. |
| TrackCopyTests | PartialReadStream (max 2 bytes/read), premature EOF despite reported length, length change before copying, growth during read with no out-of-range bytes written. |

`TemporaryDisc` creates unique gdidrop-tests-* roots, UTF-8 BOM CUE fixtures, independent track text, byte snapshots keyed by relative path, exact before/after comparison and no `.gdidrop-*` directories. Dispose recursively removes only its owned fixture root. Keep fixtures bounded; sparse/patterned tails test sector arithmetic without real games. Restore CurrentCulture in finally. Concurrent test uses two tasks, Barrier with 15-second timeout and TestContext.Current.CancellationToken; validates one success/one IOException plus complete output and originals. Do not replace independent expectations with production-computed expected values or remove meaningful tests to get green. Modern test-only APIs (using var, Array.Fill, CreateTempSubdirectory, GetRelativePath) are not net48 production APIs.

## Additional regression priorities (not existing coverage)
| Area | Independent observable result |
| --- | --- |
| Path boundaries | Rejected traversal/rooted/UNC/drive-relative/ADS/device names, reserved names, control chars, descendants/reparse roots, hard-link aliases; no access outside authorized fixture, sentinel preserved. Current invalid-name tests are not comprehensive path security coverage. |
| Publication | Failure after first successful File.Move; unrelated competing files preserved, partial result reported, descriptor absent, remaining staging cleaned. Existing late conflict tests inject BEFORE publication; they do not prove rollback after partial moves. |
| Cleanup | Failure after descriptor commit, cleanup errors aggregated with primary error, ownership changes in staging; report committed data separately from cleanup. |
| Geometry | Explicit maximum accumulated LBA, invalid helper arguments, nonzero/zero gaps, supported MODE2/2352 and CDI/2352, global/lowercase/duplicate density markers, final exact descriptor bytes and original names. |
| Streams | Inject write failure, no space, changing same-length source where permitted, read/seek faults, dispose on failure. Retain short-read and exact remaining-count assertions. |
| Native compatibility | Actual net48 assembly and resource load on Windows, non-BOM code-page CUE, x86/x64, real CLI process codes/stdout without GUI, extra args policy. |
| GUI | STA actual drag/drop, second drop, progress ordering, error and close/forced shutdown, disposal while worker runs, original visual behavior. No native UI coverage in current suite. |

Use synthetic input and owned roots; never run destructive regression tests on user disc images. Tests should reveal defects, not merely check a wrapper or framework behavior. Mutation checks where useful should exercise production code and restore mutations; report actual results only.

## Verification commands (not executed in this update)
Run from repository root with .NET 10 SDK. On supported environments run the actual linked suite:
```powershell
$tests = 'Source\gdidrop.Tests\gdidrop.Tests.csproj'
dotnet test $tests -c Release --logger 'trx;LogFileName=gdidrop.trx' --results-directory 'TestResults'
if ($LASTEXITCODE -ne 0) { throw 'Regression tests failed.' }
```
Inspect TRX discovered/passed/failed/skipped counts; no-build requires a matching successful build. On Windows with Visual Studio MSBuild and .NET Framework 4.8 targeting pack, also build the real application and solution; the application no longer requires packages.config restore:
```powershell
dotnet restore 'Source\gdidrop.Tests\gdidrop.Tests.csproj'
if ($LASTEXITCODE -ne 0) { throw 'Test restore failed.' }
msbuild 'Source\gdidrop.sln' /t:Rebuild /p:Configuration=Release
if ($LASTEXITCODE -ne 0) { throw 'Release solution build failed.' }
```
Check actual resource loading and CLI/GUI separately. Sonar still forces preserialized resources and both pipelines restore a nonexistent packages.config; audit/fix those settings as a separate task, do not claim this command proves CI passes. Distinguish portable tests, actual Windows build, native integration, Sonar and emulator playback. Respect static-only requests.
