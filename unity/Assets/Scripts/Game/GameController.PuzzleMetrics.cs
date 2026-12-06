using TenGo.Core;

namespace TenGo.Game
{
    // MARK: - Mesure du mode puzzle (essais par niveau)
    //
    // Un essai commence quand une grille neuve est jouable (lancement,
    // « Rejouer », redémarrage) et finit une seule fois : victoire, blocage,
    // ou abandon (retour à la sélection, redémarrage en cours de partie).
    // `level_start` / `level_end` portent le niveau, le numéro d'essai, les
    // étoiles, le temps actif et les coups ; `puzzle_first_clear` marque la
    // première résolution. Les récompenses restent l'affaire du coordinateur.
    public sealed partial class GameController
    {
        PuzzleAttempt _puzzleAttempt;

        /// Essai de puzzle en cours (tests).
        public PuzzleAttempt PuzzleAttempt => _puzzleAttempt;

        void BeginPuzzleAttempt()
        {
            if (Kind != GameModeKind.Puzzle || _puzzleLevel == null) return;
            _puzzleAttempt = PuzzleMetrics.Begin(_s.Store, _s.Puzzles, _puzzleLevel.World, _puzzleLevel.Index);
            _s.Analytics.Track(AnalyticsCatalog.PuzzleLevelStart(_puzzleAttempt));
        }

        void TickPuzzleAttempt(float dt)
        {
            if (_puzzleAttempt == null || _gameOverPanel != null) return;
            _puzzleAttempt.AddActiveTime(dt);
        }

        void CountPuzzleMove() => _puzzleAttempt?.AddMove();

        /// Fin jouée (victoire ou blocage), appelée par RecordScore.
        void EndPuzzleAttempt(bool won, int stars)
        {
            var a = _puzzleAttempt;
            if (a == null || !a.End()) return;
            var result = won ? PuzzleAttemptResult.Win : PuzzleAttemptResult.Blocked;
            _s.Analytics.Track(AnalyticsCatalog.PuzzleLevelEnd(a, result, "none", _score, won ? stars : 0, BubblesLeft()));
            if (won && !a.IsReplay) _s.Analytics.Track(AnalyticsCatalog.PuzzleFirstClear(a, stars));
        }

        /// Sortie avant la fin : `back` (retour) ou `restart` (redémarrage).
        void AbandonPuzzleAttempt(string reason)
        {
            var a = _puzzleAttempt;
            if (a == null || !a.End()) return;
            _s.Analytics.Track(AnalyticsCatalog.PuzzleLevelEnd(a, PuzzleAttemptResult.Abandon, reason, _score, 0, BubblesLeft()));
        }

        int BubblesLeft()
        {
            if (_grid == null) return 0;
            int n = 0;
            foreach (var row in _grid.Cells)
                foreach (var cell in row)
                    if (cell != null) n++;
            return n;
        }
    }
}
