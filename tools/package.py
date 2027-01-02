"""Builds the mod archive for the plain game: dist/aetherkin_<version>.zip with the compiled mod and its assets.

The game compiles source mods without System.Collections and System.Linq, so the source folder only runs in VS Live.

    python tools/package.py
"""
import json
import subprocess
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUTPUT = ROOT / "bin" / "Release"


def main():
    subprocess.run(["dotnet", "build", str(ROOT / "AetherkinMod.csproj"), "-c", "Release", "-nologo", "-v", "q", "-p:DebugType=none"], check=True)
    version = json.loads((ROOT / "modinfo.json").read_text(encoding="utf-8-sig"))["version"]
    # Without the switch above the compiler writes the folder it worked in into the DLL
    built = (OUTPUT / "Aetherkin.dll").read_bytes()
    if any(str(folder).encode() in built for folder in (ROOT, Path.home())):
        raise SystemExit("The DLL names a folder of this computer. Delete obj/ and pack again.")
    archive = ROOT / "dist" / f"aetherkin_{version}.zip"
    archive.parent.mkdir(exist_ok=True)

    files = {"modinfo.json": ROOT / "modinfo.json", "Aetherkin.dll": OUTPUT / "Aetherkin.dll"}
    for extra in ("modicon.png", "LICENSE", "worldconfig.json"):
        if (ROOT / extra).exists():
            files[extra] = ROOT / extra
    for path in sorted((ROOT / "assets").rglob("*")):
        if path.is_file():
            files[path.relative_to(ROOT).as_posix()] = path

    with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as z:
        for name, path in files.items():
            z.write(path, name)
    print(f"{archive.relative_to(ROOT).as_posix()}: {len(files)} files, {archive.stat().st_size / 2**20:.1f} MB")


if __name__ == "__main__":
    main()
