#nullable enable
using System;

namespace TenGo.Core
{
    /// Règlement d'une vidéo récompensée : décide UNE fois si la récompense est
    /// due, quel que soit l'ordre des signaux du SDK. Avec la médiation (Unity
    /// Ads), le signal « récompense gagnée » peut arriver APRÈS la fermeture :
    /// à la fermeture sans récompense, on attend encore `GraceSeconds` avant de
    /// conclure « pas de récompense ». En 4.0.1, 17 récompenses SDK n'avaient
    /// donné que 6 récompenses en jeu.
    public sealed class RewardedSettlement
    {
        /// Attente maximale du signal de récompense après la fermeture.
        public const double DefaultGraceSeconds = 2.0;

        readonly Action<bool> _resolve;
        readonly double _grace;
        bool _earned;
        double? _closedAt;

        public RewardedSettlement(Action<bool> resolve, double graceSeconds = DefaultGraceSeconds)
        {
            _resolve = resolve;
            _grace = graceSeconds;
        }

        public bool Resolved { get; private set; }
        /// Le signal de récompense est arrivé après la fermeture (pour le journal).
        public bool EarnedLate { get; private set; }

        /// Signal « récompense gagnée » du SDK.
        public void Earned()
        {
            if (Resolved) return;
            _earned = true;
            if (_closedAt != null)
            {
                EarnedLate = true;
                Resolve(true);
            }
        }

        /// Vidéo fermée par le joueur.
        public void Closed(double now)
        {
            if (Resolved || _closedAt != null) return;
            _closedAt = now;
            if (_earned) Resolve(true);
        }

        /// Échec d'affichage : rien n'a été vu.
        public void Failed() { if (!Resolved) Resolve(_earned); }

        /// À appeler à chaque image : conclut « pas de récompense » une fois le délai écoulé.
        public void Tick(double now)
        {
            if (!Resolved && _closedAt is double closed && now - closed >= _grace) Resolve(false);
        }

        void Resolve(bool rewarded)
        {
            Resolved = true;
            _resolve(rewarded);
        }
    }
}
