"""Checks src/SkinBones.cs against the installed Shaman's models. Read-only; nothing from Shaman is written to disk.

  python -I tools/check_skin.py "<path to ShamanMod.dll>"     (needs: pip install UnityPy dnfile)

Passes when leaving out the bones SkinBones names gives exactly the bone order the second skin's mesh was made for,
on both the in-game and the lobby model. Exits 1 if not.
"""
import pathlib
import re
import sys
import zlib

import dnfile
import UnityPy

source = (pathlib.Path(__file__).resolve().parent.parent / "src" / "SkinBones.cs").read_text(encoding="utf-8")
const = dict(re.findall(r'const string (\w+) = "([^"]+)"', source))
left_out = set(re.findall(r'"([^"]+)"', re.search(r"NotInSecondSkin\s*=[^{]*\{(.*?)\}", source, re.S).group(1)))

bundle = None
for r in dnfile.dnPE(sys.argv[1]).net.resources:
    data = r.data if isinstance(r.data, (bytes, bytearray)) else getattr(r.data, "data", b"") or b""
    if bytes(data[:7]) == b"UnityFS":
        bundle = bytes(data)
env = UnityPy.load(bundle)
meshes, renderers, transforms, names = {}, [], {}, {}
for o in env.objects:
    kind = o.type.name
    if kind == "Mesh":
        t = o.read_typetree()
        meshes[t["m_Name"]] = t
    elif kind == "SkinnedMeshRenderer":
        renderers.append(o.read_typetree())
    elif kind == "Transform":
        transforms[o.path_id] = o.read_typetree()
    elif kind == "GameObject":
        names[o.path_id] = o.read_typetree()["m_Name"]


def path_of(transform):
    parts = []
    while transform in transforms:
        parts.insert(0, names[transforms[transform]["m_GameObject"]["m_PathID"]])
        transform = transforms[transform]["m_Father"]["m_PathID"]
    return parts


transform_of = {t["m_GameObject"]["m_PathID"]: p for p, t in transforms.items()}
mesh = meshes[const["SecondSkinMesh"]]
checked = failed = 0
for r in renderers:
    where = path_of(transform_of[r["m_GameObject"]["m_PathID"]])
    if len(where) != 2 or where[1] != const["BodyPart"]:
        continue
    bones = [path_of(b["m_PathID"]) for b in r["m_Bones"]]
    # A mesh stores its bones as hashes of their paths; the path can start at any parent.
    by_hash = {zlib.crc32("/".join(p[i:]).encode()): p[-1] for p in bones for i in range(len(p))}
    wanted = [by_hash.get(h) for h in mesh["m_BoneNameHashes"]]
    kept = [p[-1] for p in bones if p[-1] not in left_out]
    ok = kept == wanted and len(bones) - len(kept) == len(left_out)
    checked += 1
    failed += not ok
    print("PASS" if ok else "FAIL", f" {'/'.join(where)}: {len(bones)} bones, {len(kept)} kept, the second skin needs {len(wanted)}")
print(f"\n{checked - failed} passed, {failed} failed")
sys.exit(0 if checked == 2 and not failed else 1)
