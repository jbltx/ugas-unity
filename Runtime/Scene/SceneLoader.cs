using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Jbltx.Ugas.Input;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Spatial;
using UnityEngine;

namespace Jbltx.Ugas.Scene
{
    /// <summary>
    /// A loaded scene instance (SPEC §18): the controllers, regions, and spawn points a
    /// <see cref="SceneLoader"/> produced, with lookups by instance id / spawn-point name and an
    /// <see cref="Unload"/> that reverses the load.
    /// </summary>
    public sealed class LoadedScene
    {
        private readonly UgasSpatialWorld _world;
        private readonly List<UgasController> _spawned = new List<UgasController>();
        private readonly Dictionary<string, UgasController> _instances = new Dictionary<string, UgasController>();
        private readonly List<SpatialRegion> _regions = new List<SpatialRegion>();
        private readonly Dictionary<string, SceneSpawnPoint> _spawnPoints = new Dictionary<string, SceneSpawnPoint>();
        private readonly Dictionary<int, UgasController> _players = new Dictionary<int, UgasController>();
        private readonly UgasLocalPlayers _localPlayers;

        public LoadedScene(UgasSpatialWorld world) : this(world, null) { }

        /// <summary>A scene whose <see cref="Unload"/> releases, in <paramref name="localPlayers"/>, every
        /// player controlling one of its instances, whether the scene or title code assigned it (§11.9).</summary>
        public LoadedScene(UgasSpatialWorld world, UgasLocalPlayers localPlayers)
        {
            _world = world;
            _localPlayers = localPlayers;
        }

        /// <summary>The instance the scene placed for local player <paramref name="playerIndex"/> (§18.2), or null.</summary>
        public UgasController PlacedFor(int playerIndex)
            => _players.TryGetValue(playerIndex, out var gc) ? gc : null;

        /// <summary>Every spawned instance, in placement order.</summary>
        public IReadOnlyList<UgasController> Instances => _spawned;

        /// <summary>The regions this scene added to the world.</summary>
        public IReadOnlyList<SpatialRegion> Regions => _regions;

        /// <summary>The instance placed under <paramref name="instanceId"/>, or null.</summary>
        public UgasController Instance(string instanceId)
            => instanceId != null && _instances.TryGetValue(instanceId, out var gc) ? gc : null;

        /// <summary>The spawn point named <paramref name="name"/>, or null.</summary>
        public SceneSpawnPoint SpawnPoint(string name)
            => name != null && _spawnPoints.TryGetValue(name, out var sp) ? sp : null;

        internal void AddInstance(string id, UgasController gc)
        {
            _spawned.Add(gc);
            if (!string.IsNullOrEmpty(id)) _instances[id] = gc;
        }

        // Staged only: control is handed over by ApplyPlayers once the whole scene has loaded, so a load that
        // fails part-way changes no player's mapping and emits no ControlChanged.
        internal void AddPlayer(int playerIndex, UgasController gc) => _players[playerIndex] = gc;

        // The load's commit step: every mapping is applied, then every ControlChanged raised. A throwing
        // handler is a listener error, not a load failure: it is logged and the scene stays loaded.
        internal void ApplyPlayers()
        {
            if (_localPlayers == null || _players.Count == 0) return;
            try { _localPlayers.SetControlledAll(_players); }
            catch (System.Exception e) { Debug.LogException(e); }
        }

        internal void AddRegion(SpatialRegion region) => _regions.Add(region);

        internal void AddSpawnPoint(SceneSpawnPoint spawnPoint)
        {
            if (spawnPoint != null && !string.IsNullOrEmpty(spawnPoint.Name)) _spawnPoints[spawnPoint.Name] = spawnPoint;
        }

