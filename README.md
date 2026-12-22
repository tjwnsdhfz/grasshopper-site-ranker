# Grasshopper Site Ranker

**Pick a site. Generate housing layouts. Click a rank to change the live Rhino model.**

[Download the Grasshopper definition](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/SiteRanker.gh) · [Try an irregular site](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/Irregular.gh) · [Install the skill](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/grasshopper-site-ranker.zip) · [한국어](README.ko.md)

### 11B · Improve daylight at a fixed unit count

![Rhino and Grasshopper recording of Auto moving buildings and restoring the baseline at 77 homes](assets/daylight-11b.gif)

**77 homes, 6 buildings.** In the former Gyeongju Station study (rank 3, GJ2065), four homes received less than two hours of simulated winter-solstice sunlight. After repositioning four buildings, all 77 reached the threshold. Mean sunlight rose from 6.21 to 6.98 hours. The recording shows Auto on, off and on again.

This study excludes terrain and surrounding building heights. The downloadable [irregular example](examples/Irregular-Daylight.csv) is a separate test: failures dropped from 63 to 29 at 313 homes, while the open-view estimate fell from 48.06% to 46.55%.

Pick a rank and switch on **11B → Auto**. The solver moves an underlit building with up to two neighbours and recalculates every window. **Radius** sets metres per step and **Passes** limits accepted steps. Switch off to restore the ranked baseline.

To protect views as well, switch on **View limit** and set **Max loss %p**, the largest drop in the open-view estimate you accept, in percentage points. The drop is measured against the ranked baseline, across all steps. The limit is off by default, which leaves views unrestricted. [Results](examples/Irregular-ViewLimit.csv) for the 313-home irregular example:

| Setting | Homes below 2 h | Mean sunlight (h) | Open view (change, pp) |
| --- | ---: | ---: | ---: |
| Ranked baseline | 63 | 3.56 | 48.06% |
| Limit 0 | 35 | 3.68 | 48.61% (+0.55) |
| Limit 1 | 31 | 3.75 | 47.51% (-0.55) |
| No limit | 29 | 3.69 | 46.55% (-1.51) |

The search reuses valid grid positions and checks spacing. It preserves floors and units, rejects new failures and worsening of deficient windows, and requires nondecreasing mean sunlight. Views are remeasured and can decrease, but no further than the limit when it is on. Stage 11 retains the baseline ranking. Stages 12–15 show the preview. Check stage 14 and export `Daylight.csv` for both rows. **UNCHANGED** means no move was accepted in this bounded search. Check statutory daylight separately.


