# SquadRTS historical framework review

Source baseline: `54438a8fe7004531aeb3f11c7d4065dcd1e34c00` (April 2023). The default `main` branch contains a license only. Original game code lives on `master`. This branch is an isolated verification experiment, not a game release.

## What is testable

- Unity Edit Mode tests: seven cases for generic layout geometry, empty/single-element inputs, and data configuration. Original historical layout code is preserved except for a small zero/one-element guard in the generic wedge layout. Tests do not evaluate weapon behavior or real-world tactics.
- Offline checks: package declarations/lock, source metadata, assembly references, duplicate metadata identities, and serialized scene presence.
- Unity menu: NDR > SquadRTS > Project Readiness (read-only diagnostics).

Run `python tools/verify_project.py` from the root. This is a structural audit, not a compiler or gameplay test.

Open the project with Unity 2020.3.47f1, then Window > General > Test Runner > EditMode > Run All. For batch execution on Windows PowerShell, with Unity closed:

```powershell
$unity = "C:\Program Files\Unity\Hub\Editor\2020.3.47f1\Editor\Unity.exe"
& $unity -batchmode -nographics -projectPath (Get-Location).Path -runTests -testPlatform EditMode -testResults TestResults.xml -logFile UnityTests.log
```

Check the XML and Unity log before claiming a pass. Unity is not installed/licensed in the current cloud environment; execution is not verified. A test failure must not be relabeled as a pass.

## Static engineering audit

Strengths: configurable ScriptableObject data; encapsulated unit/group representation; interfaces for procedural layout; multiple generic geometry strategies; Unity navigation integration; metadata and package lock in source control. The original implementation is useful evidence of historical programming experience.

Limitations: the sample scene contains only camera/light and no enabled build scenes; the branch does not contain a verified playable demonstration. The generic layout interface and movement controller duplicate responsibilities; irregular/circular directions, lifecycle validation and null/empty input handling need attention. Runtime behavior, performance, and test coverage are not yet verified.

Recommendation: worthwhile as a small reusable framework/evidence piece, not as the next full game. Timebox to a minimal test scene, clean API, and verified test run, then return to releasing Space Courier. Avoid turning this into an open-ended project.
