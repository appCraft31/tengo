#nullable enable
using System;

namespace TenGo.Core
{
    /// Issue d'un essai de puzzle, pour les analytics.
    public enum PuzzleAttemptResult { Win, Blocked, Abandon }

    /// Un essai de puzzle : il commence quand une grille neuve devient jouable
    /// (lancement, « Rejouer », redémarrage) et finit par une victoire, un
    /// blocage ou un abandon (retour, redémarrage en cours de partie).
    public sealed class PuzzleAttempt
    {
        public PuzzleAttempt(int world, int index, int number, bool isReplay)
        {
            World = world;
            Index = index;
            Number = number;
            IsReplay = isReplay;
        }

        public int World { get; }
        public int Index { get; }
        /// Numéro de l'essai sur ce niveau depuis l'installation (1 = premier).
        public int Number { get; }
        /// Le niveau était déjà résolu (au moins une étoile) au début de l'essai.
        public bool IsReplay { get; }

        /// Secondes de jeu au premier plan, fiche de fin exclue.
        public double ActiveSeconds { get; private set; }
        /// Chaînes validées pendant l'essai.
        public int Moves { get; private set; }
        public bool Ended { get; private set; }

        public void AddActiveTime(double seconds)
        {
            // Retour d'arrière-plan ou image figée : un delta aberrant est ignoré.
            if (Ended || seconds <= 0 || seconds > 1.0) return;
            ActiveSeconds += seconds;
        }

        public void AddMove() { if (!Ended) Moves++; }

        /// Clôt l'essai ; `false` s'il l'était déjà (une seule fin par essai).
        public bool End()
        {
            if (Ended) return false;
            Ended = true;
            return true;
        }
    }

    /// Identifiants et catégories envoyés aux analytics. Les dimensions
    /// personnalisées GA4 d'une app n'acceptent que du texte : « w01 », « l04 »,
    /// « s3 », « yes/no » ; les nombres partent en paramètres séparés (métriques).
    public static class PuzzleMetrics
    {
        /// Version du contenu des puzzles (à changer quand les niveaux changent).
        public const string ContentVersion = "puzzle_v1";

        public static string WorldId(int world) => "w" + world.ToString("00");
        public static string LevelIndexId(int index) => "l" + index.ToString("00");
        public static string LevelId(int world, int index) => WorldId(world) + "_" + LevelIndexId(index);
        public static string StarsLabel(int stars) => "s" + Math.Max(0, Math.Min(3, stars));
        public static string YesNo(bool value) => value ? "yes" : "no";

        /// Tranche d'essais : first, a2_3, a4_9, a10_plus.
        public static string AttemptBucket(int number) =>
            number <= 1 ? "first" : number <= 3 ? "a2_3" : number <= 9 ? "a4_9" : "a10_plus";

        public static string ResultName(PuzzleAttemptResult result) => result switch
        {
            PuzzleAttemptResult.Win => "win",
            PuzzleAttemptResult.Blocked => "blocked",
            _ => "abandon",
        };

        /// Clé du compteur d'essais d'un niveau.
        public static string AttemptsKey(int world, int index) => "tenGO_puzzleAttempts_" + world + "_" + index;

        /// Ouvre un essai : incrémente le compteur persistant du niveau.
        public static PuzzleAttempt Begin(ISaveStore store, PuzzleProgressRepository progress, int world, int index)
        {
            string key = AttemptsKey(world, index);
            int number = store.GetInt(key) + 1;
            store.SetInt(key, number);
            return new PuzzleAttempt(world, index, number, progress.Stars(world, index) > 0);
        }
    }
}
