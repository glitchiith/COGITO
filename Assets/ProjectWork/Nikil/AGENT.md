# Agent Instructions

## Before Every Modification

- Read this file again.
- Confirm the requested scope and target path.
- Restrict changes to this project directory.
- Make the smallest logically correct change and verify it.

## Interaction Rules

- Treat context and future plans as information unless the user explicitly asks for action.
- Do only what was requested; avoid unrelated changes or architectural planning.
- Commit each major feature, fix, or other substantial work after completing it; do not wait for separate commit approval.
- Write long, highly descriptive commit messages that explain the purpose and all significant details involved in the changes.
- Only write code and provide help; defer file moves, file copies, Unity changes, and similar non-code work to the user unless the user explicitly asks me to perform it.

## Project Rules

- Keep Unity `.meta` files beside their assets so GUID references are preserved.
- Follow the existing C# style: four-space indentation, PascalCase for classes and public members, and descriptive serialized field names.
- Keep editor extensions in `Scripts/Editor/` and runtime scripts under `Scripts/`.
- Do not add or run tests unless explicitly requested. When requested, validate the relevant workflow in the Unity Editor and report what was checked.
