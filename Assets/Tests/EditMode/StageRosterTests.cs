using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace RetroSF.Tests
{
    /// <summary>The midbosses and the final boss of a stage are told apart at a glance.</summary>
    public class StageRosterTests
    {
        const string StagePath = "Assets/Prefabs/gameplay/stage/stage_01.prefab";

        static List<EnemyShip> BossClassEnemies()
        {
            var stage = AssetDatabase.LoadAssetAtPath<GameObject>(StagePath);
            var enemies = stage.GetComponentsInChildren<EnemyWave>(true)
                .Select(w => w.enemyPrefab)
                .Where(e => e != null && (e.isMidboss || e.isBoss))
                .ToList();
            var boss = stage.GetComponentInChildren<WaveSequence>(true).bossPrefab;
            Assert.IsNotNull(boss, "stage 1 has a final boss");
            enemies.Add(boss);
            return enemies.Distinct().ToList();
        }

        static Vector2 ScreenSize(EnemyShip enemy)
        {
            var rect = EnemyHitEffect.OpaqueRect(enemy.visual.sprite);
            var scale = enemy.transform.localScale.x * enemy.visual.transform.localScale.x;
            return rect.size * scale * G.PixelsPerUnit;
        }

        [Test]
        public void MidbossesAndTheBossEachHaveTheirOwnArt()
        {
            var enemies = BossClassEnemies();
            Assert.Greater(enemies.Count(e => e.isMidboss), 0, "stage 1 has midbosses");
            var shared = enemies.GroupBy(e => e.visual.sprite.texture)
                .Where(g => g.Count() > 1)
                .Select(g => $"{g.Key.name}: {string.Join(", ", g.Select(e => e.name))}")
                .ToList();
            Assert.IsEmpty(shared, "These midbosses / bosses look the same:\n" + string.Join("\n", shared));
        }

        [Test]
        public void TheFinalBossIsTheBiggestOnScreen()
        {
            var enemies = BossClassEnemies();
            var boss = enemies.Single(e => e.isBoss);
            var bossSize = ScreenSize(boss);
            foreach (var midboss in enemies.Where(e => e.isMidboss))
            {
                var size = ScreenSize(midboss);
                Assert.GreaterOrEqual(bossSize.x * bossSize.y, size.x * size.y,
                    $"{midboss.name} ({size.x:F0}×{size.y:F0} px) draws bigger than the final boss ({bossSize.x:F0}×{bossSize.y:F0} px)");
            }
        }
    }
}