[**Try seven sites in your browser**](https://tjwnsdhfz.github.io/grasshopper-site-ranker/#courtyard/1/en) · Compare three recorded ranks per site without Rhino.

[**Orbit the 3D model**](https://tjwnsdhfz.github.io/grasshopper-site-ranker/massing.html) · Select either wing of the orange building. See why the irregular site's first-ranked layout exports as 11 solids for 9 buildings. [Python converter for this case](examples/rank_glb.py).

[![Courtyard and irregular site massing changes with the selected blue line in the Grasshopper ranking chart](assets/rank-switch.gif)](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/SiteRanker-demo.mp4)

[Watch all seven cases · 42 seconds](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/SiteRanker-demo.mp4). The animation pairs native Rhino viewport captures with the corresponding chart after each test click. Timing is set for comparison.

[**Try a design brief in your browser**](https://tjwnsdhfz.github.io/grasshopper-site-ranker/shortlist.html#en) · Which of 15 layouts meet a 270-home minimum and a 55% view threshold? Move both sliders and check the original rank.

[Would you trade 41 homes for a clearer view?](https://colab.research.google.com/github/tjwnsdhfz/grasshopper-site-ranker/blob/main/examples/compare.ipynb) Filter the top 15 irregular-site layouts by unit count and view score in Colab. [Share your choice](https://github.com/tjwnsdhfz/grasshopper-site-ranker/discussions/1).

[Why does the scheme with 39 more homes rank fifth?](https://tjwnsdhfz.github.io/grasshopper-site-ranker/passage.html#en) Compare two 12-building layouts, then reproduce the daylight and view tradeoffs in Grasshopper.

> **Irregular.gh uses internalized millimetre coordinates.** Open it in a millimetre Rhino document and check **12,408 m²** at stage 02. In other units use [rebuild_irregular.py](examples/rebuild_irregular.py) from the full checkout. The six built-in sites in SiteRanker.gh adapt to the Rhino model units.

## Try it without installing anything extra

Tested with **Rhino 8.30 for Windows**. The standalone definition uses built-in Grasshopper components, embedded C# and a Windows Forms chart. The canvas and chart have Korean labels with English stage names and port identifiers.

1. Open a Rhino model with known units. Open [SiteRanker.gh](SiteRanker.gh) in Grasshopper. Review the [embedded code](skills/grasshopper-site-ranker/scripts/src) before opening a downloaded definition. Respect local script security settings.
2. Zoom Extents in Rhino’s Perspective viewport. If needed, enable Grasshopper’s shaded preview and disable selected-only preview.
3. Click **1, 5, 12, 1** down the left of the ranking chart or click a line. The blue row drives the Rank slider, massing, façade samples and area audit. The preview changes without baking geometry.
4. Use Grasshopper’s **Named Views** to jump to a numbered stage. Toggle the graph at **11** off and on to reopen it. The graph displays up to 15 eligible layouts.

## Use your own site

At **01**, set the site menu to **07 직접 입력**. Right-click **Site** to reference one closed horizontal Rhino polyline. Supply coplanar closed **KeepOut** curves for land to leave clear. Supply **Context** Breps for obstructions. For a building you want to retain, include its footprint as a KeepOut too.

| Stage | What to control |
| --- | --- |
| 01–04 | Site, façade direction, grid spacing and shifts, setbacks, building types and unit widths |
| 05–06 | Building count, floors, gaps, BCR and FAR caps, seed and number of layouts |
| 07–09 | Latitude, true south, solar-time range, context, window height and view rays |
| 10–11 | Minimum supply, objective, weights, live comparison and ranking table |
| 12–14 | Floor plates, closed solids, unit samples, volume and area audit |
| 15–16 | Colours, floor lines, openings, context and placement guides |

Distances are in metres. Angles are counterclockwise from +X. If north is +Y, set true south to **−90°**. Confirm stage 01 shows the expected geometry and 02 the correct area. Set site-specific constraints before interpreting results. To tune several controls, pause the search at 05, edit, then turn it back on. A search is capped at 4,096 options. Empty results can reflect the grid or sampling budget.

## Use the Rhino scripts or the Codex skill

Extract [grasshopper-site-ranker.zip](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/grasshopper-site-ranker.zip) and keep the whole folder together. With Grasshopper open, run Rhino’s `_RunPythonScript` on **scripts/site_ranker.py** in IronPython 2.7.

- **My boundary** picks a live boundary, optional exclusions and surroundings. It builds the 16-stage definition in a new tab. Save the study separately and keep the referenced Rhino model with it.
- **Preview rank tour** cycles through alternatives via the chart callback, prints the IDs and counts, then restores the starting rank. Changing selection or closing the chart stops the tour.
- **Export selected rank** saves checked closed masses to a new 3DM, reopens it for validation and writes the ranking, unit CSV and selection metadata. Each export creates a new folder.

For Codex, place the extracted folder at `%USERPROFILE%\.codex\skills\grasshopper-site-ranker` and start a new session with access to Rhino. See [SKILL.md](skills/grasshopper-site-ranker/SKILL.md) for the Python API.

> Use $grasshopper-site-ranker on the selected site boundary. Set FAR to 220%, BCR to 35%, and a 7 m gap. Compare ranks 1, 5 and 12. Verify the geometry and export the selected option.

## What was checked

Six built-in synthetic sites cover a rectangle, trapezoid, L shape, courtyard, central passage and tall neighbours. A seventh [irregular example](examples/Irregular.gh) exercises direct input with a 12,408 m² site, a reserved rectangle and a context building. The same example is available as a [rebuild script](examples/rebuild_irregular.py) in the full checkout.

| Example | Generated | Eligible | Rank 1 | Rank 5 | Rank 12 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Courtyard | 1,024 | 46 | 379 units | 349 units | 352 units |
| Irregular | 768 | 30 | 313 units | 272 units | 294 units |

We exercised the chart’s mouse handler at rank-label coordinates and checked 28 states. All 21 transitions changed the viewport. Returning to rank 1 reproduced the original model and chart images for all seven cases. [Run data](examples/checks.csv) · [Irregular Top 15](examples/Irregular-Top15.csv) · [Method and limitations](skills/grasshopper-site-ranker/references/method.md)

**Scope** · Early-stage housing studies. The search samples layouts. Sun and view metrics use a single façade sample per unit and simplified obstruction geometry. The results do not certify building code, daylight, fire access or development yield. Existing baked geometry stays fixed. Always check stage 14 before export.

[MIT license](LICENSE) · [Model assumptions and scoring](skills/grasshopper-site-ranker/references/method.md)

If this helps your practice, a star helps others discover the project. Please include your Rhino build and a small synthetic example in issue reports. Keep private sites out of public reports.
