---
name: grasshopper-site-ranker
description: Generate and compare housing massing layouts for a Rhino site using a 16-stage Grasshopper definition. Connect a site boundary, exclusions and surrounding buildings, adjust density, daylight and view inputs, rank options and switch live Rhino previews by clicking a chart. Use for 그래스호퍼 대지 배치안 생성, 주동 배치 최적화, 일조·조망 비교, 순위 그래프, 라이노 모델 전환, and 3DM or CSV export.
license: MIT
---

# Grasshopper Site Ranker

## Fixed-unit daylight repair

After selecting a base rank, use **11B → Auto** or pass `settings=dict(autoLight=True, radius=24, passes=3)` to the builder. Radius is metres per move, not a total displacement limit. When views matter, add `limitView=True, viewLoss=1.0` (0–20 percentage points): moves that take mean view openness further below the original rank are rejected, cumulatively over all passes. Without it views may fall. Report the setting with the result. Compare the Base and Preview rows of Repair → Metrics. Preserve all units and check stage 14 before export. A selected block can move with up to two nearby blocks. Report unchanged results honestly. This bounded grid search does not guarantee an optimum. Rank and Top15 remain the original alternatives. The current geometry and unit samples follow Preview. Export includes Daylight.csv with both scores and the repair settings in Selection.json.

## Identify the study

Use Rhino 8 for Windows with Grasshopper and IronPython 2.7 on Rhino's UI thread. This skill contains the complete builder under `scripts/src`. Keep the whole directory together. Never open an untrusted definition or bypass a trust prompt. Start from the user's intended model and preserve existing tabs and unsaved work. The tool opens a new Grasshopper document.

- For a real site, identify one simple horizontal closed polyline in the active Rhino document. Prefer the user's selection or an explicit object ID. Verify units and site area. Use optional coplanar closed polylines for excluded land, and Breps for surrounding obstructions. To retain a building on the site, include its footprint in the exclusions too.
- If a different file supplies geometry, convert its lengths to current Rhino units exactly once. Keep offsets and elevation. Curves require 3–1,000 edges. Approximate unsupported boundaries on a copy only with a tolerance suitable for the study. Record the approximation.
- For an example explicitly use one of the six synthetic sites. Do not replace a missing real boundary with a demo.
- Determine north and latitude from project information. Angles run counterclockwise from world +X. North along +Y gives south −90°. Stage 02 controls façade direction separately from true south in 07. Disclose assumptions before interpreting sunlight.

Read [the method](references/method.md) or [한국어](references/method.ko.md) for constraints, sampling, score normalization, output fields and limits. Treat the results as schematic options. Density limits are design inputs. The simplified sun and view proxies cannot certify compliance.

## Launch

For an interactive run, open Grasshopper and use Rhino `_RunPythonScript` with `scripts/site_ranker.py`. Choose **My boundary**, pick one boundary, then exclusions and context. Press Enter to skip either optional set. Set south, façade direction and latitude. With a live Rhino bridge, discover the absolute skill path and call the same builder directly on the Rhino UI thread.

```python
import System
path = r"C:\tools\grasshopper-site-ranker\scripts\site_ranker.py"
api = dict(__file__=path, __name__="site_study")
execfile(path, api, api)
# boundary_id is the actual Rhino object ID from the user's document.
doc, nodes = api["build"](
    boundary=System.Guid(str(boundary_id)), keepouts=[], context=[],
    settings=dict(angle=-90, south=-90, lat=37.5, step=4, setback=3,
                  gap=7, low=3, high=12, bcrmax=38, farmax=230,
                  goal=4, wu=50, ws=30, wv=20, minsup=75, seed=42, budget=768))
api["activate"](doc, nodes)
```

Replace the example settings with project inputs. Lists accept Rhino GUIDs for live references, or actual RhinoCommon curves and Breps for snapshots. Use `api["build"](example=4)` only for the courtyard demo. With actual geometry check **07** in stage **01**, the area, exclusion count and context count. Stop and repair missing references before accepting results.

## Generate and compare

1. Inspect 01–04 for the polygon, local axes, grid and fitting building types. For a narrow site try finer sampling or a different rotation. An empty search is inconclusive.
2. At 05 set floor range, building count, BCR, FAR, gap, seed and trial budget. Pause the search while changing several controls, then re-enable it. Start small. Maximum budget is 4,096. Read counts from actual outputs.
3. Check 06–09 for density, sun and view assumptions. At 10 choose an objective and a minimum supply ratio. For weighted mode use a positive weight sum.
4. At 11 click a rank number or line. Verify the Rank slider, layout ID, 12 massing, 13 samples and 14 audit. The visible ranking includes up to 15 eligible layouts. If the window was closed, toggle the graph off and on. Fit the Rhino viewport and enable Grasshopper shaded preview if necessary.
5. For automated comparison, run `scripts/rank_tour.py` with a visible chart. It uses the chart's own selection callback, prints rank, ID, solid count and units in Rhino, and returns to the starting selection. Wait for completion. For an actual click test use the chart UI and verify a change of geometry and a repeat selection. Distinguish programmatic playback, recorded frames and real-time video.
6. At 15–16 adjust context, façade colours and guides. Never bake over working geometry. The live preview changes with the rank. Existing baked objects are static.

## Verify and deliver

Check stage 14 **Pass**, the selected ID and its unit count, and confirm at least two distinct results if available. Check closed solids, GFA versus volume divided by storey height, and a return to the original selection. Report any missing data or warnings. For export, run `scripts/export_rank.py` from the active study. It creates a fresh directory with separate editable massing solids in `Massing.3dm`, `Top15.csv`, `Units.csv` and `Selection.json`. Reopen to verify. Export does not save the GH document. Use Save As to preserve the study separately. A definition with live GUIDs requires its matching Rhino file. Keep client files local unless sharing is authorized.
