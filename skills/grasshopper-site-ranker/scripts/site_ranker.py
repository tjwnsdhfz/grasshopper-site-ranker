# -*- coding: utf-8 -*-
"""Rhino 8 for Windows, IronPython 2.7. Run with _RunPythonScript.
MIT License / Copyright (c) 2026 tjwnsdhfz
"""
import os
import System
import Rhino
try:
    import Grasshopper as gh
except ImportError:
    Rhino.RhinoApp.RunScript('_Grasshopper', False)
    import Grasshopper as gh
import Grasshopper.Kernel.Special as special
import Grasshopper.Kernel.Types as types
from System.Collections.Generic import List

HERE = os.path.dirname(os.path.abspath(__file__))
SAMPLES = ['Rectangle', 'Trapezoid', 'L shape', 'Courtyard', 'Corridor', 'Tall neighbours']


def _read(path):
    env = {'__file__': path, '__name__': 'site_ranker_module'}
    execfile(path, env, env)
    return env


def _value(nodes, key, value):
    obj = nodes[key]
    if isinstance(obj, special.GH_NumberSlider):
        d = System.Decimal(float(value))
        if d < obj.Slider.Minimum or d > obj.Slider.Maximum:
            raise ValueError('%s is outside the slider range' % key)
        obj.SetSliderValue(d)
    elif isinstance(obj, special.GH_ValueList):
        chosen = set(value if isinstance(value, (tuple, list)) else [value])
        if not chosen or not chosen.issubset(set(int(e.Expression) for e in obj.ListItems)):
            raise ValueError('Invalid choice for ' + key)
        if len(chosen) > 1 and key not in ('types', 'combos'):
            raise ValueError('Choose one value for ' + key)
        for e in obj.ListItems:
            e.Selected = int(e.Expression) in chosen
    elif isinstance(obj, special.GH_BooleanToggle):
        if not isinstance(value, bool):
            raise ValueError('Expected True or False for ' + key)
        obj.Value = value
    else:
        raise ValueError('Not an editable control: ' + key)
    obj.ExpireSolution(False)


def _attach(node, values, wrapper):
    refs = List[wrapper]()
    rh = Rhino.RhinoDoc.ActiveDoc
    for item in values:
        if isinstance(item, System.Guid):
            if not rh.Objects.FindId(item):
                raise ValueError('Missing Rhino reference: ' + str(item))
        refs.Add(wrapper(item))
    if refs.Count:
        node.SetPersistentData(refs)


def build(example=4, boundary=None, keepouts=None, context=None,
          settings=None, show_graph=True):
    """Return a fresh document and named nodes. Examples 1..6 or one boundary.
    Accept Rhino object GUIDs for live references or native geometry for snapshots.
    """
    if gh.Instances.ActiveCanvas is None:
        raise RuntimeError('Open Grasshopper first.')
    if boundary is None and (example not in range(1, 7) or keepouts or context):
        raise ValueError('Choose example 1..6 or provide one boundary.')
    modules = os.path.join(HERE, 'src')
    assembly = _read(os.path.join(modules, 'Assemble.py'))
    doc, nodes = assembly['create'](modules, show_graph)
    _value(nodes, 'example', 6 if boundary is not None else example - 1)
    if boundary is not None:
        _attach(nodes['site'], [boundary], types.GH_Curve)
        _attach(nodes['keep'], keepouts or [], types.GH_Curve)
        _attach(nodes['near'], context or [], types.GH_Brep)
    for key, value in (settings or {}).items():
        if key not in nodes or key == 'example':
            raise ValueError('Unknown or reserved control: ' + key)
        _value(nodes, key, value)
    return doc, nodes


def activate(doc, nodes, fit=True):
    """Use a new tab. Never save, close or bake another definition."""
    canvas = gh.Instances.ActiveCanvas
    if canvas is None or canvas.InvokeRequired:
        raise RuntimeError('Run in Grasshopper on the Rhino UI thread.')
    gh.Instances.DocumentServer.AddDocument(doc)
    canvas.Document = doc
    doc.NewSolution(True)
    canvas.Refresh()
    rh = Rhino.RhinoDoc.ActiveDoc
    view = rh.Views.ActiveView
    if fit and view is not None:
        box = nodes['render'].ClippingBox
        if box.IsValid:
            view.ActiveViewport.ZoomBoundingBox(box)
    rh.Views.Redraw()
    return doc, nodes


def _objects(prompt, kind, single=False):
    getter = Rhino.Input.Custom.GetObject()
    try:
        getter.SetCommandPrompt(prompt)
        getter.GeometryFilter = kind
        getter.SubObjectSelect = False
        getter.EnablePreSelect(single, True)
        getter.AcceptNothing(not single)
        result = getter.Get() if single else getter.GetMultiple(1, 0)
        if result == Rhino.Input.GetResult.Nothing and not single:
            return []
        if result != Rhino.Input.GetResult.Object:
            return None
        return [getter.Object(i).ObjectId for i in range(getter.ObjectCount)]
    finally:
        getter.Dispose()


def main():
    import rhinoscriptsyntax as rs
    if gh.Instances.ActiveCanvas is None:
        Rhino.RhinoApp.RunScript('_Grasshopper', False)
    if gh.Instances.ActiveCanvas is None:
        rs.MessageBox('Open Grasshopper, then run this script again.')
        return
    custom = u'Rhino  /  My boundary   직접 입력'
    save = u'Export selected rank  /  3DM + CSV'
    tour = u'Preview rank tour  /  순위 자동 시연'
    choices = [custom] + ['%02d  %s' % (i + 1, s) for i, s in enumerate(SAMPLES)] + [tour, save]
    picked = rs.ListBox(choices, 'Choose a site or export the active result',
                        'Grasshopper Site Ranker', custom)
    if not picked:
        return
    try:
        if picked == tour:
            _read(os.path.join(HERE, 'rank_tour.py'))['start']()
            return
        if picked == save:
            _read(os.path.join(HERE, 'export_rank.py'))['main']()
            return
        if picked == custom:
            ot = Rhino.DocObjects.ObjectType
            boundary = _objects(u'Site  /  수평 폐합 폴리라인 한 개', ot.Curve, True)
            if not boundary:
                return
            keep = _objects(u'KeepOut  /  제외 경계 선택, 없으면 Enter', ot.Curve)
            if keep is None:
                return
            near = _objects(u'Context  /  주변동 Brep 선택, 없으면 Enter',
                            ot.Brep | ot.Surface | ot.Extrusion)
            if near is None:
                return
            if boundary[0] in keep:
                raise ValueError('The site boundary cannot also be a keep-out.')
            south = rs.GetReal(u'True south from +X, CCW / 북쪽이 +Y이면 -90', -90, -180, 180)
            if south is None:
                return
            angle = rs.GetReal(u'Facade direction from +X, CCW / 주동 정면 방향', south, -180, 180)
            if angle is None:
                return
            latitude = rs.GetReal(u'Latitude / 대지 위도', 35.85, -85, 85)
            if latitude is None:
                return
            doc, nodes = build(boundary=boundary[0], keepouts=keep, context=near,
                               settings=dict(angle=angle, south=south, lat=latitude))
        else:
            doc, nodes = build(example=choices.index(picked))
        activate(doc, nodes)
        if nodes['mass'].VolatileDataCount == 0:
            rs.MessageBox(u'No ranked model. Check 01, 04, 05 and 10.\n경계, 격자, 밀도, 점수 설정을 확인하세요.')
    except Exception as error:
        rs.MessageBox(unicode(error), 16, 'Grasshopper Site Ranker')


if __name__ == '__main__':
    main()
