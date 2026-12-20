# Effect timing and persistence

Effect timing has its own documented time resolution (§9.3 rule 7). Two due times on the effects clock are the same
instant when they differ by at most `1e-15 × max(1, |t|)`, a few ulps of double rounding at any magnitude. It scales only
with the clock: it does not depend on an effect's Period or Duration, on elapsed time or on execution count, and live play
and `OfflineAdvance` use the same function. `PeriodDefinition.Period` is a `double`. Duration stays a float magnitude, widened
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
scheduled executions of the gap are returned as `MissedEvents.Executions`. The records that expire in the gap and
whose effect lists `ExpirationEffects` (§9.2) are returned as `MissedEvents.Expirations`: each `MissedExpiration`
has its `Owner`, the `Record` as saved, `At` (the tick time of the expiry after the capture) and `Effects`, the
listed names the game data has, in order. `knownEffect` is required: it is the game data's effect lookup, the one that
gives each record its effect. A name it does not have is left out, and a record whose names are all unknown is not listed.
The runtime performs none of them: Base Values, `ExecutionCount` and streams stay as saved, and no expiration
effect is applied. A title that wants their effect computes its own reward from the lists, or performs them after
the load: the executions first, then each expiration's `Effects` in order with `ApplyEffect` on the GC `Owner` names,
at the `Level` and with the `SetByCallerMagnitudes` of its `Record`, and with the instigator its record names when
that GC exists. The advance compares times as live play does: a time at
offset `t` into the gap is compared at the resolution above for a clock of `t` in a lone snapshot and `Time + t` in
a world save.

In live play an expiry applies its effect's `ExpirationEffects` (§9.2) after the expiry is complete: the execution due
at it has fired, the instance is gone with its tags and cues, and a `RunInSequence` successor has started. Each name is
resolved on the target with `ResolveEffect`, so the listed effects must be registered with `RegisterEffect`. Each is
applied with the instance's Level, SetByCaller magnitudes, instigator and `SourceAbility`. An area entry is centred on
the target's anchor; it is not made when the instance has no instigator or the target has no anchor. An instance
that an expiry applied and that expires at that same instant applies none of its own list. That mark is not saved: a
snapshot restores it as an ordinary instance. This runtime is the authority (§13.7) and makes these applications itself.
