using System.Collections.Generic;
using NUnit.Framework;
using TenGo.Core;

namespace TenGo.Tests
{
    /// Vidéo récompensée : la récompense est due une seule fois, quel que soit
    /// l'ordre des signaux du SDK (Unity Ads la signale parfois après la fermeture).
    public class RewardedSettlementTests
    {
        readonly List<bool> _results = new();
        RewardedSettlement Make() => new RewardedSettlement(r => _results.Add(r), 2.0);

        [SetUp] public void SetUp() => _results.Clear();

        [Test]
        public void EarnedThenClosedRewards()
        {
            var s = Make();
            s.Earned();
            Assert.IsEmpty(_results, "la récompense attend la fermeture");
            s.Closed(10);
            CollectionAssert.AreEqual(new[] { true }, _results);
            Assert.IsFalse(s.EarnedLate);
        }

        [Test]
        public void EarnedJustAfterCloseStillRewards()
        {
            var s = Make();
            s.Closed(10);
            s.Tick(10.5);
            Assert.IsEmpty(_results);
            s.Earned();
            CollectionAssert.AreEqual(new[] { true }, _results);
            Assert.IsTrue(s.EarnedLate);
            s.Tick(20);
            s.Earned();
            Assert.AreEqual(1, _results.Count, "une seule résolution");
        }

        [Test]
        public void ClosedWithoutRewardResolvesAfterGrace()
        {
            var s = Make();
            s.Closed(10);
            s.Tick(11.9);
            Assert.IsEmpty(_results);
            s.Tick(12);
            CollectionAssert.AreEqual(new[] { false }, _results);
            s.Earned();
            Assert.AreEqual(1, _results.Count, "trop tard : la décision est prise");
        }

        [Test]
        public void FailureResolvesImmediately()
        {
            var s = Make();
            s.Failed();
            CollectionAssert.AreEqual(new[] { false }, _results);
            s.Closed(1);
            Assert.AreEqual(1, _results.Count);
        }
    }
}
