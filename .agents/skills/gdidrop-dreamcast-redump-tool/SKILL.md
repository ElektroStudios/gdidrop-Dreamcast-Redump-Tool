---
name: gdidrop-dreamcast-redump-tool
description: Maintain and review the C# gdidrop Dreamcast CUE-to-GDI conversion utility, including CueSharp parsing, raw-sector arithmetic, safe track output, CLI/WinForms lifecycle, regression tests, net48 compatibility, net10 source-linked tests and releases. Use for any work in this repository.
---

# gdidrop engineering protocol

## Required workflow
1. Inspect the current working tree, target, project includes, dependencies, README, and affected code before editing. Treat the pinned baseline as history, not a substitute for current inspection.
2. Always read [coding-standards.md](references/coding-standards.md), [csharp-applicability.md](references/csharp-applicability.md), [repository-and-standards.md](references/repository-and-standards.md), and [safe-file-boundaries.md](references/safe-file-boundaries.md). The language-specific applicability reference governs this C# repository; skip VB-only rules in implementation.
3. Read the corresponding detailed references before modifying their components:
   - [cue-parser-and-disc-contract.md](references/cue-parser-and-disc-contract.md): CueSharp, supported layout, sector calculations, GDI serialization.
   - [conversion-and-publication.md](references/conversion-and-publication.md): input identity, exact streaming copies, collisions, publication and failure handling.
   - [cli-and-ui-lifecycle.md](references/cli-and-ui-lifecycle.md): command-line behavior, drag/drop, thread affinity, animation and shutdown.
   - [testing-and-verification.md](references/testing-and-verification.md): actual xUnit v3 source-linked suite, missing coverage and verification boundaries.
   - [lessons-and-regressions.md](references/lessons-and-regressions.md): historical decisions, open static findings and regression priorities.
   - [delivery-and-release.md](references/delivery-and-release.md): project registration, versioning, licensing, CI and delivery.
4. Identify existing behavior, desired correction, risks and impacted callers; keep changes minimal and preserve successful supported conversions. Do not preserve an unsafe behavior merely because it exists.
5. For bug fixes, create independent regression fixtures that fail for the actual defect. If tests cannot be run, distinguish static review from execution. Never use the user's original disc collection as a fixture.
6. Verify all authorized changes, report failures and limitations, and deliver exact requested paths only. Never change source, dependencies, release state or other files merely to update this skill.