        /// <summary>
        /// Unloads the scene (SPEC §18.3): despawns instances (unregistering them from the world) and
        /// drops the scene's regions. Capture per-instance state via §14 before unloading if it must resume.
        /// </summary>
        public void Unload()
        {
            // Every step runs even when one throws (a GC's removal listener, a region's Release): every
            // instance, every region, the player releases, the reservations and the bookkeeping are all
            // drained, then the first exception is rethrown.
            ExceptionDispatchInfo first = null;
            for (int i = 0; i < _spawned.Count; i++)
            {
                var gc = _spawned[i];
                if (gc is null) continue;
                // Release before the Unity-null check: a GC destroyed outside Unload still holds its
                // player mapping (matched by reference), and its player must see ControlChanged (§11.9).
                // A throwing ControlChanged handler is logged, so it cannot leave the scene half-unloaded.
                try { _localPlayers?.Release(gc); } // a despawned GC is controlled by nobody (§11.9)
                catch (System.Exception e) { Debug.LogException(e); }
                try
                {
                    _world.Unregister(gc);
                    if (gc == null) continue; // already destroyed
                    // DestroyImmediate off the play loop (EditMode tests / editor tooling); Destroy at runtime.
                    // Object.Destroy is deferred and throws in edit mode, so a scene couldn't be torn down there.
                    if (Application.isPlaying) Object.Destroy(gc.gameObject);
                    else Object.DestroyImmediate(gc.gameObject);
                }
                catch (System.Exception e) { first ??= ExceptionDispatchInfo.Capture(e); }
            }
            for (int i = 0; i < _regions.Count; i++)
            {
                try { _world.RemoveRegion(_regions[i]); }
                catch (System.Exception e) { first ??= ExceptionDispatchInfo.Capture(e); }
            }
            _spawned.Clear();
            _instances.Clear();
            _regions.Clear();
            _spawnPoints.Clear();
            try { SceneLoader.ReleasePlayerIndices(_world, this); }
            catch (System.Exception e) { first ??= ExceptionDispatchInfo.Capture(e); }
            _players.Clear();
            first?.Throw();
        }
    }

    /// <summary>
    /// Instantiates a <see cref="SceneDefinition"/> into a <see cref="UgasSpatialWorld"/> (SPEC §18.3):
    /// regions first, then placements in declaration order (each applying startup state in the §18.2
    /// order — attribute overrides → tags → effects — and registering spatially), then spawn points.
    /// </summary>
    public static class SceneLoader
    {
        /// <summary>Loads <paramref name="scene"/> without assigning local players; see the overload.</summary>
        public static LoadedScene Load(SceneDefinition scene, UgasSpatialWorld world) => Load(scene, world, null);

        /// <summary>
        /// Loads <paramref name="scene"/> into <paramref name="world"/>. Each enabled placement with a
        /// <c>PlayerIndex</c> becomes the GC that local player controls in <paramref name="players"/> (§11.9,
        /// §18.2); placements without one are controlled by nobody and receive no input.
        /// </summary>
        /// <exception cref="UgasException">The scene is invalid (§18.2): two enabled placements name the same
        /// <c>PlayerIndex</c>, or an override names an unregistered Attribute. The error is logged and nothing
        /// of the scene is left behind.</exception>
        /// <remarks>Control is handed over last, once every placement has loaded: that is the commit step. A
        /// <see cref="UgasLocalPlayers.ControlChanged"/> handler that throws does not fail the load: every
        /// mapping is applied, every handler still runs, the exception is logged, and the scene is returned
        /// loaded (its instances registered and its <c>PlayerIndex</c> values held until <see cref="LoadedScene.Unload"/>).</remarks>
        public static LoadedScene Load(SceneDefinition scene, UgasSpatialWorld world, UgasLocalPlayers players)
        {
            var loaded = new LoadedScene(world, players);
            if (scene == null || world == null) return loaded;

            // §18.2 Player control: two enabled placements naming one PlayerIndex is an authoring error. Checked
            // before anything is created, so an invalid scene leaves nothing behind.
            ValidatePlayerIndices(scene);
            // §18.2: PlayerIndex is unique within one loaded world, so a scene may not claim an index another
            // scene loaded into this world still holds. Reserved before anything is created; released by Unload.
            ReservePlayerIndices(scene, world, loaded);

            // 1. Regions first — a zone is ready before an instance spawns into it (§18.3).
            var regions = scene.Regions;
            for (int i = 0; i < regions.Count; i++)
            {
                var rp = regions[i];
                if (rp == null || rp.Region == null) continue;
                SpatialRegion region;
                try
                {
                    region = world.AddRegion(rp.Region, rp.Origin);
                }
                catch (UgasException e)
                {
                    // §17.4: a region declaring neither AppliedEffects nor GrantedTags makes the scene invalid.
                    Debug.LogError($"UGAS: scene '{scene.name}' is invalid: {e.Message}");
                    loaded.Unload();
                    throw;
                }
                loaded.AddRegion(region);
            }

            // 2. Placements in declaration order (§18.3).
            var placements = scene.Placements;
            for (int i = 0; i < placements.Count; i++)
            {
                var p = placements[i];
                if (p == null || !p.Enabled || p.Controller == null) continue;

                var go = new GameObject(string.IsNullOrEmpty(p.InstanceId) ? p.Controller.name : p.InstanceId);
                go.transform.SetPositionAndRotation(p.Position, Quaternion.Euler(p.EulerRotation));
                var gc = go.AddComponent<UgasController>();
                // §18.2 Team: the placement's team, when present, in place of the configuration's (§17.2).
                // Startup state order (§18.2 rule 3): attribute overrides become Base Values inside the §4.3
                // sequence, before the configuration's OwnedTags and startup effects; tags and effects follow.
                var overrides = new List<KeyValuePair<string, float>>(p.AttributeOverrides.Count);
                foreach (var o in p.AttributeOverrides)
                    if (o != null) overrides.Add(new KeyValuePair<string, float>(o.Attribute, o.BaseValue));
                try
                {
                    gc.Bootstrap(p.Controller, string.IsNullOrEmpty(p.Team) ? null : p.Team, overrides);
                }
                catch (UgasException e)
                {
                    // §18.2 rule 4: an override on an unregistered Attribute makes the scene invalid. Report it
                    // and leave nothing of the scene behind.
                    Debug.LogError($"UGAS: scene '{scene.name}' is invalid: {e.Message}");
                    DestroyObject(go);
                    loaded.Unload();
                    throw;
                }

                var tags = p.StartupTags;
                for (int t = 0; t < tags.Count; t++) gc.GrantTag(tags[t]);

                var effects = p.StartupEffects;
                for (int e = 0; e < effects.Count; e++) if (effects[e] != null) gc.ApplyEffect(effects[e]);

                world.Register(gc);
                loaded.AddInstance(p.InstanceId, gc);
                if (p.HasPlayerIndex) loaded.AddPlayer(p.PlayerIndex, gc);
            }

            // 3. Spawn points last — registered, they instantiate nothing (§18.4).
            var spawns = scene.SpawnPoints;
            for (int i = 0; i < spawns.Count; i++) loaded.AddSpawnPoint(spawns[i]);

            // 4. Only now that every placement bootstrapped do local players take control (§11.9), so an
            // invalid scene leaves each player's existing mapping untouched.
            loaded.ApplyPlayers();
            return loaded;
        }

