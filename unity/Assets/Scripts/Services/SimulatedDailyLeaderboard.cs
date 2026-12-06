using System;
using System.Collections.Generic;
using TenGo.Core;

namespace TenGo.Services
{
    /// Classement simulé (éditeur, tests, vitrine) : une foule déterministe par
    /// jour, et le meilleur score du joueur gardé en mémoire, comme `keepBest`.
    public sealed class SimulatedDailyLeaderboard : IDailyLeaderboard
    {
        static readonly string[] Names = { "Mika", "Lou", "Sora", "Nina", "Tom", "Yuki", "Ana", "Leo", "Kenji", "Zoé", "Max", "Ines" };
        readonly Dictionary<int, int> _best = new();
        readonly Func<string> _playerName;

        /// Joueurs simulés par jour.
        public int Crowd { get; set; } = 240;
        /// `true` : chaque envoi échoue (hors ligne).
        public bool Offline { get; set; }

        public SimulatedDailyLeaderboard(Func<string> playerName = null) => _playerName = playerName;

        public void Submit(int dayKey, int score, Action<DailyStanding> onDone, Action<string> onError)
        {
            if (Offline) { onError?.Invoke("hors ligne (simulé)"); return; }
            int best = _best.TryGetValue(dayKey, out int b) ? Math.Max(b, score) : score;
            _best[dayKey] = best;
            onDone?.Invoke(Standing(dayKey, best));
        }

        /// Scores de la foule : décroissants, de ~3 600 au premier à ~200 au dernier.
        public static int CrowdScore(int dayKey, int index, int crowd)
        {
            double t = crowd <= 1 ? 0 : index / (double)(crowd - 1);
            int jitter = (int)((uint)(dayKey * 31 + index * 17) % 23);
            return (int)(3600 * Math.Pow(1 - t, 1.6)) + 200 - jitter;
        }

        DailyStanding Standing(int dayKey, int best)
        {
            int rank = 1;
            for (int i = 0; i < Crowd; i++) if (CrowdScore(dayKey, i, Crowd) > best) rank++;
            string me = DailyRanking.DisplayName(_playerName?.Invoke(), "Toi");
            var podium = new List<DailyRankEntry>();
            int crowdIndex = 0;
            for (int r = 1; r <= DailyRanking.PodiumSize; r++)
            {
                if (r == rank) podium.Add(new DailyRankEntry(r, me, best, true));
                else
                {
                    podium.Add(new DailyRankEntry(r, Names[(dayKey + crowdIndex) % Names.Length], CrowdScore(dayKey, crowdIndex, Crowd), false));
                    crowdIndex++;
                }
            }
            return new DailyStanding(dayKey, podium, rank, best, Crowd + 1);
        }
    }
}
