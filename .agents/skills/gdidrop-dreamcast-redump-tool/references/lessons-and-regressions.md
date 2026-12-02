# History and static audit candidates

## Verified history
- `44454b2` upstream working version; `4c67b4103fed9a4d0d058fdf6f1114d8c41bf2a3` v1.1 body refers to README. Added CLI, conditional GUI behavior, original basenames plus [gdidrop], quoted filenames, CUE-based GDI filename instead of disc.gdi, centered startup, icon and net48. Keep working naming/geometry and CLI contract.
- `02375ff50690236dbb7a6ad9b41c478871dd63ba` added System.Resources.Extensions/packages.config; `1c12cae` encoding changes. This dependency decision was superseded by v1.1.1. `7dceb63` installed agent instructions; `9bc2ea380af055af22df3e3bbe4d7c1b8e0c5aa9` v1.1.1 introduces CHANGELOG.md, GdiConverter, CommandLine, strict parser, tests, CI changes and removes packages.config. README unchanged. The actual patch confirms the corrections below. No new private transcript was opened; do not invent additional historical fixes/test results.

## Resolved historical defects and regression guards
| Prior defect | Implemented correction |
| --- | --- |
| OpenWrite could overwrite and leave stale bytes; WriteAllText replaced GDI | Fixed numeric staging files, CreateNew, reject existing outputs, File.Move no overwrite and descriptor last. |
| Later track failure left earlier output | Whole-plan validation, stage all tracks before publication; failure during publication may still be partial. |
| FILE could escape CUE directory | Component validation and rejection of descendant reparse points; not full physical confinement. |
| Unknown/cooked/shared-file layouts treated as raw | Strict TextReader parser plus supported BINARY/raw mode/index/track count/order checks. |
| Unchecked MSF/offset and truncated sector lengths | Valid ranges, checked long byte/LBA arithmetic, aligned nonempty tracks, end LBA bounded. |
| Short read and EOF not validated; manual stream leaks | Bounded exact copy with short-read loop and length checks, using/finally handles. |
| Parser assumed spaces and current-culture uppercase | Space/tab grammar, invariant tokens and numbers, bounded strict track/index counts, iterative ParseFlags. |
| CLI initialized WinForms; throw ex and abrupt exits | CommandLine.Run separated, Main returns codes, no form on CLI. |
| Invalid/overlapping drops, error stuck inProgress, worker UI writes | Shared drop validation, operation guard, BeginInvoke completion and state recovery; block ordinary active close. |
| No tests / application plus test artifacts | Source-linked xUnit v3 net10 project, CI test commands and app-only AppVeyor archive. |

## Open candidates (static; not reproduced)
| Priority | Source | Finding / regression |
| --- | --- | --- |
| High | CI | Both restore nonexistent packages.config; Sonar preserialized flag stale relative to removed package. Validate actual build/resource load, do not restore obsolete dependencies just to satisfy CI. |
| High | GdiConverter.ResolveInputPath | No checks on selected root/ancestors, attribute-to-open race and hard-link aliases; lexical checks are not a sandbox. Add safe sentinel and Windows reparse tests. |
| High | StageAndPublish | Check-then-create staging directory and later operations assume unchanged identity. Do not delete unproven paths; test race/cleanup failure. |
| High | StageAndPublish | Nonatomic sequence of moves; concurrent destination may appear after final recheck. Existing concurrent test is not a proof of all schedules or partial publication recovery. |
| High | Cleanup | Successful GDI followed by cleanup error returns CLI code 2/GUI error; distinguish committed result from cleanup failure, test both aggregate and success-with-cleanup-error branches. |
| High | Copy and plan | No space preflight, no cancellation, size check cannot detect same-length changes or prove content authenticity. Maintain bounded memory and source preservation. |
| Medium | CopyTrackData | Internal helper assumes validated offset/buffer/stream capabilities; invalid values may silently do nothing or fail misleadingly. Establish contracts if extending callers. |
| Medium | CueSharp | Strict parser ignores unknown directives; public constructors retain different behavior; unbounded line/metadata lengths and repeated array resizing may be costly. Keep vendored compatibility and do not claim universal CUE validation. |
| Medium | GUI | Forced close, foreground worker lifetime and dropped BeginInvoke completion; no cancellation or joined owner. Verify actual Windows lifecycle. |
| Medium | Tests | net10 source links cannot detect net48 API mismatch, resource/encoding differences or WinForms/entry-point integration. Add native tests only when justified and isolated. |
| Medium | CLI | Additional arguments still ignored, initial path/diagnostic calls outside catch; no E2E process tests. Preserve current contract unless intentionally changing. |

Prioritize the stale CI restore and resource configuration, then physical file boundaries and post-move failure tests. Do not preserve old bugs, revive obsolete dependencies, broaden conversion scope or assert that all risks are eliminated by the 1.1.1 changes.