        private static void ValidatePlayerIndices(SceneDefinition scene)
        {
            var seen = new Dictionary<int, int>();
            var placements = scene.Placements;
            for (int i = 0; i < placements.Count; i++)
            {
                var p = placements[i];
                // Disabled placements are not loaded, so they may share an index with an enabled one.
                if (p == null || !p.Enabled || p.Controller == null || !p.HasPlayerIndex) continue;
                if (seen.TryGetValue(p.PlayerIndex, out var first))
                {
                    var message = $"placements {first} and {i} both name PlayerIndex {p.PlayerIndex}; a local player controls at most one GC (§11.9, §18.2).";
                    Debug.LogError($"UGAS: scene '{scene.name}' is invalid: {message}");
                    throw new UgasException(message);
                }
                seen.Add(p.PlayerIndex, i);
            }
        }

        // PlayerIndex reservations per world (§18.2: unique within one loaded world), across loaded scenes.
        // Weakly keyed so a dropped world is not kept alive.
        private static readonly ConditionalWeakTable<UgasSpatialWorld, Dictionary<int, LoadedScene>> s_reservations
            = new ConditionalWeakTable<UgasSpatialWorld, Dictionary<int, LoadedScene>>();

        private static void ReservePlayerIndices(SceneDefinition scene, UgasSpatialWorld world, LoadedScene loaded)
        {
            var held = s_reservations.GetOrCreateValue(world);
            var placements = scene.Placements;
            var claimed = new List<int>();
            for (int i = 0; i < placements.Count; i++)
            {
                var p = placements[i];
                if (p == null || !p.Enabled || p.Controller == null || !p.HasPlayerIndex) continue;
                if (held.ContainsKey(p.PlayerIndex))
                {
                    var message = $"placement {i} names PlayerIndex {p.PlayerIndex}, already held by another scene loaded into this world; PlayerIndex is unique within one loaded world (§11.9, §18.2).";
                    Debug.LogError($"UGAS: scene '{scene.name}' is invalid: {message}");
                    throw new UgasException(message);
                }
                claimed.Add(p.PlayerIndex);
            }
            for (int i = 0; i < claimed.Count; i++) held[claimed[i]] = loaded;
        }

        internal static void ReleasePlayerIndices(UgasSpatialWorld world, LoadedScene loaded)
        {
            if (world == null || !s_reservations.TryGetValue(world, out var held)) return;
            var mine = new List<int>();
            foreach (var kv in held) if (ReferenceEquals(kv.Value, loaded)) mine.Add(kv.Key);
            for (int i = 0; i < mine.Count; i++) held.Remove(mine[i]);
        }

        private static void DestroyObject(GameObject go)
        {
            if (Application.isPlaying) Object.Destroy(go);
            else Object.DestroyImmediate(go);
        }
    }
}
