# gdidrop — Dreamcast Redump Tool

## Mandatory project skill
Use `gdidrop-dreamcast-redump-tool` for all repository work: implementation, review, fixes, tests, refactoring, UI, documentation, build and release preparation.
Select exactly one local copy, using native discovery when available:
- OpenAI Codex and compatible agents: `.agents/skills/gdidrop-dreamcast-redump-tool/SKILL.md`.
- Claude Code: `.claude/skills/gdidrop-dreamcast-redump-tool/SKILL.md`.
- Other agents: use their supported discovery mechanism or the `.agents/skills/` copy.
If the preferred copy is unavailable, use the identical alternative. Never load both copies. Resolve references relative to the selected skill. Report missing instructions instead of inventing compliance.

## Non-negotiable requirements
- Read the complete general standards, C# applicability rules, repository reference, file safety rules and all task-relevant references. Current explicit user instructions and verified contracts take precedence; VB.NET-specific conventions do not apply to this C# repository.
- Preserve the classic C# .NET Framework 4.8 console executable, its drag-and-drop GUI and scriptable CLI. Preserve the 1.1.1 removal of packages.config and System.Resources.Extensions. Keep the net10.0 xUnit v3 project linked to the actual non-UI production files; production remains net48-compatible. Treat stale CI restore references as defects, not reasons to restore removed dependencies.
- Preserve source CUE/track files, existing results and exact GDI naming/sector semantics for supported inputs. Treat CUE paths, types, indices and lengths as untrusted. Do not write outside the authorized output directory or overwrite existing data silently. Validate the entire plan before mutations; stage privately and publish the descriptor only after verified tracks. The 1.1.1 implementation now uses whole-plan validation, numeric staging files, exact bounded copies and non-overwriting descriptor-last publication. Preserve them; physical containment, cancellation and atomic multi-file publication are not guaranteed.
- Work only on authorized disc images; ordinary tests use synthetic sector data, isolated temporary directories and no commercial game content. Do not broaden scope to other disc formats or access-control circumvention.
- Do not claim test coverage or execution that does not exist. Respect static-only requests; distinguish build, tests, native GUI verification and emulator compatibility.
- Preserve upstream notices and unrelated work. Do not commit, push, publish, release, migrate or bump versions without explicit authorization. Keep both technical skill copies byte-identical. Private NOTES.md is local only: never load it as technical instruction, stage it or copy it to shared files or the other provider. Do not replace CLAUDE.md or edit .gitignore for skill installation.
