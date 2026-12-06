#nullable enable
using System;
using System.Collections.Generic;
using System.Text;

namespace TenGo.Core
{
    /// Classement en ligne du défi du jour (Unity Leaderboards).
    ///
    /// La grille d'un jour se joue dans le fuseau de chaque joueur, à partir de
    /// 5 h locale : le jour J est ouvert de J−1 15 h UTC (UTC+14) à J+1 17 h UTC
    /// (UTC−12), soit environ 50 heures. Un classement remis à zéro à heure fixe
    /// mélangerait donc deux grilles. Sept classements tournent à la place,
    /// `daily_0` … `daily_6`, un par jour de la semaine de la clé AAAAMMJJ :
    /// tous les joueurs d'une même grille écrivent dans le même, et chacun est
    /// remis à zéro chaque semaine trois jours après le début de son jour (J+3
    /// 0 h UTC), quand plus personne ne joue J et que J+7 n'a pas commencé.
    /// Les fichiers `Assets/Leaderboards/daily_*.lb` décrivent ces classements.
    public static class DailyRanking
    {
        public const int Slots = 7;
        public const string IdPrefix = "daily_";
        /// Joueurs montrés sur le podium.
        public const int PodiumSize = 3;
        /// Longueur maximale d'un nom affiché (le podium est étroit).
        public const int MaxDisplayName = 14;

        static readonly DateTime Epoch = new DateTime(1970, 1, 1);

        /// Jours depuis le 1er janvier 1970 de la clé AAAAMMJJ.
        public static int EpochDay(int dayKey)
        {
            var date = new DateTime(dayKey / 10000, dayKey / 100 % 100, dayKey % 100);
            return (int)(date - Epoch).TotalDays;
        }

        /// Emplacement 0–6 de la clé (même emplacement tous les 7 jours).
        public static int Slot(int dayKey) => ((EpochDay(dayKey) % Slots) + Slots) % Slots;

        /// Identifiant du classement Unity de la clé du jour.
        public static string LeaderboardId(int dayKey) => IdPrefix + Slot(dayKey);

        /// Première remise à zéro de l'emplacement après `after` (UTC) : 0 h UTC,
        /// trois jours après un jour de cet emplacement. Les suivantes ont lieu
        /// toutes les 168 heures (`@every 168h`).
        public static DateTime FirstReset(int slot, DateTime afterUtc)
        {
            DateTime day = afterUtc.Date.AddDays(1);
            while (((int)(day - Epoch).TotalDays - 3 - slot) % Slots != 0) day = day.AddDays(1);
            return DateTime.SpecifyKind(day, DateTimeKind.Utc);
        }

        /// Nom envoyé à Unity : sans espaces ni caractères de contrôle (refusés
        /// par Authentication), 50 caractères au plus ; `null` si rien ne reste.
        public static string? SubmittableName(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            var sb = new StringBuilder();
            bool lastUnderscore = false;
            foreach (char ch in raw!.Trim())
            {
                if (char.IsWhiteSpace(ch) || char.IsControl(ch) || ch == '#')
                {
                    if (!lastUnderscore && sb.Length > 0) { sb.Append('_'); lastUnderscore = true; }
                    continue;
                }
                sb.Append(ch);
                lastUnderscore = false;
                if (sb.Length >= 50) break;
            }
            string name = sb.ToString().Trim('_');
            return name.Length == 0 ? null : name;
        }

        /// Nom montré au joueur : sans le suffixe « #1234 » ajouté par Unity,
        /// soulignés rendus en espaces, tronqué avec « … ».
        public static string DisplayName(string? raw, string fallback)
        {
            if (string.IsNullOrWhiteSpace(raw)) return fallback;
            string name = raw!;
            int hash = name.LastIndexOf('#');
            if (hash >= 0) name = name.Substring(0, hash);
            name = name.Replace('_', ' ').Trim();
            if (name.Length == 0) return fallback;
            if (name.Length > MaxDisplayName) name = name.Substring(0, MaxDisplayName - 1).TrimEnd() + "…";
            return name;
        }
    }

    /// Une ligne du classement (rang à partir de 1).
    public sealed class DailyRankEntry
    {
        public DailyRankEntry(int rank, string name, int score, bool isPlayer)
        {
            Rank = rank;
            Name = name;
            Score = score;
            IsPlayer = isPlayer;
        }

        public int Rank { get; }
        public string Name { get; }
        public int Score { get; }
        public bool IsPlayer { get; }
    }

    /// Place du joueur dans le classement du jour, une fois son score envoyé.
    public sealed class DailyStanding
    {
        public DailyStanding(int dayKey, IReadOnlyList<DailyRankEntry> podium, int playerRank, int playerScore, int total)
        {
            DayKey = dayKey;
            Podium = podium;
            PlayerRank = playerRank;
            PlayerScore = playerScore;
            Total = Math.Max(total, Math.Max(playerRank, podium.Count));
        }

        public int DayKey { get; }
        /// Les trois premiers (moins s'il y a moins de joueurs), par rang.
        public IReadOnlyList<DailyRankEntry> Podium { get; }
        /// Rang du joueur, à partir de 1.
        public int PlayerRank { get; }
        /// Meilleur score retenu pour le joueur aujourd'hui (pas forcément celui de la partie).
        public int PlayerScore { get; }
        /// Nombre de joueurs classés.
        public int Total { get; }

        public bool IsOnPodium => PlayerRank >= 1 && PlayerRank <= DailyRanking.PodiumSize;

        /// Part des joueurs devancés ou égalés, en pourcentage « top N % » (1–100).
        public int TopPercent => Total <= 0 ? 100 : Math.Max(1, (int)Math.Ceiling(100.0 * PlayerRank / Total));
    }
}
