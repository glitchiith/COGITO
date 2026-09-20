# Repository Guidelines

## Project Structure & Module Organization

This directory contains Unity game content for room generation. `RoomGen.unity` is the main scene. C# source files are under `Scripts/`, with editor-only tooling in `Scripts/Editor/`. Room data and prefab assets are stored in `Scripts/Room1.asset` and `Rooms/`. Blender source and exported model files are kept in `Blender/`. Keep Unity `.meta` files alongside their corresponding assets.

## Build, Test, and Development Commands

No build scripts or test projects are present in this directory. Open the parent Unity project in the project’s configured Unity Editor, then open `RoomGen.unity` to work on this content. Use the Unity Editor’s normal build workflow when a project-level build is required. Do not add or run tests unless explicitly requested.

## Coding Style & Naming Conventions

For C# files, follow the existing style: four-space indentation, PascalCase for classes and public members, and descriptive names for serialized fields and methods. Keep editor extensions in `Scripts/Editor/` and runtime code in `Scripts/`. Name Unity assets according to their role, such as `Room1.asset` or `nsew.prefab`.

## Testing Guidelines

There is no testing framework or coverage requirement in the current directory. When explicitly requested, validate changes in the Unity Editor and document the scene or workflow checked.

## Commit & Pull Request Guidelines

Recent commits use short, descriptive subjects, for example `Main Menu, Pause Menu` and `BossRollingAndLaser`. Keep commit subjects concise and explain the affected scene, script, or asset in the pull request. Include reproduction or verification steps for behavior changes and screenshots when a Unity scene or UI appearance changes.

## Agent-Specific Instructions

Read `AGENT.md` before making changes. Do not commit before asking for approval. Make only the smallest requested change, write logically correct code, do only what was asked, and avoid extra architectural planning. Restrict all updates to this directory.
