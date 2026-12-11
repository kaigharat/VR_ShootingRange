# Simbott VR Shooting Range

**Unity VR Advanced Practical Test — Simbott Technologies LLP**

> **Submission note:** This repository is the single source of truth for the project, source code, setup instructions, technical documentation, and test evidence. Update every `[VERIFY / FILL IN]` item and remove any feature claim that is not present and working in the submitted build.

## Project overview

Simbott VR Shooting Range is a Unity-based virtual-reality shooting-range project intended for two players connected over a local network. The practical test specifies a Meta Quest 3 used through PC Link, Unity `2022.3.62f2`, Windows, and DirectX 11.

The project is organized around independently maintained systems for VR input and interaction, weapons, ballistics, targets, pooling, multiplayer, replay, user interface, and testing. The exact implementation and completion status of each requirement must be confirmed against the final submitted build.

## Target environment

| Item | Target / configuration |
|---|---|
| Unity Editor | 2022.3.62f2 |
| Development OS | Windows |
| Graphics API | DirectX 11 |
| VR device | Meta Quest 3 |
| Runtime connection | Meta Quest Link / PC Link |
| Multiplayer | LAN, two players |
| Networking framework | Netcode for GameObjects |
| Performance target | 90 FPS (11.1 ms frame budget) |

## Repository layout

```text
Simbott.Final/
├── Assets/
├── Packages/
├── ProjectSettings/
├── Documentation/
│   ├── Technical_Design_Document.pdf
│   ├── Technical_Challenges.pdf
│   ├── Testing_and_Performance_Report.pdf
│   ├── Architecture_Diagram.png
│   └── Submission_Checklist.md
├── Demo/                         # Add the headset recording before submission
├── README.md
└── .gitignore
```

## Open the project

1. Install Unity Hub and Unity Editor `2022.3.62f2`.
2. Clone this repository.
3. In Unity Hub, select **Add** or **Open**, then select the repository's Unity project root (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
4. Allow Unity to resolve packages and import assets.
5. Check the XR plug-in configuration and confirm the intended PC Link runtime is available.
6. Open the project's designated entry scene: **[VERIFY / FILL IN: scene path and name]**.
7. Connect the Quest 3 through Meta Quest Link and run the scene.
8. For multiplayer testing, start one instance as host and connect a second instance on the same LAN using the project's connection flow: **[VERIFY / FILL IN: exact steps, address/port if applicable]**.

## Controls

Document the final in-project bindings here. Do not rely on this table until the bindings have been checked in the running build.

| Action | Final binding |
|---|---|
| Move | [VERIFY / FILL IN] |
| Turn | [VERIFY / FILL IN] |
| Grab / release | [VERIFY / FILL IN] |
| Fire | [VERIFY / FILL IN] |
| Reload | [VERIFY / FILL IN] |
| Menu interaction | [VERIFY / FILL IN] |

## Systems and requirements

The practical test asks for the following systems. Mark each one accurately in the final repository and link to its implementation or evidence where useful.

| System | Requirement summary | Final status |
|---|---|---|
| Custom interaction | Physics-based grab/release, two-hand rifle handling, hand velocity, handedness, seated mode | [VERIFY] |
| Weapons | Semi/burst/automatic modes, physical reload, chamber/jam, recoil, ScriptableObject configuration | [VERIFY] |
| Ballistics | Projectile simulation, gravity/wind, material response, high projectile count, anti-tunnelling | [VERIFY] |
| Targets | Four movement/armour types, hit zones, reactions, 300-target load, pooling | [VERIFY] |
| Multiplayer | Two-player LAN, host authority, hit validation, lag compensation, late join, reconnect | [VERIFY] |
| Replay | Rolling 30-second capture and in-world ghost playback; report KB/s | [VERIFY] |
| Comfort/UI | World-space UI, ray/poke, snap/smooth turn, vignette, versioned JSON saves | [VERIFY] |
| Code quality | Assembly definitions, tests, editor tool, batch build script | [VERIFY] |
| Performance | 90 FPS target, 300 targets, 500 bullets, second player, zero GC/frame after warm-up | [VERIFY] |

## Architecture

See [`Documentation/Architecture_Diagram.png`](Documentation/Architecture_Diagram.png) and [`Documentation/Technical_Design_Document.pdf`](Documentation/Technical_Design_Document.pdf). The diagram is a logical overview; replace or amend module names to match the actual namespaces, assemblies, and runtime dependencies in the project.

## Build

**Windows build procedure:** [VERIFY / FILL IN exact batch-mode command or Unity build steps, build target, output path, and required environment variables.]

The practical test requests a batch-mode script that creates a Windows build without opening the Editor. Link the script here once it exists: **[VERIFY / FILL IN script path]**.

## Tests and performance evidence

Test coverage, test execution instructions, measured results, and profiler evidence are recorded in [`Documentation/Testing_and_Performance_Report.pdf`](Documentation/Testing_and_Performance_Report.pdf).

Do not enter estimated or assumed measurements as measured results. Include the actual Unity Profiler captures for:
- a normal gameplay moment;
- the worst observed moment under the required load;
- GC allocation evidence after warm-up.

## Known limitations

List every incomplete or unverified requirement, why it was skipped or remains incomplete, and its impact:

| Requirement / limitation | Reason | Impact / next step |
|---|---|---|
| [FILL IN, or write “None” only after checking] | [FILL IN] | [FILL IN] |

## Technical challenges

See [`Documentation/Technical_Challenges.pdf`](Documentation/Technical_Challenges.pdf). Replace the prompts with three real problems encountered during development and explain the actual diagnosis and fix.

## Demo

Add the requested two-minute recording captured from inside the headset to `Demo/`. The recording should show the real submitted build and, where available, both players in the same session. Do not describe a feature in the video that is not present in the submitted build.

## Credits

Developed by **Kaivalya Gharat** for the Unity VR Advanced Practical Test issued by **Simbott Technologies LLP**.
