# <a id="Jbltx_Ugas_Persistence"></a> Namespace Jbltx.Ugas.Persistence

### Classes

 [GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md)

A snapshot of a controller's persistable state (SPEC §14.2): attribute base values, active
(non-Instant) effects, and directly-granted abilities. Current values and owned tags are
<i>derived</i> — recomputed on restore from the base values + re-applied effects — and are never
the authoritative snapshot state (§14.2).

 [MissedEvents](Jbltx.Ugas.Persistence.MissedEvents.md)

What an offline advance lists and does not perform (SPEC §14.5 <code>MissedEvents</code>).

 [MissedExecutions](Jbltx.Ugas.Persistence.MissedExecutions.md)

The scheduled executions of one instance that an offline advance lists and does not perform (SPEC §14.5
<code>MissedExecutions</code>).

 [MissedExpiration](Jbltx.Ugas.Persistence.MissedExpiration.md)

An instance that expired in the gap of an offline advance and whose effect lists <code>ExpirationEffects</code> (SPEC §9.2,
§14.5 <code>MissedExpiration</code>): the applications its expiry would have made, listed and not made.

 [OfflineAdvance](Jbltx.Ugas.Persistence.OfflineAdvance.md)

Offline duration advancement (SPEC §14.5): advances a saved document by the time that passed between the save and
the load, before the load. The advanced document is what a capture would write of a world loaded from the document
and run for <code>elapsed</code> with no call from the host, except that no periodic execution is performed: each is
listed instead, and no expiration effect (§9.2) is applied: each is listed too. Base Values, <code>ExecutionCount</code> and every <code>Stream</code> stay as saved, and no event is emitted.

 [SavedInstance](Jbltx.Ugas.Persistence.SavedInstance.md)

One GC of a [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md) (SPEC §14.6 <code>SavedInstance</code>).

 [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)

The state of every GC of a world and what they share (SPEC §14.6): the world's clock, and every instance in
creation order with its anchor and its snapshot. A world save holds no stream of its own: every stream is in the
snapshot of the GC that holds it (§14.3.6).

### Structs

 [AbilityGrant](Jbltx.Ugas.Persistence.AbilityGrant.md)

A granted ability not sourced from an active effect (§14.2).

 [ActiveEffectRecord](Jbltx.Ugas.Persistence.ActiveEffectRecord.md)

A non-Instant active effect's resumable state (SPEC §14.3). Instant effects leave no active
state — they are captured implicitly through the attribute base values.

 [AttributeState](Jbltx.Ugas.Persistence.AttributeState.md)

A restored attribute's authoritative base value (§14.2).

 [ExecutionPolicyState](Jbltx.Ugas.Persistence.ExecutionPolicyState.md)

A RunInSequence record's place in its queue (SPEC §14.3.4).

 [RegionMembership](Jbltx.Ugas.Persistence.RegionMembership.md)

A region the controller is a member of, and the instances it applied to it (SPEC §14.2 <code>RegionMembership</code>).
