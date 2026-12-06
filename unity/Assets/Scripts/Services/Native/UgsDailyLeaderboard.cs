#if TENGO_UGS
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TenGo.Core;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
using UnityEngine;

namespace TenGo.Services
{
    /// Classement du défi du jour sur Unity Leaderboards : initialisation
    /// paresseuse d'Unity Gaming Services, connexion anonyme (identifiant
    /// propre à l'appareil, sans compte), pseudo Game Center / Play Jeux repris
    /// comme nom public, puis envoi du score dans `daily_<0-6>`
    /// (`DailyRanking.LeaderboardId`) et lecture du podium.
    /// Le projet Unity doit être lié au projet Unity Cloud, et les classements
    /// déployés (`Assets/Leaderboards/*.lb`) ; sinon l'erreur part au journal.
    public sealed class UgsDailyLeaderboard : IDailyLeaderboard
    {
        readonly Func<string> _playerName;
        Task _ready;
        string _syncedName;

        public UgsDailyLeaderboard(Func<string> playerName) => _playerName = playerName;

        public async void Submit(int dayKey, int score, Action<DailyStanding> onDone, Action<string> onError)
        {
            try
            {
                await EnsureSignedIn();
                await SyncName();
                string id = DailyRanking.LeaderboardId(dayKey);
                var mine = await LeaderboardsService.Instance.AddPlayerScoreAsync(id, score);
                var page = await LeaderboardsService.Instance.GetScoresAsync(id,
                    new GetScoresOptions { Offset = 0, Limit = DailyRanking.PodiumSize });
                string me = AuthenticationService.Instance.PlayerId;
                var podium = new List<DailyRankEntry>();
                foreach (var e in page.Results)
                {
                    bool isMe = e.PlayerId == me;
                    podium.Add(new DailyRankEntry(e.Rank + 1, DailyRanking.DisplayName(isMe ? DisplayedOwnName(e.PlayerName) : e.PlayerName, "—"),
                        (int)e.Score, isMe));
                }
                var standing = new DailyStanding(dayKey, podium, mine.Rank + 1, (int)mine.Score, page.Total);
                MainThread.Run(() => onDone?.Invoke(standing));
            }
            catch (Exception e)
            {
                _ready = null;
                Debug.LogWarning("[Classement] " + e.GetBaseException().Message);
                MainThread.Run(() => onError?.Invoke(e.GetBaseException().Message));
            }
        }

        string DisplayedOwnName(string serverName) => DailyRanking.SubmittableName(_playerName?.Invoke()) ?? serverName;

        Task EnsureSignedIn() => _ready ??= SignIn();

        static async Task SignIn()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        /// Reprend le pseudo de la plateforme quand il change (une fois par session).
        async Task SyncName()
        {
            string wanted = DailyRanking.SubmittableName(_playerName?.Invoke());
            if (wanted == null || wanted == _syncedName) return;
            string current = AuthenticationService.Instance.PlayerName;
            if (current == null || DailyRanking.SubmittableName(StripTag(current)) != wanted)
            {
                try { await AuthenticationService.Instance.UpdatePlayerNameAsync(wanted); }
                catch (Exception e) { Debug.LogWarning("[Classement] nom refusé : " + e.GetBaseException().Message); }
            }
            _syncedName = wanted;
        }

        static string StripTag(string name)
        {
            int hash = name.LastIndexOf('#');
            return hash > 0 ? name.Substring(0, hash) : name;
        }
    }
}
#endif
