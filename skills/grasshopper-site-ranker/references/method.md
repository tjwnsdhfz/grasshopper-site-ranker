# How the site ranker works

[한국어](method.ko.md)

Use this Grasshopper definition to compare early housing layouts on one site at a time. Its limits are design inputs. The output supports a massing study only. It does not certify code compliance, continuous sunlight, daylight quality or development yield.

## Inputs and defaults

Use a Rhino model with known units. Geometry stays in document units. Distance controls and internal layout coordinates use metres, areas use m², and angles use degrees counterclockwise from world +X.

| Stage | Initial setting |
| --- | --- |
| 01–02 Site | Example 04, courtyard. Grid angle 0°. |
| 03 Grid | 6 m pitch, X and Y shifts 0. Each shift is a fraction of one pitch. |
| 04 Footprints | All three types and 2, 3 or 4 units per floor. Outer setback 3 m, depth 10.8 m, bay 8.6 m. |
| 05 Search | On. Up to 12 buildings, 3–14 floors, 6 m gap, FAR 250%, BCR 38%, seed 42, up to 1,024 layouts. |
| 07 Sky | Latitude +35.85° (north positive), December solstice, solar time 08:00–16:00, true south 0°, view distance 55 m, half-angle 45°. |
| 08 Samples | Storey 3.6 m, sample 1.5 m above each floor, context included, sunlight target 2 h. |
| 10–11 Selection | Minimum supply 75%, weighted units/sun/view 50/30/20, rank 1. |

For your own geometry select **07** in stage **01**. Connect exactly one simple, closed horizontal polyline to `Site`. Add optional `KeepOut` polylines at the same elevation. Use 3–1,000 segments per ring, no self-intersections and at most 1 mm of Z deviation from the site start point.

Connect nearby Breps to `Context`. Each valid obstruction becomes a box aligned to the grid, from the site plane to its highest point. To retain a building, also supply its footprint to `KeepOut`. Only the latter reserves land. The grid origin is the outer polygon's area centroid. All windows face local +X. If world +Y is north, set true south to −90°. To face south as well, set the grid angle to −90°.

## From grid to alternatives

1. Stage 03 centres the grid in the local bounding rectangle. Above 3,500 points it takes 3,500 draws with fixed seed 488 and discards repeated indices. Stage 05 has a separate seed.
2. Stage 04 tests every enabled type and unit count at each sampled centre. Each rectangular piece must fit the outer setback and stay clear of all exclusions, even at tangency. The outer setback adds no margin around exclusions. Draw wider exclusions as needed.
3. Stage 05 randomly draws target counts, footprints and floors. It checks the shortest plan distance between pieces of different buildings, floor limits and both density caps. It deduplicates by footprint placement and floor count regardless of insertion order. Work limits and repeated draws can end the search below the requested 64–4,096 alternatives. The result is a sample without a guarantee of optimality.
4. Stage 06 sums piece area for footprint, area × floors for gross floor area (GFA), and bays × floors for units. FAR and BCR equal 100 times GFA and footprint respectively divided by **the full outer area**, including exclusions. The default 155 × 126 m site therefore uses 19,530 m². Core, parking, basement and regulatory adjustments are outside this estimate.

### Builder data format

Each slot or layout is one string. Separate pieces with a semicolon. Each piece uses `building,type,x,y,w,d,n,f` with a decimal point. The local lower corner is `x,y`, `w,d` run along local X and Y, and `n,f` count units per storey in this piece and storeys. A slot has building and floor values of 1.

For a building of `N` units per floor, let `a = depth / 10.8` and `b = bay / 8.6`.

| Type | Footprint in metres |
| --- | --- |
| 1 Slab | `depth × (N × bay)` |
| 2 L-shaped | `16.2a × 7.6b` plus `10.5a × 8.1b(N−1)`. Two adjoining pieces share one building ID and split the units 1 and N−1. |
| 4 Tower | Square with side `√(94Nab)` |

## Sun, view and ranking

Stages 07–09 place one sample at the midpoint of each bay on each piece's +X face per floor. Other pieces, including the other wing of the same building, can obstruct it. The stage 08 context switch affects both tests. Stage 15 only controls visibility.

- **Sun** uses declinations −23.44°, 0° or +23.44° for December solstice, equinox or June solstice. Relative south equals true south minus grid angle. At each half-hour midpoint, an above-horizon, front-facing ray clear of all boxes adds 0.5 h. The default 16 samples run from 08:15 to 15:45 solar time. Hours accumulate across interruptions. Weather, terrain and civil-time corrections are omitted.
- **View** counts clear horizontal rays among seven equally spaced directions spanning both limits of the cone. At the default setting they run from −45° to +45° in 15° steps. This measures openness within range. It does not assess scenery or privacy.
- **Ranking** first requires at least `ceil(maxUnits × minimumSupply / 100)` units. Across the complete run let `u = Units / maxUnits`, `s = Mean_h / max(maxMean_h, 1e-9)` and `v = View_pct / 100`. The weighted score is `100 × (wu·u + ws·s + wv·v) / (wu + ws + wv)`. Use a positive total weight. In single-metric modes the scores are `Units + 0.1s`, or any of `Mean_h`, `View_pct`, `Lit_pct` plus `1e-9u`. Higher scores rank first. Changing the sunlight target affects attainment and colour bands. The weighted score uses mean hours.

## Read and check results

Stage 11 returns up to 15 eligible rows. Click a rank or line to update the Rank slider and selected model. `Rank` and `Id` start at 1. `Choice` is the zero-based index in the original layout list. Save settings and seed with results. IDs and score normalization are specific to a run.

**Top15** gives one row per ranked layout.

```csv
Rank,Id,Units,Buildings,Floors,GFA_m2,FAR_pct,BCR_pct,Mean_h,Lit_pct,Below,View_pct
```

`Buildings` counts distinct IDs and `Floors` is the highest floor count. `Mean_h` averages unit hours. `Below` counts units strictly below target. `Lit_pct` is the percentage meeting or exceeding it. `View_pct` equals 100 × mean open rays / 7.

**UnitCSV** in stage 13 gives one row per selected unit.

```csv
CaseId,Building,Piece,Type,Floor,Bay,X_m,Y_m,Z_m,Sun_h,OpenRays
```

Join `CaseId` to `Id`. Piece, floor and bay numbers start at 1. XYZ are world coordinates in metres. `Sun_h` is cumulative sunlight and `OpenRays` ranges from 0 to 7. Copy the text outputs or use a panel's Stream Contents to save them.

Before baking stage 12 `Mass`, check stage 14 `Pass`. It requires valid closed solids, one building ID per piece, one sample per unit and absolute GFA error below `max(0.01 m², GFA × 10⁻⁶)` using total volume divided by storey height. Baked objects persist when the selection changes.

## Troubleshooting

- **No candidates** — Enable the grid and valid centres in stage 16. Check scale, type and unit selections, pitch, shifts, angle and setbacks. A valid centre may support many footprints.
- **No layouts or ranks** — Turn on stage 05, check minimum versus maximum floors and caps, keep sample height below storey height and check weights. Reduce the search budget while tuning.
- **Chart closed or unresponsive** — Toggle the stage 11 graph off and on. The Windows Forms chart needs one Rank number slider connected directly to its first input. Use the slider independently when the chart is hidden.
