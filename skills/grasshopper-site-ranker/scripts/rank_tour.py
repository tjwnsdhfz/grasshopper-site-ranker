# -*- coding: utf-8 -*-
"""Run a short rank tour with the chart's own selection callback in Rhino 8."""
import os
import Rhino
import Grasshopper as gh
import System.Windows.Forms as Forms
import scriptcontext as sc

KEY = 'grasshopper-site-ranker.active-tour'


def start(interval_ms=1500):
    """Show up to three results, then return to the original selection.
    Changing tabs, changing input, manually choosing another rank or closing
    the chart cancels the tour. Nothing is baked or written to disk.
    """
    if KEY in sc.sticky:
        raise RuntimeError('A site tour is already running.')
    path = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'export_rank.py')
    env = dict(__file__=path, __name__='read_site')
    execfile(path, env, env)
    read = env['read_selection']
    first = read()
    doc = gh.Instances.ActiveDocument
    charts = [w for w in Forms.Application.OpenForms if w.Visible and
              w.GetType().Name == 'RankingWindow' and w.Text.startswith('Site Ranker')]
    if len(charts) != 1:
        raise ValueError('Show the ranking chart at stage 11 and try again.')
    chart = charts[0]
    count = len(first['ranking']) - 1
    if count < 2:
        raise ValueError('Generate at least two eligible layouts.')
    queue = []
    for r in (1, min(5, max(2, count // 2)), min(12, count)):
        if r != first['rank'] and r not in queue:
            queue.append(r)
    queue.append(first['rank'])
    timer = Forms.Timer()
    timer.Interval = max(650, int(interval_ms))
    log = []
    state = {'expected': first['rank'], 'finished': False, 'log': log}
    sc.sticky[KEY] = state

    def finish(message):
        timer.Stop()
        timer.Dispose()
        state['finished'] = True
        state['result'] = message
        if KEY in sc.sticky:
            del sc.sticky[KEY]
        Rhino.RhinoApp.WriteLine('Site Ranker / ' + message)

    def tick(sender, event):
        timer.Stop()
        try:
            if (gh.Instances.ActiveDocument != doc or chart.IsDisposed or
                    not chart.Visible):
                finish('Tour stopped. The active study changed.')
                return
            current = read()
            if current['ranking'] != first['ranking'] or current['rank'] != state['expected']:
                finish('Tour stopped. The ranking or selection changed.')
                return
            row = (current['rank'], current['case_id'], len(current['masses']),
                   len(current['units']) - 1)
            log.append(row)
            Rhino.RhinoApp.WriteLine('Rank %d / ID %d / %d solids / %d units' % row)
            if not queue:
                finish('Tour complete. Original rank restored.')
                return
            state['expected'] = queue.pop(0)
            chart.Pick(state['expected'])
            timer.Start()
        except Exception as error:
            finish('Tour stopped. ' + unicode(error))

    timer.Tick += tick
    timer.Start()
    return state


if __name__ == '__main__':
    try:
        start()
    except Exception as exc:
        Forms.MessageBox.Show(unicode(exc), 'Grasshopper Site Ranker')
