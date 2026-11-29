using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace RetroSF.Tests
{
    public class PilotVoiceTests
    {
        static SfxBank Bank()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SfxBank>("Assets/Resources/SfxBank.asset");
            Assert.IsNotNull(bank, "the SfxBank asset exists");
            return bank;
        }

        [Test]
        public void EveryPilotScreamCueHasAClip()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/Data/game_catalog.asset");
            Assert.IsNotNull(catalog, "the game catalog asset exists");
            var bank = Bank();
            foreach (var pilot in catalog.pilots)
            {
                var entry = bank.entries.Find(e => e.cue == pilot.deathScreamCue);
                Assert.IsNotNull(entry, $"{pilot.id} death scream cue '{pilot.deathScreamCue}' is in SfxBank");
                Assert.IsNotNull(entry.clip, $"{pilot.deathScreamCue} has a clip");
            }
        }

        [TestCase("pilot_scream_male")]
        [TestCase("pilot_scream_female")]
        public void ScreamClipsAreNormalizedMono(string cue)
        {
            var clip = Bank().entries.Find(e => e.cue == cue).clip;
            var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
            Assert.IsTrue(importer.forceToMono, $"{clip.name} imports as mono so Unity can normalize it");
            Assert.AreEqual(1, clip.channels);
            clip.LoadAudioData();
            var samples = new float[clip.samples];
            Assert.IsTrue(clip.GetData(samples, 0), $"{clip.name} sample data is readable");
            float peak = 0f;
            foreach (var sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
            // ButtKnight's ArisDeath peaks near -15 dBFS; without normalizing, player_destroyed buries it.
            Assert.Greater(peak, 0.9f, $"{clip.name} is peak-normalized");
        }
    }
}
