#nullable enable
namespace TenGo.Core
{
    /// Événements analytics émis par la logique de partie. Noms et paramètres
    /// identiques à AnalyticsService.swift ; implémenté par le service Firebase
    /// (étape 7).
    public interface IGameAnalytics
    {
        /// `level_end` (mode, score, succès).
        void LevelEnd(string mode, int score, bool won);

        /// `daily_challenge_played`.
        void DailyChallengePlayed(int score);

        /// `mirror_insight_shown` (kind).
        void MirrorInsightShown(string kind);

        /// `seed_planted` (power, strengthened).
        void SeedPlanted(int power, bool strengthened);

        /// `first_game_start` (mode, seconds_since_first_open).
        void FirstGameStart(string mode, long secondsSinceFirstOpen);

        /// `first_game_complete` (mode, score, success, seconds_since_first_open).
        void FirstGameComplete(string mode, int score, bool won, long secondsSinceFirstOpen);

        /// `level_start` (level_name) : début de chaque partie, pendant de `level_end`.
        void LevelStart(string mode);

        /// `first_chain_complete` (mode, length, seconds_since_first_open) : première
        /// chaîne validée de l'installation, hors tutoriel.
        void FirstChainComplete(string mode, int length, long secondsSinceFirstOpen);

        /// `second_game_start` (mode, seconds_since_first_open) : première partie
        /// lancée après la toute première partie terminée.
        void SecondGameStart(string mode, long secondsSinceFirstOpen);
    }
}
