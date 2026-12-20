# <a id="Jbltx_Ugas_Definitions"></a> Namespace Jbltx.Ugas.Definitions

### Classes

 [ActionSetDefinition](Jbltx.Ugas.Definitions.ActionSetDefinition.md)

A context-based group of input actions that are active together (SPEC §11.3): the tag-driven
contexts that switch input schemes (e.g. <code>OnFoot</code> vs <code>InVehicle</code>). A set is active
only while the owning GC's tags satisfy [RequiredTags](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_RequiredTags) (all present) and
[BlockedTags](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_BlockedTags) (none present) — the same rules that gate abilities. Higher
[Priority](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_Priority) wins when active sets share an action; an [Exclusive](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_Exclusive) set
suppresses other non-exclusive sets at or below its priority.

 [AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md)

A named set of related attributes, authored as a Unity asset (SPEC §6). Serialized to
<code>.asset</code> YAML; imported from a spec <code>attribute_set.yaml</code> by the editor importer.

 [CurveDefinition](Jbltx.Ugas.Definitions.CurveDefinition.md)

A named curve (SPEC §9.4.2, the <code>curve</code> entity): points in strictly ascending <code>In</code>, read by a
ScalableFloat magnitude whose <code>Curve</code> names it. Imported from a spec <code>curve</code> file by the editor
importer; registered on a controller as a data set with <code>UgasController.RegisterCurves</code>, which
refuses a curve that [Validate()](Jbltx.Ugas.Definitions.CurveDefinition.md#Jbltx_Ugas_Definitions_CurveDefinition_Validate) rejects and every curve of a repeated name.

 [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

A gameplay ability, authored as a Unity asset (SPEC §8). Serialized to <code>.asset</code> YAML;
imported from a spec <code>gameplay_ability.yaml</code> by the editor importer. Cost and cooldown
reference [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md) assets.

 [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)

Authoring config for a [UgasController](Jbltx.Ugas.Runtime.UgasController.md), as a Unity asset
(SPEC §4). Declares which attribute sets to register, abilities to grant, the tag registry to
use, and the starting owned tags. Imported from a spec <code>gameplay_controller.yaml</code> by the
editor importer (which also captures base values into [StartingAttributeValues](Jbltx.Ugas.Definitions.GameplayControllerConfig.md#Jbltx_Ugas_Definitions_GameplayControllerConfig_StartingAttributeValues)).

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

A gameplay effect, authored as a Unity asset (SPEC §9). Serialized to <code>.asset</code> YAML;
imported from a spec <code>gameplay_effect.yaml</code> by the editor importer. The runtime applies
it via [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md).

 [GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md)

A declared gameplay-tag vocabulary, authored as a Unity asset (SPEC §7). Serialized to
<code>.asset</code> YAML with a free inspector; imported from a spec <code>tag_registry.yaml</code> by the
editor <code>GameplayTagRegistryImporter</code>. Call [BuildRuntime()](Jbltx.Ugas.Definitions.GameplayTagRegistry.md#Jbltx_Ugas_Definitions_GameplayTagRegistry_BuildRuntime) to intern the tags
into a [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md) for fast handle-based queries at runtime.

 [InputActionDefinition](Jbltx.Ugas.Definitions.InputActionDefinition.md)

A named, semantic input intent (SPEC §11.2) — the logical "what" (e.g. <code>Fire</code>), decoupled
from any device's "how". The [Name](Jbltx.Ugas.Definitions.InputActionDefinition.md#Jbltx_Ugas_Definitions_InputActionDefinition_Name) is what an ability's InputID resolves to (exact
string match, §11.2), so gameplay binds to actions, never to hardware.

 [PerceptionDefinition](Jbltx.Ugas.Definitions.PerceptionDefinition.md)

Authored data for an observer's perception (SPEC §17.5): the sense volume (range + optional
field-of-view), the line-of-sight requirement, the filter of who is sensed, and the awareness
tags granted to the observer while it perceives a target. Composed as a §17.2 query by
[Perception](Jbltx.Ugas.Spatial.Perception.md). Awareness is always expressed as tags on the
observer — never hidden state (§17.5) — so gameplay reacts through the tag (e.g. a
<code>State.Perceiving</code> tag gates an aggro/chase ability).

 [RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md)

Authored data for a zone/region (SPEC §17.4): a standing volume that applies Gameplay Effects to
the GCs whose anchor is inside it and removes them on exit. On entry it applies each of its
[AppliedEffects](Jbltx.Ugas.Definitions.RegionDefinition.md#Jbltx_Ugas_Definitions_RegionDefinition_AppliedEffects) in listed order, then one runtime-generated Infinite effect granting
[GrantedTags](Jbltx.Ugas.Definitions.RegionDefinition.md#Jbltx_Ugas_Definitions_RegionDefinition_GrantedTags) (§9.7). A region MUST declare at least one of the two
([IsValid](Jbltx.Ugas.Definitions.RegionDefinition.md#Jbltx_Ugas_Definitions_RegionDefinition_IsValid)). The world placement (origin) is supplied at runtime by
[SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md).

### Structs

 [AbilityTagSet](Jbltx.Ugas.Definitions.AbilityTagSet.md)

Tag sets governing an ability's activation, blocking, and cancellation (SPEC §8).

 [AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)

A single ability-task entry (SPEC §10).

 [AreaDefinition](Jbltx.Ugas.Definitions.AreaDefinition.md)

Area-of-effect application for an effect (SPEC §17.3): when [Enabled](Jbltx.Ugas.Definitions.AreaDefinition.md#Jbltx_Ugas_Definitions_AreaDefinition_Enabled), the effect is
applied to every spatial anchor matching the filter within the shape, resolved by a single §17.2
query at application time (a snapshot). Authored alongside the effect; consumed by
[ApplyAreaEffect(GameplayEffectDefinition, Vector3, ISpatialQueryProvider, int)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_ApplyAreaEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_UnityEngine_Vector3_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_).

 [AttributeBound](Jbltx.Ugas.Definitions.AttributeBound.md)

A clamp bound: either a literal value or a reference to another attribute by name.

 [AttributeDefinition](Jbltx.Ugas.Definitions.AttributeDefinition.md)

An attribute declaration (SPEC §5). Serialized inline inside an attribute set asset.

 [CurvePoint](Jbltx.Ugas.Definitions.CurvePoint.md)

One point of a [CurveDefinition](Jbltx.Ugas.Definitions.CurveDefinition.md): the curve's output [Out](Jbltx.Ugas.Definitions.CurvePoint.md#Jbltx_Ugas_Definitions_CurvePoint_Out) at input [In](Jbltx.Ugas.Definitions.CurvePoint.md#Jbltx_Ugas_Definitions_CurvePoint_In).

 [EffectAbilityGrant](Jbltx.Ugas.Definitions.EffectAbilityGrant.md)

One entry of an effect's <code>GrantedAbilities</code> (§9.8, written like a controller grant, §4.6).

 [GameplayTagRegistry.Entry](Jbltx.Ugas.Definitions.GameplayTagRegistry.Entry.md)

 [GrantedAbilityConfig](Jbltx.Ugas.Definitions.GrantedAbilityConfig.md)

An ability granted to a controller at startup.

 [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

How a single numeric magnitude (a duration or a modifier amount) is resolved (SPEC §9).

 [ModifierDefinition](Jbltx.Ugas.Definitions.ModifierDefinition.md)

A single attribute modifier within an effect (SPEC §9).

 [PeriodDefinition](Jbltx.Ugas.Definitions.PeriodDefinition.md)

Periodic execution settings for a durational effect (SPEC §9).

 [GameplayControllerConfig.StartingAttribute](Jbltx.Ugas.Definitions.GameplayControllerConfig.StartingAttribute.md)

 [StartupEffectConfig](Jbltx.Ugas.Definitions.StartupEffectConfig.md)

An effect applied to a controller when it initialises (SPEC §4.3 step 6, the controller's
<code>StartupEffects</code>). [Effect](Jbltx.Ugas.Definitions.StartupEffectConfig.md#Jbltx_Ugas_Definitions_StartupEffectConfig_Effect) is the asset reference; when it is empty the effect is
resolved by [EffectClass](Jbltx.Ugas.Definitions.StartupEffectConfig.md#Jbltx_Ugas_Definitions_StartupEffectConfig_EffectClass) through <code>UgasController.RegisterEffect</code>.

 [TaskParam](Jbltx.Ugas.Definitions.TaskParam.md)

A serialized key/value parameter for an ability task.

### Enums

 [AreaShape](Jbltx.Ugas.Definitions.AreaShape.md)

The query shape used to resolve an area effect's target set (SPEC §17.2/§17.3).

 [AttributeCategory](Jbltx.Ugas.Definitions.AttributeCategory.md)

Attribute category (SPEC §5).

 [AttributeReplication](Jbltx.Ugas.Definitions.AttributeReplication.md)

How an attribute replicates across the network (SPEC §5).

 [ControllerReplication](Jbltx.Ugas.Definitions.ControllerReplication.md)

GC replication strategy (SPEC §4).

 [DurationPolicy](Jbltx.Ugas.Definitions.DurationPolicy.md)

How long a gameplay effect lasts (SPEC §9).

 [ExecutionPolicy](Jbltx.Ugas.Definitions.ExecutionPolicy.md)

How concurrent applications of the same effect combine (SPEC §9).

 [InputTriggerBehavior](Jbltx.Ugas.Definitions.InputTriggerBehavior.md)

When an action fires from its underlying input (SPEC §11.2).

 [InputValueType](Jbltx.Ugas.Definitions.InputValueType.md)

The value an input action carries (SPEC §11.2).

 [MagnitudeSource](Jbltx.Ugas.Definitions.MagnitudeSource.md)

Which gameplay controller a backing attribute is read from (SPEC §9).

 [MagnitudeType](Jbltx.Ugas.Definitions.MagnitudeType.md)

How a modifier/duration magnitude is computed (SPEC §9).

 [OverflowPolicy](Jbltx.Ugas.Definitions.OverflowPolicy.md)

What an application at an effect's MaxInstances does (SPEC §9.6).

 [RegionShape](Jbltx.Ugas.Definitions.RegionShape.md)

The volume shape of a region (SPEC §17.4).
