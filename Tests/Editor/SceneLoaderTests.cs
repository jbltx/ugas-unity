using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Editor;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Scene;
using Jbltx.Ugas.Spatial;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// Conformance for scene composition (SPEC §18) via <see cref="SceneLoader"/>: loading a
    /// SceneDefinition spawns each placement at its pose from its controller config, applies startup
    /// state (attribute overrides → tags), registers regions before placements so occupants receive
    /// their zone tags on the first tick, and exposes instances + spawn points by name.
    /// </summary>
    [TestFixture]
    public class SceneLoaderTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private AttributeSetDefinition RpgSet()
        {
            var so = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(so);
            SpecEntityMapper.PopulateAttributeSet(so,
                (Jbltx.Ugas.Editor.Yaml.YamlMapping)Jbltx.Ugas.Editor.Yaml.YamlParser.Parse(SpecData.Read("rpg_attribute_set.yaml.txt")));
            return so;
        }

        private GameplayControllerConfig Config(string name, AttributeSetDefinition set)
        {
            var cfg = ScriptableObject.CreateInstance<GameplayControllerConfig>();
            _spawned.Add(cfg);
            cfg.SetAttributeSets(new List<AttributeSetDefinition> { set });
            cfg.Populate(new List<string>(), new List<GameplayControllerConfig.StartingAttribute>(), ControllerReplication.Mixed, name);
            return cfg;
        }

        [Test]
        public void Load_SpawnsPlacements_AppliesStartupState_ActivatesRegions()
        {
            var rpg = RpgSet();
            var playerConfig = Config("Player", rpg);
            var enemyConfig = Config("Enemy", rpg);

            var hazard = ScriptableObject.CreateInstance<RegionDefinition>();
            _spawned.Add(hazard);
            hazard.Populate("LavaPit", RegionShape.Sphere, 5f, new List<string> { "Zone.Hazard.Fire" });

            var scene = ScriptableObject.CreateInstance<SceneDefinition>();
            _spawned.Add(scene);
            scene.Populate("Arena",
                new List<ScenePlacement>
                {
                    new ScenePlacement { Controller = playerConfig, InstanceId = "player-1", Position = Vector3.zero, StartupTags = new List<string> { "Faction.Player" } },
                    new ScenePlacement
                    {
                        Controller = enemyConfig, InstanceId = "enemy-1", Position = new Vector3(3, 0, 0),
                        StartupTags = new List<string> { "Faction.Enemy" },
                        AttributeOverrides = new List<AttributeOverride> { new AttributeOverride { Attribute = "Health", BaseValue = 60f } },
                    },
                },
                new List<SceneRegionPlacement> { new SceneRegionPlacement { Region = hazard, Origin = Vector3.zero } },
                new List<SceneSpawnPoint> { new SceneSpawnPoint { Name = "Respawn", Position = new Vector3(0, 0, -8) } });

            var world = new UgasSpatialWorld();
            var loaded = SceneLoader.Load(scene, world);
            foreach (var gc in loaded.Instances) _spawned.Add(gc.gameObject); // register for teardown

            var player = loaded.Instance("player-1");
            var enemy = loaded.Instance("enemy-1");
            Assert.That(player, Is.Not.Null);
            Assert.That(enemy, Is.Not.Null);

            Assert.That(player.transform.position, Is.EqualTo(Vector3.zero));
            Assert.That(enemy.transform.position, Is.EqualTo(new Vector3(3, 0, 0)));
            Assert.That(player.OwnedTags.HasTag("Faction.Player"), Is.True);
            Assert.That(enemy.OwnedTags.HasTag("Faction.Enemy"), Is.True);
            Assert.That(enemy.GetBaseValue("Health"), Is.EqualTo(60f).Within(1e-4f), "attribute override applied after config defaults");
            Assert.That(loaded.SpawnPoint("Respawn"), Is.Not.Null);

            // Regions loaded before placements → one tick grants the hazard tag to both occupants (§18.3).
            world.Tick();
            Assert.That(player.OwnedTags.HasTag("Zone.Hazard.Fire"), Is.True);
            Assert.That(enemy.OwnedTags.HasTag("Zone.Hazard.Fire"), Is.True);
        }

        [Test]
        public void Unload_DespawnsInstances_InEditMode_WithoutThrowing()
        {
            var rpg = RpgSet();
            var cfg = Config("Unit", rpg);

            var scene = ScriptableObject.CreateInstance<SceneDefinition>();
            _spawned.Add(scene);
            scene.Populate("TearDownArena",
                new List<ScenePlacement> { new ScenePlacement { Controller = cfg, InstanceId = "u1", Position = Vector3.zero } },
                new List<SceneRegionPlacement>(),
                new List<SceneSpawnPoint>());

            var world = new UgasSpatialWorld();
            var loaded = SceneLoader.Load(scene, world);
            var unit = loaded.Instance("u1");
            Assert.That(unit, Is.Not.Null, "instance spawned");

            // Regression: Unload used Object.Destroy, which is deferred and throws off the play loop, so a
            // §18 scene couldn't be torn down in EditMode (the harness's own eval substrate).
            Assert.DoesNotThrow(() => loaded.Unload(), "Unload must not throw in EditMode");
            Assert.That(unit == null, Is.True, "the spawned GameObject was destroyed on unload");
        }

        [Test]
        public void Load_OverrideOnUnregisteredAttribute_ReportsAndLeavesNothing()
        {
            // §18.2 rule 4: the scene is invalid; it is reported on load and no Attribute is created.
            var cfg = Config("Unit", RpgSet());
            var scene = ScriptableObject.CreateInstance<SceneDefinition>();
            _spawned.Add(scene);
            scene.Populate("BadArena",
                new List<ScenePlacement>
                {
                    new ScenePlacement { Controller = cfg, InstanceId = "ok", Position = Vector3.zero },
                    new ScenePlacement
                    {
                        Controller = cfg, InstanceId = "bad", Position = Vector3.zero,
                        AttributeOverrides = new List<AttributeOverride> { new AttributeOverride { Attribute = "NotAnAttribute", BaseValue = 1f } },
                    },
                },
                new List<SceneRegionPlacement>(),
                new List<SceneSpawnPoint>());

            var world = new UgasSpatialWorld();
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("NotAnAttribute"));
            Assert.Throws<UgasException>(() => SceneLoader.Load(scene, world));
            Assert.That(Object.FindObjectsByType<UgasController>(FindObjectsSortMode.None), Is.Empty, "no instance left behind");
        }
    }
}
