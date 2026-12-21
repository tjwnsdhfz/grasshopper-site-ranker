"""Convert Site Ranker's synthetic Irregular.gh rank 1, case 301 only.
Python 3.10+, pip install rhino3dm. Export the rank from Rhino in mm, then run
python rank_glb.py Massing.3dm rank-1.glb
Coordinates become local metres (X, Z, -Y), centered in plan at ground level.
Storey lines are surface colour only. No user metadata or world offset is copied.
"""
import argparse
import json
import math
from pathlib import Path
import struct

import rhino3dm as rh


def require(test, description):
    if not test:
        raise ValueError(description)


def rectangle(brep, floors):
    require(isinstance(brep, rh.Brep) and brep.IsValid and brep.IsSolid
            and len(brep.Vertices) == 8 and len(brep.Edges) == 12 and len(brep.Faces) == 6
            and all(f.IsPlanar(1e-5) for f in brep.Faces) and all(e.IsLinear() for e in brep.Edges),
            "Expected a solid rectangular Brep with planar faces and straight edges")
    points = [(v.Location.X / 1000, v.Location.Y / 1000, v.Location.Z / 1000)
              for v in brep.Vertices]
    cx, cy, _ = [sum(a) / 8 for a in zip(*points)]
    points.sort(key=lambda p: p[2])
    bottom, top = [sorted(row, key=lambda p: math.atan2(p[1]-cy, p[0]-cx))
                   for row in (points[:4], points[4:])]
    for k, (a, b) in enumerate(zip(bottom, top)):
        prev, nxt = bottom[k-1], bottom[(k+1) % 4]
        require(abs(a[2] - bottom[0][2]) < 1e-7 and
                math.dist(b, (a[0], a[1], a[2]+3.6*floors)) < 1e-7,
                "Expected level floors and vertical sides at 3.6 m per storey")
        dot = sum((x-y)*(z-y) for x, y, z in zip(prev, a, nxt))
        require(math.dist(a, nxt) > 1e-6 and abs(dot) < 1e-6, "Expected a rectangular base")
    return bottom + top


def colour(hex_code):
    def linear(c):
        return c/12.92 if c <= 0.04045 else ((c+0.055)/1.055)**2.4
    return tuple(linear(v/255) for v in bytes.fromhex(hex_code))


def surfaces(points, floors, number):
    wall = colour({5:"EA8240", 7:"15988F"}.get(number, "8EA9C5"))
    joint = tuple(c * .44 for c in wall)
    yield points[3::-1], (0, -1, 0), wall
    yield points[4:], (0, 1, 0), colour("F2F6FA")
    for i, left in enumerate(points[:4]):
        j = (i+1) % 4
        right = points[j]
        length = math.dist(left, right)
        normal = ((left[2]-right[2])/length, 0, (right[0]-left[0])/length)
        # Shade a narrow band below each slab edge, staying on the original face.
        for level in range(floors):
            for a, b, tint in [(0, 3.46, wall), (3.46, 3.6, joint)]:
                low, high = [(level * 3.6 + h)/(floors * 3.6) for h in (a, b)]
                quad = [[p+(q-p)*t for p, q in zip(points[k], points[k+4])]
                        for k, t in ((i,low), (j,low), (j,high), (i,high))]
                yield quad, normal, tint


def build(source):
    model = rh.File3dm.Read(str(source))
    require(model and model.Settings.ModelUnitSystem == rh.UnitSystem.Millimeters
            and len(model.Objects) == 11, "Expected 11 pieces in a millimetre document")
    schedule = {1:14, 2:10, 3:12, 4:14, 5:11, 6:12, 7:14, 8:13, 9:9}
    pieces = []
    for obj in model.Objects:
        data = dict(obj.Attributes.GetUserStrings())
        num, floors = int(data["Building"]), int(data["Floors"])
        require(data["CaseId"] == "301" and data["Rank"] == "1"
                and schedule.get(num) == floors, "Expected rank 1, case 301")
        pieces.append((num, rectangle(obj.Geometry, floors)))
    require(sorted(n for n, _ in pieces) == [1,2,3,4,5,5,6,7,7,8,9],
            "Wrong grouping for case 301")
    xx, yy, zz = zip(*(p for _, box in pieces for p in box))
    x0, y0, z0 = (min(xx)+max(xx))/2, (min(yy)+max(yy))/2, min(zz)
    require(all(abs(box[0][2]-z0) < 1e-7 for _, box in pieces), "Expected common ground")
    nodes, meshes, materials, views, accessors = [], [], [], [], []
    stream = bytearray()

    def attribute(rows, target=34962):
        is_index = target == 34963
        offset = len(stream)
        for row in rows:
            stream.extend(struct.pack("<H" if is_index else "<3f", *row))
        views.append(dict(buffer=0, byteOffset=offset, byteLength=len(stream)-offset, target=target))
        values = list(struct.iter_unpack("<H" if is_index else "<3f", stream[offset:]))
        accessors.append(dict(bufferView=len(views)-1, count=len(rows),
                              componentType=5123 if is_index else 5126,
                              type="SCALAR" if is_index else "VEC3",
                              min=list(map(min, zip(*values))), max=list(map(max, zip(*values)))))
        return len(accessors)-1

    for num, floors in schedule.items():
        name = f"Building {num:02}"
        props = dict(CaseId=301, Rank=1, Building=num, Floors=floors)
        nodes.append(dict(name=name, children=[], extras=props))
        materials.append(dict(name=name, pbrMetallicRoughness=dict(metallicFactor=0, roughnessFactor=.85)))
    for index, (num, box) in enumerate(pieces):
        local = [(x-x0, z-z0, y0-y) for x,y,z in box]
        positions, normals, colors, indices = [], [], [], []
        for quad, norm, tint in surfaces(local, schedule[num], num):
            indices.extend((len(positions)+i,) for i in (0,1,2,0,2,3))
            positions.extend(quad)
            normals.extend([norm]*4)
            colors.extend([tint]*4)
        attrs = dict(POSITION=attribute(positions), NORMAL=attribute(normals), COLOR_0=attribute(colors))
        prim = dict(attributes=attrs, material=num-1, indices=attribute(indices, 34963))
        name = f"Piece {index+1:02}"
        meshes.append(dict(name=name, primitives=[prim]))
        nodes[num-1]["children"].append(len(nodes))
        nodes.append(dict(name=name, mesh=index, extras=nodes[num-1]["extras"]))
    doc = dict(asset=dict(version="2.0"), scene=0, scenes=[dict(nodes=list(range(9)))],
               nodes=nodes, meshes=meshes, materials=materials, bufferViews=views,
               accessors=accessors, buffers=[dict(byteLength=len(stream))])
    metadata = json.dumps(doc, separators=(",",":"), allow_nan=False).encode()
    metadata += b" " * (-len(metadata) % 4)
    return (struct.pack("<4sIII4s", b"glTF", 2, 28+len(metadata)+len(stream), len(metadata), b"JSON")
            + metadata + struct.pack("<I4s", len(stream), b"BIN\x00") + stream)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    require(args.output.suffix.lower() == ".glb", "Choose a new .glb path")
    data = build(args.source)
    with args.output.open("xb") as output:
        output.write(data)
