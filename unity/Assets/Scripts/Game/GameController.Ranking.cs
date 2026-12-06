using TenGo.Core;
using TenGo.Fx;
using TenGo.Rendering;
using TenGo.Ui;
using TMPro;
using UnityEngine;

namespace TenGo.Game
{
    // MARK: - Classement en ligne du défi du jour
    //
    // Dès la fin d'un défi du jour, le score part dans le classement Unity du
    // jour (`IDailyLeaderboard`). La fiche de fin réserve une carte « Classement
    // du jour » : podium des trois premiers (2e, 1er, 3e), puis la place du
    // joueur (« Tu es 12e sur 348 », « Top 4 % »). La réponse du réseau peut
    // arriver avant ou après l'ouverture de la fiche ; hors ligne, la carte le dit.
    public sealed partial class GameController
    {
        /// Hauteur de la carte (points de maquette).
        const float RankingCardPt = 196;

        DailyStanding _dailyStanding;
        bool _dailyRankFailed;
        Transform _rankingCard;
        float _rankingCardW;

        /// Place obtenue au classement du jour (après réponse du serveur), sinon `null`.
        public DailyStanding DailyStanding => _dailyStanding;

        static readonly Color Bronze = Design.Hex(0xD9A37A);
        static readonly Color Silver = Design.Hex(0xC9CED6);

        void SubmitDailyRanking()
        {
            if (_dailyToday == null) return;
            _dailyStanding = null;
            _dailyRankFailed = false;
            _s.DailyBoard.Submit(_dailyToday.DayKey, _score, standing =>
            {
                if (_disposed) return;
                _dailyStanding = standing;
                FillRankingCard();
            }, _ =>
            {
                if (_disposed) return;
                _dailyRankFailed = true;
                FillRankingCard();
            });
        }

        /// Pose la carte sous `cursor` (unités de scène) et rend le nouveau curseur.
        float AddRankingCard(Transform content, float cursor, float cw, int z)
        {
            cursor -= D(10);
            float h = D(RankingCardPt);
            _rankingCard = RenderShared.Node("Ranking", content, P(0, cursor - h / 2));
            _rankingCardW = cw;
            Design.Surface("Bg", _rankingCard, Vector2.zero, new Vector2(cw, h), D(Design.CardRadius), z);
            Design.Text(_rankingCard, Loc.T("ui.end.ranking_title"), NunitoWeight.Black, 15, Design.Ink,
                new Vector2(-cw / 2 + D(16), h / 2 - D(22)), z + 3, HorizontalAlignmentOptions.Left).ShrinkToFit(cw * 0.6f);
            FillRankingCard();
            return cursor - h;
        }

        void FillRankingCard()
        {
            if (_rankingCard == null) return;
            var old = FindNamed(_rankingCard, "Body");
            if (old != null) { old.name = "BodyOld"; Kill(old.gameObject); }
            var body = RenderShared.Node("Body", _rankingCard);
            float cw = _rankingCardW, h = D(RankingCardPt);
            int z = PanelZ + 4;

            if (_dailyStanding == null)
            {
                string msg = Loc.T(_dailyRankFailed ? "ui.end.ranking_offline" : "ui.end.ranking_loading");
                Design.Text(body, msg, NunitoWeight.Bold, 14, Design.Ink3, new Vector2(0, -D(8)), z).ShrinkToFit(cw - D(32));
                return;
            }

            var st = _dailyStanding;
            // Pastille « Top N % » en haut à droite.
            string top = Loc.F("ui.end.ranking_top", st.TopPercent);
            var pill = RenderShared.Node("Top", body, P(cw / 2 - D(16), h / 2 - D(22)));
            var topText = Design.Text(pill, top, NunitoWeight.Black, 12, Design.AccentInk, Vector2.zero, z + 2);
            float pw = topText.WidthPt() + D(18);
            pill.localPosition = P(cw / 2 - D(16) - pw / 2, h / 2 - D(22));
            Design.Pill("Bg", pill, Vector2.zero, pw, 24, Design.Tint(Design.Accent, 0.35f), z + 1);

            // Podium : 2e à gauche, 1er au centre, 3e à droite.
            float gap = D(8);
            float bw = (cw - 2 * D(16) - 2 * gap) / 3;
            float baseY = -h / 2 + D(46);
            int[] order = { 1, 0, 2 };
            float[] heights = { D(58), D(42), D(30) };
            Color[] fills = { Design.Gold, Silver, Bronze };
            for (int col = 0; col < 3; col++)
            {
                int idx = order[col];
                float x = -cw / 2 + D(16) + bw / 2 + col * (bw + gap);
                float bh = heights[idx];
                var step = RenderShared.Node("Step" + (idx + 1), body, P(x, baseY));
                ShapeView.Rect("Block", step, P(0, bh / 2), new Vector2(bw, bh), D(10), Design.Tint(fills[idx], 0.55f), default, 0, z);
                Design.Text(step, (idx + 1).ToString(), NunitoWeight.Black, 18, Design.Ink, new Vector2(0, bh / 2), z + 2);
                if (idx >= st.Podium.Count) continue;
                var entry = st.Podium[idx];
                bool me = entry.IsPlayer;
                if (me)
                    ShapeView.Rect("Me", step, P(0, bh / 2), new Vector2(bw, bh), D(10), default, Design.Accent, D(3), z + 1);
                Design.Text(step, Design.Number(entry.Score), NunitoWeight.Black, 15, Design.Ink, new Vector2(0, bh + D(14)), z + 2)
                    .ShrinkToFit(bw);
                string name = me ? Loc.T("ui.end.ranking_you") : entry.Name;
                Design.Text(step, name, NunitoWeight.ExtraBold, 12, me ? Design.AccentInk : Design.Ink2, new Vector2(0, bh + D(32)), z + 2)
                    .ShrinkToFit(bw);
                step.localScale = new Vector3(1, 0.01f, 1);
                Tw.Run(step.gameObject, Tw.Seq(Tw.Wait(0.15f + 0.08f * col), Tw.Scale(step, 1f, 0.25f)));
            }

            // Place du joueur.
            string line = st.PlayerRank == 1 ? Loc.T("ui.end.ranking_first")
                : Loc.F("ui.end.ranking_rank", Design.Number(st.PlayerRank), Design.Number(st.Total));
            Design.Text(body, line, NunitoWeight.ExtraBold, 14, st.IsOnPodium ? Design.AccentInk : Design.Ink2,
                new Vector2(0, -h / 2 + D(22)), z + 2).ShrinkToFit(cw - D(32));
            ShapeView.Rect("Sep", body, P(0, -h / 2 + D(40)), new Vector2(cw - D(32), D(1)), 0, Design.Line, default, 0, z);

            FxAlpha.Of(body.gameObject).Alpha = 0;
            Tw.Run(body.gameObject, Tw.FadeIn(body.gameObject, 0.2f));
            if (st.IsOnPodium) PopEffects.MakeBurst(_rankingCard, P(0, 0), Design.Gold, PopTier.Small);
        }
    }
}
