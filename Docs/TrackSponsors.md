# Track sponsorship without interrupting play

**Recommendation** — Sell one cup sponsorship with a guaranteed fee and a limited number of art placements. Pair it with optional cosmetic sales. Keep the next race one tap away. Start with fictional house art in a cleared original course. There are no live campaigns, ad SDKs, tracking calls or interstitials in this implementation.

## Compare the same audience

Open the [interactive calculator](SponsorCalculator.html) in a browser. Use publisher revenue in US dollars per thousand paid impressions (eCPM), after network deductions. A displayed sign, a passing kart and a billable view are different things.

[Appodeal's 2025 report, pp. 8–11](https://appodeal.com/wp-content/uploads/2025/03/Appodeal-The-Latest-eCPM-Report-2025.pdf#page=8) covers October–December 2024. Its North American iOS interstitial chart is roughly $10 per thousand. This is a historical cross-app comparison. Actual rates depend on country, audience, inventory, season and network. [Anzu's Race Max Pro case study](https://www.anzu.io/case-studies/driving-success-with-immersive-ads-in-race-max-pro) documents trackside and building placements in a mobile racer. It does not establish a transferable payout for this project. Obtain publisher quotes and sample reports before budgeting.

Illustration for 100,000 eligible completed races, assuming stable race volume. Use $10 interstitial eCPM, 90% payable shows and a counter that persists across sessions. For trackside, assume four distinct chances per race across all laps, 60% fill, 50% of filled views qualifying for payment, and a hypothetical $2 net eCPM. All inputs are adjustable. No player data or campaign revenue exists yet.

| Format | Paid impressions | Modeled proceeds | Trackside eCPM needed to match |
|---|---:|---:|---:|
| Four in-world opportunities per race | 120,000 | $240 | — |
| Interstitial every three races | ~30,000 | ~$300 | $2.50 |
| Interstitial every two races | 45,000 | $450 | $3.75 |

At $1 or $4 for trackside the same placements produce $120 or $480. At $2, the shortfall is $60 or $210. A **net fixed fee above $450** for the same volume beats both modeled interstitial options. Treat an exclusive deal as a replacement for sold inventory. Do not add unsold inventory revenue twice. Include art, sales, moderation and serving costs when negotiating. With interstitials lasting 10–30 seconds, every 2–3 races adds 3.3–15 seconds per race on average before skips or unfilled requests. If ads reduce repeat races, rerun the model using actual completions for each format.

## A visual placement plan

| Setting | Hero placement | Secondary placement |
|---|---|---|
| Coast | A long illustrated hangar mural facing the approach to the straight | A fabric banner towed parallel to the shore during the pre-race flyover |
| Mill | Sponsor painted across the stationary water tower, lit by the mill | A stitched canvas across the upper timber bridge |
| Wetlands | Enamel tank lettering on the outside of a slow bend | A luminous but static plant sign above a service tunnel |
| Reef | Mosaic on the side of a transit pavilion | A glass-bottom observation bridge fascia, above the clear driving corridor |

Design original landmarks for public use. Leave the steering line, ramps, pickup paths and horizon readable. Never imitate boost arrows, hazard warnings or touch targets. Use one brief sponsor name, a clear ad disclosure, custom materials and a consistent silhouette. Put extended sponsor details and reporting in a separate accessible panel. Avoid clickable driving surfaces, flashing content, mandatory waits and performance bonuses for watching ads. A direct deal could include a free optional cosmetic paint scheme and a skippable event introduction. If no sponsor is booked, retain the original scenery.

## Implementation and validation

1. **Implemented, dormant.** In Unity create a Racing / Local track signage asset in Assets/Game/Resources/TrackSigns named for the course TrackId from CupProgression.cs. Include only approved local static meshes with a single material, UVs and disclosure baked into the artwork. Each placement sets a route waypoint, local offset in metres, yaw and positive scale. Set scale to 1 for metre-authored geometry. A side panel needs its inner edge at least 1 m beyond the course half-width. An overhead panel needs 7 m clearance. Use existing architecture as support. The loader mounts at most four during Race for Fun and Cup, with no collider. Time Trial is clean. Removing the asset disables the placement. No paid artwork is bundled.
2. **Before a pilot.** The local clearance check does not prove visibility, adjacent-lane clearance or suitability around a bend. Test four placements in both camera directions, all lap counts, CPU clusters, shield, weather and stage lighting. Inspect a 60 fps recording frame by frame. A moving flyover requires its own later animation pass.
3. **Qualification.** The [IAB/MRC in-game measurement guide, §3.2](https://www.iab.com/wp-content/uploads/2022/08/In-Game-Advertising-Measurment-Guidelines_08.31.2022.pdf#page=16) includes at least 50% visible pixels for one continuous second for display, a 1.5% screen coverage minimum, plus angle and occlusion rules. Verify implementation and payment definitions with the buyer. At 75 mph a kart travels roughly 34 m in one second. Use long sightlines and slower approaches. Do not assume every lap counts. Exclude covered views, pauses, flash blackouts, background time and duplicates. No billing meter has been implemented.
4. **Audience and review.** Determine the intended and actual audience before monetization. Animated characters and subject matter can affect child-directed classification under the [FTC COPPA guidance](https://www.ftc.gov/business-guidance/resources/complying-coppa-frequently-asked-questions). Assess data practices and consent with counsel. [Apple guidelines 1.3, 2.5.18 and 5.1](https://developer.apple.com/app-store/review/guidelines/) restrict advertising for kids, require appropriate ads and a way to report inappropriate ads. Contextual and direct deals still need review. Before enabling ads, implement in-app reporting, creative approval, age/territory controls, removal and fallback policies. Default to no paid ads if audience or policy fit is unresolved.
5. **Evaluate.** Compare no ads and static art first. Use revenue per eligible player over 30 days, next-race starts, day 1/7 retention, crashes, frame time and complaints. Test the forced format in the calculator first. Offer paid cosmetic packs or a supporter edition through the appropriate store channel if artwork cannot meet the revenue target without harming racing.
