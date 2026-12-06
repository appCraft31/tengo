using System;
using NUnit.Framework;
using TenGo.Core;
using TenGo.Services;

namespace TenGo.Tests
{
    /// Classement en ligne du défi du jour : rotation des sept classements,
    /// remises à zéro hors de toute fenêtre de jeu, noms, place du joueur.
    public class DailyRankingTests
    {
        [Test]
        public void EpochDayOfKnownDates()
        {
            Assert.AreEqual(0, DailyRanking.EpochDay(19700101));
            Assert.AreEqual(20793, DailyRanking.EpochDay(20261206));
        }

        [Test]
        public void SlotRotatesEverySevenDays()
        {
            int s = DailyRanking.Slot(20261206);
            Assert.AreEqual(s, DailyRanking.Slot(20261213));
            Assert.AreEqual((s + 1) % 7, DailyRanking.Slot(20261207));
            Assert.AreEqual("daily_" + DailyRanking.Slot(20270101), DailyRanking.LeaderboardId(20270101));
            // Passage d'année et de mois : sept jours consécutifs, sept classements différents.
            var seen = new System.Collections.Generic.HashSet<int>();
            for (var d = new DateTime(2026, 12, 29); d < new DateTime(2027, 1, 5); d = d.AddDays(1)) seen.Add(DailyRanking.Slot(DayKeys.Of(d)));
            Assert.AreEqual(7, seen.Count);
        }

        [Test]
        public void ResetFallsOutsideEveryPlayWindowOfItsSlot()
        {
            var now = new DateTime(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);
            for (int slot = 0; slot < DailyRanking.Slots; slot++)
            {
                DateTime reset = DailyRanking.FirstReset(slot, now);
                Assert.Greater(reset, now);
                Assert.LessOrEqual(reset, now.AddDays(8));
                Assert.AreEqual(TimeSpan.Zero, reset.TimeOfDay);
                // Le jour de l'emplacement qui précède la remise à zéro est fini partout
                // (J+1 17 h UTC), et le suivant n'a commencé nulle part (J+6 15 h UTC).
                DateTime day = reset.AddDays(-3);
                Assert.AreEqual(slot, DailyRanking.Slot(DayKeys.Of(day)));
                Assert.Less(day.AddDays(1).AddHours(17), reset);
                Assert.Greater(day.AddDays(6).AddHours(15), reset);
            }
        }

        [Test]
        public void SubmittableNameHasNoSpacesNorHash()
        {
            Assert.AreEqual("Jean_Pierre", DailyRanking.SubmittableName("  Jean   Pierre "));
            Assert.AreEqual("A_1", DailyRanking.SubmittableName("A#1"));
            Assert.IsNull(DailyRanking.SubmittableName("   "));
            Assert.IsNull(DailyRanking.SubmittableName(null));
            Assert.AreEqual(50, DailyRanking.SubmittableName(new string('x', 80)).Length);
        }

        [Test]
        public void DisplayNameDropsUnityTagAndTruncates()
        {
            Assert.AreEqual("Jean Pierre", DailyRanking.DisplayName("Jean_Pierre#4821", "?"));
            Assert.AreEqual("?", DailyRanking.DisplayName("", "?"));
            Assert.AreEqual("?", DailyRanking.DisplayName("#1234", "?"));
            string longName = DailyRanking.DisplayName("AbsolutelyGorgeousOtter#0001", "?");
            Assert.AreEqual(DailyRanking.MaxDisplayName, longName.Length);
            Assert.IsTrue(longName.EndsWith("…"));
        }

        [Test]
        public void StandingTopPercentAndPodium()
        {
            var podium = new[] { new DailyRankEntry(1, "A", 900, false), new DailyRankEntry(2, "B", 800, false), new DailyRankEntry(3, "C", 700, false) };
            var s = new DailyStanding(20261206, podium, 12, 500, 200);
            Assert.AreEqual(6, s.TopPercent);
            Assert.IsFalse(s.IsOnPodium);
            Assert.IsTrue(new DailyStanding(20261206, podium, 3, 700, 200).IsOnPodium);
            // Total jamais inférieur au rang (classement lu juste avant l'écriture).
            Assert.AreEqual(12, new DailyStanding(20261206, podium, 12, 500, 0).Total);
        }

        [Test]
        public void SimulatedBoardKeepsBestAndPlacesPlayer()
        {
            var board = new SimulatedDailyLeaderboard(() => "Nico") { Crowd = 100 };
            DailyStanding first = null, second = null;
            board.Submit(20261206, 5000, s => first = s, e => Assert.Fail(e));
            Assert.AreEqual(1, first.PlayerRank);
            Assert.IsTrue(first.Podium[0].IsPlayer);
            Assert.AreEqual("Nico", first.Podium[0].Name);
            board.Submit(20261206, 10, s => second = s, e => Assert.Fail(e));
            Assert.AreEqual(5000, second.PlayerScore, "keepBest");
            Assert.AreEqual(3, second.Podium.Count);
            board.Offline = true;
            string error = null;
            board.Submit(20261206, 10, s => Assert.Fail(), e => error = e);
            Assert.IsNotNull(error);
        }
    }
}
