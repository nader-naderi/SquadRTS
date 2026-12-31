# SquadRTS — Unity squad systems prototype

Historical Unity/C# squad-system prototype (2023): modular unit management, data-driven configuration, formation geometry, and a separate automated verification branch. Not a shipped game.

## What this repository demonstrates

- C# interfaces and modular components for group and unit management.
- ScriptableObject-based configuration of squad composition and spacing.
- Procedural formation geometry and Unity NavMesh integration.
- A historical engineering snapshot, originally committed in April 2023 using Unity 2020.3.47f1.

## Where to review the code

| Branch | Purpose |
| --- | --- |
| [master](https://github.com/nader-naderi/SquadRTS/tree/master) | Original 2023 Unity source, assets and project settings, preserved unchanged. |
| [review/testability](https://github.com/nader-naderi/SquadRTS/tree/review/testability) | Later verification branch with Editor diagnostics, seven Unity Edit Mode test cases, one generic single-element geometry correction, and offline CI. |

The default branch contains this overview and the original license, not the Unity project. Start with `master` for historical source or `review/testability` for the verification work.

## Verified status

[GitHub Actions structural verification](https://github.com/nader-naderi/SquadRTS/actions/runs/52940258075): **7/7 checks passed**, covering packages, metadata, assembly references and scene presence.

The seven Unity Edit Mode tests are implemented, **not yet run in Unity**. No playable build or runtime benchmark is claimed. The sample scene is an empty setup (camera and light), with no configured build scenes.

See [TESTING.md](https://github.com/nader-naderi/SquadRTS/blob/review/testability/TESTING.md) for reproduction steps, known limitations and the distinction between historical code and later verification.

**Portfolio scope:** a compact reusable game-systems prototype and engineering case study, not a released game.

Author: Nader Naderi.
