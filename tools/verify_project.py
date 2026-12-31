"""Read-only, offline checks of project structure; not a Unity compiler."""
from pathlib import Path
import json
import re
import sys

def inspect(root):
    root = Path(root)
    base = root / "Assets/NDRSquadSystem"
    checks, warnings = [], []
    def check(label, condition):
        checks.append((label, bool(condition)))
    manifest = json.loads((root / "Packages/manifest.json").read_text())
    lock = json.loads((root / "Packages/packages-lock.json").read_text())
    check("Unity test framework declared", "com.unity.test-framework" in manifest["dependencies"])
    check("Test framework locked", "com.unity.test-framework" in lock["dependencies"])
    check("Unity version exists", (root / "ProjectSettings/ProjectVersion.txt").is_file())
    required = list((base / "_Scripts").glob("*.cs")) + list((base / "Tests").rglob("*.cs")) + list(base.rglob("*.asmdef"))
    check("Script and assembly metadata present", len(required) >= 13 and all(Path(str(p)+".meta").is_file() for p in required))
    check("Sample scene and metadata present", (base / "Scenes/SampleScene.unity").is_file() and (base / "Scenes/SampleScene.unity.meta").is_file())
    runtime = json.loads((base / "_Scripts/NDRSquad.Runtime.asmdef").read_text())
    test = json.loads((base / "Tests/EditMode/NDRSquad.EditModeTests.asmdef").read_text())
    check("Tests reference runtime assembly", runtime["name"] in test["references"] and "TestAssemblies" in test["optionalUnityReferences"])
    guids = []
    for p in base.rglob("*.meta"):
        m = re.search(r"^guid: ([0-9a-f]{32})$", p.read_text(), re.M)
        if m: guids.append(m.group(1))
    check("No duplicate squad metadata GUIDs", len(guids) == len(set(guids)))
    settings = (root / "ProjectSettings/EditorBuildSettings.asset").read_text()
    if "m_Scenes: []" in settings:
        warnings.append("No enabled build scenes; playable build not established.")
    return checks, warnings

if __name__ == "__main__":
    checks, warnings = inspect(Path(__file__).resolve().parents[1])
    for name, ok in checks: print(("PASS" if ok else "FAIL"), name)
    for warning in warnings: print("WARNING", warning)
    print("Unity execution not assessed by this offline checker.")
    sys.exit(0 if all(ok for _, ok in checks) else 1)
