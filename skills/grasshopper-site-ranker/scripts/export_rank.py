# -*- coding: utf-8 -*-
"""Export the current checked result from Site Ranker without baking to the model."""
import os
import codecs
import json
import tempfile
import Grasshopper as gh
import Rhino


def read_selection():
    doc = gh.Instances.ActiveDocument
    if not doc or not (doc.Properties.Description or '').startswith('Grasshopper Site Ranker'):
        raise ValueError('Activate a Site Ranker definition first.')
    if not doc.Enabled or not doc.EnableSolutions:
        raise ValueError('Enable the Grasshopper solver and recompute first.')

    def outgoing(label, port=None):
        matches = [o for o in doc.Objects if o.NickName == label and
                   (port is None or hasattr(o, 'Params'))]
        if len(matches) != 1:
            raise ValueError('Could not identify the original ' + label + ' component.')
        param = matches[0]
        if port is not None:
            param = next(p for p in param.Params.Output if p.NickName == port)
        return [o.Value for o in param.VolatileData.AllData(True) if o is not None]

    if outgoing('Audit', 'Pass') != [True]:
        raise ValueError('No checked result. Solve the definition and inspect stage 14.')
    ranks = outgoing('Rank', 'Top15')
    units = outgoing('Units', 'UnitCSV')
    key = int(outgoing('Rank', 'ChosenId')[0])
    row = next(r.split(',') for r in ranks[1:] if int(r.split(',')[1]) == key)
    pieces = outgoing('Mass  /  BAKE')
    ids = outgoing('Plans', 'BuildingIds')
    levels = outgoing('Plans', 'Levels')
    if (not pieces or len(pieces) != len(ids) or len(pieces) != len(levels)
            or not all(b.IsValid and b.IsSolid for b in pieces)
            or len(units) - 1 != int(row[2])
            or any(int(r.split(',')[0]) != key for r in units[1:])):
        raise ValueError('Inconsistent model, unit samples or ranking. Recompute first.')
    repair = []
    options = {}
    stage = [o for o in doc.Objects if o.NickName == 'Repair' and hasattr(o, 'Params')]
    if stage:
        repair = outgoing('Repair', 'Metrics')
        # Definitions saved before the view limit existed simply omit those two keys.
        for param in stage[0].Params.Input:
            if param.NickName in ('Apply', 'Radius', 'Passes', 'LimitView', 'MaxLoss'):
                options.update((param.NickName, o.Value) for o in param.VolatileData.AllData(True)
                               if o is not None)
        if len(repair) != 3 or int(repair[2].split(',')[1]) != len(units)-1:
            raise ValueError('Recompute stage 11B before exporting.')
    return dict(comparison=repair, options=options, rank=int(row[0]), case_id=key, ranking=ranks, units=units,
                masses=pieces, building_ids=ids, levels=levels)


def export_selected(parent):
    """Write one new subdirectory. The Rhino document and GH definition stay untouched."""
    if not os.path.isdir(parent):
        raise ValueError('Choose an existing output directory.')
    result = read_selection()
    meta = dict(rank=result['rank'], case_id=result['case_id'],
                mass_count=len(result['masses']), units=len(result['units']) - 1)
    folder = tempfile.mkdtemp(prefix='rank_%02d_case_%04d_' % (
        result['rank'], result['case_id']), dir=parent)
    model = Rhino.FileIO.File3dm()
    try:
        rh = Rhino.RhinoDoc.ActiveDoc
        model.Settings.ModelUnitSystem = rh.ModelUnitSystem
        meta['model_units'] = str(rh.ModelUnitSystem)
        for index, brep in enumerate(result['masses']):
            attributes = Rhino.DocObjects.ObjectAttributes()
            attributes.Name = 'Block %02d / piece %02d' % (result['building_ids'][index], index + 1)
            for name, value in [('CaseId', result['case_id']), ('Rank', result['rank']),
                                ('Building', result['building_ids'][index]),
                                ('Floors', result['levels'][index])]:
                attributes.SetUserString(name, str(value))
            model.Objects.AddBrep(brep, attributes)
        path = os.path.join(folder, 'Massing.3dm')
        if not model.Write(path, 8):
            raise IOError('Could not write the massing model.')
        check = Rhino.FileIO.File3dm.Read(path)
        if check is None:
            raise IOError('Could not reopen the new model.')
        try:
            if (check.Settings.ModelUnitSystem != rh.ModelUnitSystem or
                    check.Objects.Count != len(result['masses']) or
                    not all(item.Geometry.IsSolid for item in check.Objects)):
                raise IOError('3DM check failed.')
        finally:
            check.Dispose()
    finally:
        model.Dispose()
    tables = [('Top15.csv', 'ranking'), ('Units.csv', 'units')]
    if result['comparison']:
        tables.append(('Daylight.csv', 'comparison'))
        meta['daylight_repair'] = result['options']
        meta['ranking_scope'] = 'Top15 is the original ranking. Units and Massing describe Preview in Daylight.csv.'
    for name, key in tables:
        with codecs.open(os.path.join(folder, name), 'w', 'utf-8-sig') as handle:
            handle.write(u'\r\n'.join(result[key]) + u'\r\n')
    with codecs.open(os.path.join(folder, 'Selection.json'), 'w', 'utf8') as handle:
        handle.write(json.dumps(meta, indent=2))
    return folder


def main():
    import rhinoscriptsyntax as rs
    parent = rs.BrowseForFolder(message='Choose a folder for a new 3DM and CSV result set')
    if parent:
        try:
            rs.MessageBox(export_selected(parent), 0, 'Saved site study')
        except Exception as error:
            rs.MessageBox(unicode(error), 16, 'Grasshopper Site Ranker')


if __name__ == '__main__':
    main()
