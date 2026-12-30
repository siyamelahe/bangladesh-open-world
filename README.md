# Bangladesh Open World

A Bangladesh-inspired open-world 3D game prototype built with Unity. The project aims to support a scalable PC build first, with mobile-friendly controls and quality settings as the project develops.

## Current status

This repository is being prepared for the Unity project source. The complete game source has **not yet been uploaded**, and no successful build is claimed yet.

## Planned foundation

- Third-person player movement and follow camera
- Bangladesh-inspired roads, buildings, and environment
- Scalable graphics settings for lower-end devices
- PBR materials, emissive effects, color grading, and carefully budgeted reflections
- LOD, occlusion, and instancing where supported and measured
- Day/night and weather systems as the prototype grows

High-cost effects, especially volumetric lighting and planar reflections, must be optional and quality-scaled for performance.

## Add the Unity project safely

Commit the Unity project folders and files needed to recreate the project:
- `Assets/`
- `Packages/manifest.json`
- `Packages/packages-lock.json` (if present)
- `ProjectSettings/`

Do **not** upload `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, Unity license files, passwords, API tokens, or other secrets. The repository includes a Unity-oriented `.gitignore`.

## Build workflow

The GitHub Actions Windows build workflow is intended to be manual-only until Unity source and its version are committed. Before running it, configure the Unity licensing secret(s) in repository Actions secrets according to current GameCI Unity Builder documentation. Never put license contents or passwords in the repository.

A workflow run is not proof of a playable game unless it finishes successfully and publishes the Windows build artifact.

## License

No project license has been selected yet. Review rights and third-party asset licenses before choosing one.
