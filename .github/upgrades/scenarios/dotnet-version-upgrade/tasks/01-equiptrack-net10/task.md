# Task: Upgrade EquipTrack to .NET 10

## Objective

Upgrade the EquipTrack Windows Forms application from .NET Framework 4.8 to .NET 10 while preserving the existing user edits and desktop behavior.

## Scope

- Project: `EquipTrack/EquipTrack/EquipTrack.csproj`
- Solution: `EquipTrack/EquipTrack.sln`
- Target: `net10.0-windows`
- Strategy: All-at-Once

## Research Findings

- The project is already SDK-style; no project-format conversion is needed.
- The project currently has no NuGet dependencies.
- The assessment reports 1 mandatory project TFM issue, 6,803 mandatory `Api.0001` findings, and 1,205 potential `Api.0002` findings. The examples are standard WinForms members such as `Control.PerformLayout` and `Form.Text`, and System.Drawing types such as `Font`; these must be validated against the Windows-specific TFM and compiler rather than mechanically rewritten.
- The assessment identifies 348 Windows Forms legacy-control findings. A targeted source search found no uses of `StatusBar`, `DataGrid`, `ContextMenu`, `MainMenu`, `MenuItem`, or `ToolBar`.
- The confirmed Windows Compatibility Pack option adds `Microsoft.Windows.Compatibility` version `11.0.0`, reported as supported for `net10.0-windows`.
- The assessment reports no `Api.0003` behavioral notices and no existing tests. The confirmed Test Coverage option is Skip.
- The worktree contains pre-existing edits in the project file and application sources. Preserve all of them except changes required to complete the upgrade.
- No `// STUB:` markers or `global.json` files were found.

## Steps

1. Retarget the project to `net10.0-windows`, preserving the existing Windows Forms, nullable, language-version, namespace, and assembly settings unless the .NET 10 build demonstrates a necessary adjustment.
2. Add the confirmed Windows Compatibility Pack package at the supported version.
3. Restore and build the full solution; fix concrete compatibility errors while avoiding mass edits based solely on the assessment's standard WinForms/System.Drawing API incident counts.
4. Confirm the application project has no remaining package or target-framework errors and that all pre-existing worktree edits remain present.

## Behavioral API Review

No `Api.0003` behavioral notices were reported, so no behavior-change review items or extra runtime checks were identified by the assessment.

## Done When

The solution restores and builds successfully for `net10.0-windows` with no errors, the selected package is compatible, the user’s existing edits remain preserved, and no existing test suite is omitted from validation.
