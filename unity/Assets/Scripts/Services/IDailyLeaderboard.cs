using System;
using TenGo.Core;

namespace TenGo.Services
{
    /// Classement en ligne du défi du jour (Unity Leaderboards :
    /// `UgsDailyLeaderboard` ; éditeur et tests : `SimulatedDailyLeaderboard`).
    /// Les rappels arrivent sur le fil principal ; aucun ne bloque le jeu.
    public interface IDailyLeaderboard
    {
        /// Envoie le score de la partie (le meilleur du jour est gardé), puis
        /// rend la place du joueur et le podium. `onError` : hors ligne, service
        /// non configuré… (message pour le journal, pas pour le joueur).
        void Submit(int dayKey, int score, Action<DailyStanding> onDone, Action<string> onError);
    }
}
