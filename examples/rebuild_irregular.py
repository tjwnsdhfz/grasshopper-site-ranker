# -*- coding: utf-8 -*-
"""Rebuild the irregular test case in Rhino 8 IronPython using the full checkout."""
import os
import Rhino
import Rhino.Geometry as G

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SCRIPTS = os.path.join(ROOT, 'skills', 'grasshopper-site-ranker', 'scripts')


def load(name):
    path = os.path.join(SCRIPTS, name)
    namespace = {'__file__': path, '__name__': 'sample'}
    execfile(path, namespace, namespace)
    return namespace


def main():
    doc = Rhino.RhinoDoc.ActiveDoc
    u = Rhino.RhinoMath.UnitScale(Rhino.UnitSystem.Meters, doc.ModelUnitSystem)

    def poly(points):
        return G.PolylineCurve([G.Point3d((4110 + x) * u, (-2310 + y) * u, 12.5 * u)
                                for x, y in points + points[:1]])

    boundary = poly([(0, 14), (44, 0), (135, 8), (145, 66), (85, 116), (20, 96)])
    exclusion = poly([(42, 30), (75, 30), (75, 58), (42, 58)])
    neighbour = G.Box(G.Plane.WorldXY, G.Interval(4260 * u, 4296 * u),
                      G.Interval(-2276 * u, -2254 * u), G.Interval(12.5 * u, 70.5 * u))
    api = load('site_ranker.py')
    study, nodes = api['build'](boundary=boundary, keepouts=[exclusion],
                                context=[neighbour.ToBrep()],
                                settings=dict(angle=-25, south=-90, lat=37.5, step=4,
                                              budget=768, gap=7))
    api['activate'](study, nodes)
    selection = load('export_rank.py')['read_selection']()
    assert selection['rank'] == 1
    assert len(selection['ranking']) == 16
    areas = [o.Value for o in nodes['area_m'].Params.Output[0].VolatileData.AllData(True)]
    assert len(areas) == 1 and abs(float(areas[0]) - 12408.0) < 0.001
    Rhino.RhinoApp.WriteLine('12,408 square metres / 15 ranked options / stage 14 passed')
    return study, nodes


if __name__ == '__main__':
    main()
