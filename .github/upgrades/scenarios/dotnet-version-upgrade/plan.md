# .NET 10 Upgrade Plan

### Selected Strategy
**Top-Down (Application-First)** — Upgrade applications before shared libraries.
**Rationale**: The solution has 19 projects, above the strategy threshold for an incremental approach. All 19 are standalone `net8.0` console applications with no project references, package references, or assessed API issues.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | Top-Down | The assessment found 19 independent executable projects, so incremental application-first work is the safer fit at this solution size. |

## Project Classification

All projects are console applications. There are no shared libraries or project-to-project dependencies, so each application is independently upgradeable and no multi-targeting or library-consolidation phase is needed.

Applications: `Prep1`–`Prep5`, `FinalProject`, `Foundation1`–`Foundation4`, `Learning02`–`Learning05`, `Develop02`–`Develop05`, and `Sandbox`.

## Tasks

### 01-prerequisites: Verify the .NET 10 toolchain

Confirm the installed .NET SDK supports `net10.0` and check for repository-level SDK pinning that could prevent the solution from building with that target. The environment currently reports SDK 10.0.404; no package upgrades, SDK-style conversions, or project dependency ordering were identified by the assessment.

**Done when**: SDK compatibility is confirmed and any applicable repository SDK pinning is accounted for.

### 02-upgrade-applications: Retarget all standalone console applications

Update all 19 projects in `csharp-prep/`, `final/`, `prepare/`, `prove/`, and `sandbox/` from `net8.0` to `net10.0` together. The assessment found all projects SDK-style and low complexity, with no NuGet packages, package compatibility issues, or API migration issues. Before editing, verify each project file still matches the assessed shape; preserve unrelated source changes in the dirty working tree.

**Done when**: All 19 projects target `net10.0`, the full solution builds with zero errors, and any existing test projects pass (none were identified in the assessment).
