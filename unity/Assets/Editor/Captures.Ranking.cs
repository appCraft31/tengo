using System.IO;
using TenGo.App;
using TenGo.Core;
using UnityEngine;

namespace TenGo.Editor
{
    public static partial class Captures
    {
        /// Fiche de fin du défi du jour avec le classement simulé (podium, place du joueur) :
        /// Logs/captures/ranking/<langue>_<appareil>_<score>.png.
        ///   Tools/unity.sh TenGo.Editor.Captures.DailyRanking
        public static void DailyRanking()
        {
            var cases = new (string lang, string device, SceneGeometry g, int score)[]
            {
                ("fr", "phone", SceneGeometry.IPhone17ProMax, 1850),
                ("fr", "phone", SceneGeometry.IPhone17ProMax, 3500),
                ("fr", "small", new SceneGeometry(750, 1334, 2f, 20f * 2f, 0f), 4960),
                ("ja", "phone", SceneGeometry.IPhone17ProMax, 1850),
                ("de", "tablet", SceneGeometry.AndroidTablet10, 900),
            };
            try
            {
                foreach (var c in cases)
                {
                    var app = BootShowcase(c.lang, Theme.DefaultId, null, c.g);
                    app.Show(app.CreateGame(GameLaunch.ForDaily()), fade: false);
                    Run(1.0f);
                    app.Game.QaForceGameOver(c.score, 6, 18);
                    Run(3.0f);
                    var path = ShotTo(app.Camera, Path.GetFullPath($"Logs/captures/ranking/{c.lang}_{c.device}_{c.score}.png"),
                        c.g.PixelWidth, c.g.PixelHeight);
                    Debug.Log("[Capture] " + path);
                }
            }
            finally { TeardownShot(); }
        }
    }
}
