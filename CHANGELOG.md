# Changelog

## 1.1.1 - 2026-12-02

### Fixed

- Validate the complete CUE and track layout before writing results. Reject unsupported modes, missing files, duplicate track or output names, invalid indices, and incomplete raw sectors with a diagnostic.
- Prevent conversion from replacing existing GDI descriptors and full-copy or gap-copy tracks. Stage verified track data before publication and publish the GDI descriptor last.
- Copy exactly the planned byte range from each track, handle short reads, and keep source files intact when conversion fails.
- Parse tab-separated and lower-case CUE directives independently of the current culture.
- Run command-line conversions without initializing WinForms. Reject invalid or repeated drops and reset the drag-and-drop window after a conversion error.

### Added

- Add the `gdidrop.Tests` xUnit v3 regression project to the solution. GitHub Actions and AppVeyor run the suite. AppVeyor packages only the application.

Run the suite with the .NET 10 SDK using `dotnet test Source/gdidrop.Tests/gdidrop.Tests.csproj -c Release`.
