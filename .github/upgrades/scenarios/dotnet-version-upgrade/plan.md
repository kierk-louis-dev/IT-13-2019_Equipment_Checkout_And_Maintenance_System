# .NET Version Upgrade Plan

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The solution has one project, so there is no dependency graph to manage. |
| Unsupported API Handling | Fix Inline | The assessment reports API compatibility findings in the sole project; concrete build-breaking changes will be resolved in the upgrade task. |
| Windows Native APIs | Windows Compatibility Pack | The project uses Windows Forms and System.Drawing and remains a Windows desktop application. |
| Nullable Reference Types | Leave Disabled | Keeping nullable analysis disabled avoids adding warning churn during the framework migration. |
| Test Coverage | Skip | The user chose not to generate pre-upgrade tests; the assessment recommends coverage because the project is medium difficulty. |

### Selected Strategy
**All-at-Once** — Upgrade all projects simultaneously in a single operation.
**Rationale**: One project with no dependency graph; the .NET Framework migration rules select All-at-Once for a single-project solution.

## Projects

### EquipTrack
- Project: `EquipTrack/EquipTrack/EquipTrack.csproj`
- Current target: `net48`
- Target: `net10.0-windows`
- Type: SDK-style Windows Forms application

## Tasks

### 01-equiptrack-net10: Upgrade EquipTrack to .NET 10

Upgrade the sole SDK-style Windows Forms project from `net48` to `net10.0-windows`. The assessment found no existing NuGet dependencies and reported 8,008 API compatibility findings, dominated by common Windows Forms and System.Drawing types; validate concrete compiler errors rather than mechanically rewriting standard desktop UI APIs. Preserve the user's existing uncommitted source changes and the existing disabled-nullability setting.

Apply the confirmed Windows Compatibility Pack choice only as required for the Windows-specific APIs used by the project. Verify that any package added is compatible with the target framework, restore the solution, and correct actual source or project configuration issues that prevent the .NET 10 build. No generated test baseline is in scope.

**Done when**: `EquipTrack.sln` restores and builds successfully for `net10.0-windows` with no errors, the project targets the selected Windows TFM, and all pre-existing worktree edits remain preserved.
