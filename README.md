# SpireInsight

Scaffold for a Godot + C# mod/tooling project focused on run analysis, build profiles,
and reward recommendations.

## Structure

- `scripts/`: runtime entrypoints, core services, UI, patches, and utilities
- `data/`: build definitions and rule data
- `tools/`: helper scripts for scraping and export flows
- `docs/`: development notes and API references

## Getting Started

1. Open the project in your editor of choice.
2. Adjust `SpireInsight.csproj` and `project.godot` to match your local Godot/.NET setup.
3. Fill in runtime hooks inside `scripts/ModEntry.cs`.

## Status

This repository currently contains a starter skeleton only.
