# .NET Version Upgrade

## Confirmed Parameters

- Target framework family: `net10.0`
- Windows desktop target framework: `net10.0-windows`
- Input mode: `solution`
- Solution: `EquipTrack/EquipTrack.sln`
- Flow mode: automatic

## User Preferences

- Preserve the existing uncommitted worktree changes and integrate them into the .NET 10 upgrade.

## Source Control

- Source branch: `main`
- Working branch: `upgrade/net10`
- Commit strategy: leave changes uncommitted (user-confirmed)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Compatibility
- Unsupported API Handling: Fix Inline
- Windows Native APIs: Windows Compatibility Pack

### Modernization
- Nullable Reference Types: Leave Disabled

### Reliability
- Test Coverage: Skip

## Strategy

**Selected**: All-at-Once
**Rationale**: The solution contains one project, so there is no dependency graph to manage.

### Execution Constraints

- Upgrade the sole EquipTrack project as one atomic change.
- Preserve existing user edits; change only what is required for the .NET 10 Windows target.
- Validate the .NET SDK and restore dependencies before building.
- Build the whole solution after the project and API changes.
- Keep nullable reference types disabled and do not generate a test baseline.
