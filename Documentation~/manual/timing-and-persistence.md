# Effect timing and persistence

Effect timing has its own documented time resolution (§9.3 rule 7). Two due times of an effect instance are the same instant
when they differ by at most `1e-9 × Period` (or `1e-9 × Duration` for a non-periodic effect) plus
`1e-15 × max(1, |t|)` on the effects clock (a few ulps, for double rounding of absolute times). It is fixed per instance, well under the spec's
ceiling of `1e-6` of the shortest Period or Duration, and does not depend on elapsed time or
execution count. `PeriodDefinition.Period` is a `double`. Duration stays a float magnitude, widened
through its decimal (`0.1f` becomes exactly `0.1`), and tick deltas widen the same way. That is exact
for authored decimals of up to about 7 significant digits (`0.3`, `2.5`, `18.25`), not beyond. A
Duration authored with more digits, or computed at runtime from a level or a curve, is whatever the
float holds.

`CaptureSnapshot` closes the current instant first, so it can fire pending executions, expiries and
their events before the state is written. A snapshot serializes only `RemainingDuration`,
`PeriodElapsed` and `ExecutionCount` (§14.3.1), and a restore rebuilds each effect's schedule on
the restoring controller's clock from those fields. Only an effect's expiry that coincides with one of its
own executions is guaranteed to stay coincident after a restore: capture writes it as
`RemainingDuration = (Period − PeriodElapsed) + n × Period` and never adjusts `PeriodElapsed`
(§14.3.3); other coincidences, across effects,
may separate or change order by up to the instant tolerance.

`OfflineAdvance.Advance` advances a saved snapshot, or a world save as one document, by the time that passed
offline, before the load (§14.5). Records expire and waiting records start as they would have live, and the
scheduled executions of the gap are returned as `MissedExecutions`. The runtime performs none of them: Base
Values, `ExecutionCount` and streams stay as saved. A title that wants their effect computes its own reward from
the list, or performs the executions after the load. The advance compares times at the resolution above, on a
clock of `elapsed` for a lone snapshot and `Time + elapsed` for a world save. For a running record the
non-periodic scale is its `RemainingDuration` at the advance, not its full Duration.
