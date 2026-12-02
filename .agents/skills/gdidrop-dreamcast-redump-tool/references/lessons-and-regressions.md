# History and static audit candidates

## Verified history
- `44454b2` First working version: upstream drag/drop baseline; `4c67b4103fed9a4d0d058fdf6f1114d8c41bf2a3` v1.1 body refers to README for changes. Patch confirms addition of CLI/STA branch, exception handling conditional on formLoaded, original track basenames plus `[gdidrop]`, quoted descriptor filenames, CUE-based GDI filename instead of disc.gdi, centered startup, icon and net48. Preserve automation and correct file naming; no return to generic track numbers or unconditional Invoke/MessageBox. High-density and gap calculations predate that patch, so do not claim they were fixed in v1.1.
- `4d88c91` CI and encodings; `02375ff50690236dbb7a6ad9b41c478871dd63ba` adds System.Resources.Extensions and packages.config plus references. `1c12cae5ab2ef2fa6be9ca9cdd4aeffb44b2ab13` changes .gitattributes/.gitignore/App.config encodings. Preserve real project configuration rather than extrapolating from other repositories.
- Later commits are chiefly README/funding/CI changes. No separate changelog or transcript available; do not invent past failures, test runs, emulator certifications or unrecorded user decisions. User README says changes were minimal for personal bulk conversion and that C# is not their main language; prefer focused fixes over needless modernization.

## Current static candidates (not reproduced)
| Priority | Source | Finding and required regression |
| --- | --- | --- |
| High | CopyFileWithGapOffset | OpenWrite overwrites from start without truncation; stale tail/partial overwrite. Test pre-existing longer destination, preserve bytes on conflict. |
| High | DoConversion | File.WriteAllText replaces existing GDI; earlier tracks remain after later failure. Validate all conflicts first and plan verified publication; descriptor last. |
| High | DoConversion | CUE FILE is combined without containment; rooted or traversal references can read unintended files. Output base is reduced with GetFileNameWithoutExtension, but physical output containment, aliases and collisions still need checks. Test inert outside sentinel and pre-existing output junctions/aliases. |
| High | Conversion | Arbitrary parser-recognized data/file types copied as raw 2352; unknown values default to AUDIO/BINARY. Reject unsupported types before copy rather than generating mislabeled images. |
| High | CountIndexFrames / gap copy | Int32 arithmetic, unchecked constructor fields, no index/length/alignment validation; beyond-EOF offset can yield negative or misleading sector counts. Test invalid MSF, zero indices and incomplete sectors. |
| High | CueSharp | Current FILE consumed once, so shared-file TRACK layouts lack meaningful DataFile; missing FILE may yield null; parse permits no tracks. Explicitly reject unsupported/incomplete layout, don't output an empty success descriptor. |
| High | Form1 | Reentrant DragDrop starts overlapping workers and overwrites convertThread; no operation guard, shared progress/animation. Test duplicate drops and same/different CUE paths. |
| High | Form1 | Exception path leaves inProgress true; foreground worker and Invoke can outlive closed form. MessageBox on worker without owner, no cancellation/shutdown coordination. Verify state recovery and close at safe boundary. |
| High | CopyFileWithGapOffset | Manual stream closing only on success; exception while opening output/copying leaks stream. Test injected failures and immediate exclusive reopen/deletion of fixture after failure. |
| Medium | Parser | `Substring(0, IndexOf(' '))` assumes separator, malformed quotes and track-relative commands can throw; tab handling and culture-sensitive ToUpper problematic. ParseFlags recursion and repeated array resizing can be unbounded/expensive. Test diagnostics and long synthetic directives. |
| Medium | CLI | Form constructor before validation, additional arguments ignored, conversion catch not covering entire startup, `throw ex` loses stack. Preserve codes and no-dialog behavior; add focused tests before refactoring. |
| Medium | Conversion | File length read separately from copy; concurrent source modifications can yield mismatched descriptor. Validate consistent identity and exact copied length. |
| Medium | UI | DragEnter casts potentially absent FileDrop; DragDrop trusts prior validation; animation counter/state shared across threads. AutoScaleMode.None; visual tests pending. |
| Medium | Build | packages.config restore and resource flags differ between CI pipelines; no explicit test run or project. Verify clean restore/build and actual resource loading. |

Prioritize safe output planning, exact sector validation and deterministic resource ownership before performance or visual modernization. Do not blindly fix the vendored CDDB TODO, restructure the entire parser, or broaden support for formats outside the requested task. Open static findings are candidates, not required preservation of defects.
