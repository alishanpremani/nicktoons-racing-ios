# Reptar Raceway pickup visuals from local PS1 recording

Source: `Docs/youtube vids/videoplayback.mp4`, Reptar Raceway from about 03:03 to 05:00. The 502×360 video is reference only and is excluded from Git. Times below are absolute video times; race timer values are included when readable. The Mac screen recording contains an ad outside the race and was not used for these observations.

## Gift boxes

- At **03:10–03:13** (race timer about 00:02–00:05), **three boxes form one lateral row across the sandy road**, roughly left, center, and right. This is a group that lets the racer choose a lane, not a single isolated box. Their visible widths appear similar, with clear gaps between them.
- At **03:32** (race timer about 00:23), another **three-box lateral row** appears on the grassy/amusement approach. The same bright yellow/orange box form is visible.
- A box appears as a **small floating cube or square-faced package**, with a saturated golden yellow face, orange/red edge or side, and irregular dark reddish markings. The top can look dark at a distance. It is not a plain solid pink or cyan cube. The source resolution is too low to recover the exact printed symbol or texture pattern confidently. A clean redraw should preserve the yellow/orange/red contrast, square face, and animated glow/rotation without claiming pixel-for-pixel accuracy.
- At **03:13** (race timer about 00:05), a collected box flashes in a bright gold starburst and disappears. This supports a short pickup burst animation. The video does not establish its respawn interval.
- The video does not prove whether all three boxes in a row grant identical odds, whether another racer can consume multiple boxes in one row, or whether the row respawns as a unit.

## Blue speed pickups and red pickups

- At **03:24–03:27** (race timer about 00:15–00:18), several blue pickups form a **longitudinal line through the dark green tunnel**. Close at 03:26, each reads as a bright **cyan/blue diamond or faceted lozenge** with a white center highlight and small **yellow spark or arc strokes** around it. The silhouette and sparkle matter more than literal PS1 pixels. The current plain blue spheres do not match.
- The manual states that blue speed pickups award one boost unit and red pickups award five. A clearly isolated red pickup is **not resolved in these inspected frames**, so the red version's exact silhouette/effect remains uncertain. A high resolution prototype can use the same faceted shape with a red core until a red frame is located.
- These world pickups are separate from the PS1 HUD's segmented blue semicircle around the placing number and the lower-left held-item icon. Do not use the HUD icon as the world pickup mesh.

## Track boost arrows versus barrier chevrons

- Repeating **blue barriers with yellow chevrons** are clear along the coastal edge at **03:03–03:13** and around amusement turns at **03:33–03:41**. They are roadside direction markers.
- The manual separately describes colored arrows on the **road** that automatically boost speed. This inspected race excerpt does **not** provide a clear close frame of a road boost arrow or a reliable color-to-strength mapping. Do not treat the barrier chevrons as a boost pad reference.

## Build target for the next iPhone test

1. Place item boxes in several lateral rows of three, with gaps and one pickup per racer per row pass. Keep each box's collider and respawn independent unless gameplay evidence supports group respawn.
2. Draw a crisp, newly made yellow/orange package face with red/dark markings, glow or rotation, and a gold pickup burst. Keep a source note that exact print is unresolved.
3. Replace blue sphere tokens with faceted cyan diamonds, white highlights, and small yellow spark strokes; use a distinct red variant provisionally.
4. Keep road boost arrows and roadside blue/yellow chevrons visually and mechanically distinct.

**App Store counterpart note:** use an original package symbol, colors, pickup silhouette, particle effects, and HUD icon system. The row layout, collision, respawn, and boost reserve logic can be reused after an original art pass.
