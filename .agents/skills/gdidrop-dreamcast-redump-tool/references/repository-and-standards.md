# Repository baseline and dependencies

Inspected master `af373668418aca5315c80b06277f0a2c8f5a858d`, 34 commits. The supplied archive contains all 33 remote blobs plus a local CLAUDE.md. Source/content hashes were compared as raw Git blobs or LF-normalized text, preserving binary bytes. No local Git history in the supplied archive; physical clone failed DNS; commit history and tree retrieved through GitHub. No AI conversation transcript was supplied. No standalone changelog exists; README and commit history are the historical sources. Recheck actual sources before applying historical instructions.

- `Source/gdidrop.sln` contains a single classic `Source/gdidrop/gdidrop.csproj` (ToolsVersion 15.0), C#, .NET Framework 4.8, OutputType Exe, root namespace/assembly `gdidrop`, AnyCPU Debug/Release, no explicit Prefer32Bit. No SDK-style project or test project. Do not assert process bitness from AnyCPU alone. The six `.cs` files are UTF-8 BOM/CRLF in the supplied checkout. No explicit LangVersion. `App.config` declares .NETFramework v4.8. AssemblyVersion and AssemblyFileVersion both 1.1.0.0; neutral resources `en`.
- `Program.cs` is the STA CLI/GUI entry; `Form1.cs` hosts conversion, UI state and the `ThreadDto` public entry; `CueSharp.cs` is vendored CueSharp 0.5 (2007), not a NuGet package. `Form1.Designer.cs`, `Form1.resx`, `Properties/Resources.Designer.cs`, `Properties/Resources.resx` and `Resources/*.png` are designer/resources. Preserve `cdcopy.ico`, context menu, idle/working images and their registration. New `.cs` files need explicit Compile Include in the classic project. Keep partial classes and designer relationships.
- Actual NuGet configuration is packages.config plus HintPath references and System.ValueTuple targets import/EnsureNuGetPackageBuildImports. System.Resources.Extensions 10.0.9 is declared and referenced; it was added by commit `02375ff`. Do not infer removal or migration from another repository. Preserve packages.config and restore it using NuGet; migration is a separate task.

| Package | Version |
| --- | --- |
| Microsoft.Bcl.HashCode | 6.0.0 |
| System.Buffers | 4.6.1 |
| System.Collections.Immutable | 10.0.9 |
| System.Formats.Nrbf | 10.0.9 |
| System.Memory | 4.6.3 |
| System.Numerics.Vectors | 4.6.1 |
| System.Reflection.Metadata | 10.0.9 |
| System.Resources.Extensions | 10.0.9 |
| System.Runtime.CompilerServices.Unsafe | 6.1.2 |
| System.ValueTuple | 4.6.2 |

Assembly versions are not package versions. Sonar workflow passes GenerateResourceUsePreserializedResources=true; project does not explicitly set it, and AppVeyor does not explicitly pass it. Check real restore/build/resource-loading behavior before changing any resource dependency. Do not remove resource support simply because another project removed it.

README limits this utility to appropriate Dreamcast Redump BIN/CUE images, not unlicensed CD-ROM conversion or arbitrary CUE formats. It reports tested filename formatting with DEMUL, Flycast and redream, not universal compatibility. BSD 2-Clause repository license (Feyris-Tan), vendored CueSharp attribution (Wyatt O'Day), EasyRPG RTP animation attribution. Preserve notices and verify redistribution terms before asset changes. No need to introduce dependencies on DevCase or other projects.
