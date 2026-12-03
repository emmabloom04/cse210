# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 19 | All require upgrade |
| Total NuGet Packages | 0 | All compatible |
| Total Code Files | 69 |  |
| Total Code Files with Incidents | 19 |  |
| Total Lines of Code | 2416 |  |
| Total Number of Issues | 19 |  |
| Proposed Target Framework | net10.0 |  |
| Estimated LOC to modify | 0+ | at least 0.0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Test Coverage | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [csharp-prep/Prep1/Prep1.csproj](assessment/projects/Prep1.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [csharp-prep/Prep2/Prep2.csproj](assessment/projects/Prep2.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [csharp-prep/Prep3/Prep3.csproj](assessment/projects/Prep3.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [csharp-prep/Prep4/Prep4.csproj](assessment/projects/Prep4.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [csharp-prep/Prep5/Prep5.csproj](assessment/projects/Prep5.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [final/FinalProject/FinalProject.csproj](assessment/projects/FinalProject.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [final/Foundation1/Foundation1.csproj](assessment/projects/Foundation1.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [final/Foundation2/Foundation2.csproj](assessment/projects/Foundation2.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [final/Foundation3/Foundation3.csproj](assessment/projects/Foundation3.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [final/Foundation4/Foundation4.csproj](assessment/projects/Foundation4.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prepare/Learning02/Learning02.csproj](assessment/projects/Learning02.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prepare/Learning03/Learning03.csproj](assessment/projects/Learning03.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prepare/Learning04/Learning04.csproj](assessment/projects/Learning04.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prepare/Learning05/Learning05.csproj](assessment/projects/Learning05.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prove/Develop02/Develop02.csproj](assessment/projects/Develop02.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prove/Develop03/Develop03.csproj](assessment/projects/Develop03.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prove/Develop04/Develop04.csproj](assessment/projects/Develop04.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [prove/Develop05/Develop05.csproj](assessment/projects/Develop05.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [sandbox/Sandbox/Sandbox.csproj](assessment/projects/Sandbox.md) | net8.0 | 🟢 Low | — | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 0 | 0.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***0*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [csharp-prep/Prep1/Prep1.csproj](assessment/projects/Prep1.md)
- [csharp-prep/Prep2/Prep2.csproj](assessment/projects/Prep2.md)
- [csharp-prep/Prep3/Prep3.csproj](assessment/projects/Prep3.md)
- [csharp-prep/Prep4/Prep4.csproj](assessment/projects/Prep4.md)
- [csharp-prep/Prep5/Prep5.csproj](assessment/projects/Prep5.md)
- [final/FinalProject/FinalProject.csproj](assessment/projects/FinalProject.md)
- [final/Foundation1/Foundation1.csproj](assessment/projects/Foundation1.md)
- [final/Foundation2/Foundation2.csproj](assessment/projects/Foundation2.md)
- [final/Foundation3/Foundation3.csproj](assessment/projects/Foundation3.md)
- [final/Foundation4/Foundation4.csproj](assessment/projects/Foundation4.md)
- [prepare/Learning02/Learning02.csproj](assessment/projects/Learning02.md)
- [prepare/Learning03/Learning03.csproj](assessment/projects/Learning03.md)
- [prepare/Learning04/Learning04.csproj](assessment/projects/Learning04.md)
- [prepare/Learning05/Learning05.csproj](assessment/projects/Learning05.md)
- [prove/Develop02/Develop02.csproj](assessment/projects/Develop02.md)
- [prove/Develop03/Develop03.csproj](assessment/projects/Develop03.md)
- [prove/Develop04/Develop04.csproj](assessment/projects/Develop04.md)
- [prove/Develop05/Develop05.csproj](assessment/projects/Develop05.md)
- [sandbox/Sandbox/Sandbox.csproj](assessment/projects/Sandbox.md)


