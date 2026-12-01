# GitHub Copilot Instructions for Radiology (Continued) RimWorld Mod

## Mod Overview and Purpose

Radiology (Continued) is an update to the AUTOMATICs mod for RimWorld. This mod adds the ability to bombard your colonists and prisoners with harmful radiation, potentially resulting in amazing mutations, burns, or cancer. The functionality is accessible through a new research tree tab and new architect tab for researched buildings.

## Key Features and Systems

### Research and UI
- **Research Tree Tab**: New research tab for accessing Radiology functionality.
- **Architect Tab**: New architect tab for placing researched buildings.

### Building and Irradiation Process
- **Chamber Building**: A platform for standing on.
- **Irradiator**: A building that faces the Chamber.
- **UI for Chamber**: Assigning colonists to the Chamber.
- **Continuous Irradiation**: Colonists and prisoners performing the irradiation job remain assigned after each 60-tick pulse. Eligibility checks still stop treatment when power, health, or assignment requirements are not met.

### Filters and Blockers
- **Filters**: Adjust the kind of radiation (normal, rare, burn).
- **Blockers**: Select which body parts to irradiate.

### Safety
- **Safe for Add/Remove**: Can be safely added or removed from a save file without corruption.

## Coding Patterns and Conventions

### C# Code Organization
- **Source Files**: Located in the `Source/Radiology` directory.
- **Classes and Methods**: Follow standard C# naming conventions.
- **Harmony Patching**: Extensively used for modding, with patches organized in specific files.

### XML Integration
- **Defs Files**: Located in the `Defs` directory.
- **XML Structure**: Follows RimWorld's XML structure for defining buildings, hediffs, recipes, and effects.

## Harmony Patching

Radiology (Continued) heavily relies on Harmony patching for modding. Key areas include:
- **Building Behavior**: Patches for building interactions and behaviors.
- **Colonist Effects**: Patches for applying radiation effects on colonists.
- **Game Mechanics**: Patches for modifying game mechanics related to mutations and cancer.

## Suggestions for Copilot

### C# Code
- **Harmony Patching**: Use Copilot to generate Harmony patches for specific modding tasks.
- **Building Logic**: Assist with adding new building behaviors and interactions.
- **Colonist Effects**: Help with implementing radiation effects on colonists.

### XML Integration
- **Defs Creation**: Use Copilot to generate XML definitions for new buildings, hediffs, and recipes.
- **Modification**: Assist with modifying existing XML files to add or change features.

### General
- **Mod Integration**: Assist with integrating Radiology (Continued) with other mods.
- **Documentation**: Help with updating documentation and README files with new features and changes.

By following these guidelines, developers can effectively utilize GitHub Copilot to enhance the Radiology (Continued) mod, ensuring consistency and efficiency in both C# and XML coding.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

