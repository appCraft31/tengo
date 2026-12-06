using System;
using System.IO;
using TenGo.Core;
using UnityEditor;
using UnityEngine;

namespace TenGo.Editor
{
    /// Écrit les sept classements du défi du jour (`Assets/Leaderboards/daily_0…6.lb`)
    /// au format du paquet Deployment d'Unity Gaming Services, à déployer depuis
    /// Window → Services → Deployment. La première remise à zéro de chacun
    /// (`ResetConfig.Start`) doit être dans le futur au moment du déploiement :
    /// relancer ce menu juste avant un premier déploiement.
    public static class DailyLeaderboardConfigs
    {
        public const string Folder = "Assets/Leaderboards";

        [MenuItem("TenGo/Classements du jour : écrire les .lb")]
        public static void Write()
        {
            Directory.CreateDirectory(Folder);
            DateTime now = DateTime.UtcNow;
            for (int slot = 0; slot < DailyRanking.Slots; slot++)
                File.WriteAllText(Path.Combine(Folder, DailyRanking.IdPrefix + slot + ".lb"), Json(slot, DailyRanking.FirstReset(slot, now)));
            AssetDatabase.Refresh();
            Debug.Log("[Classements] " + DailyRanking.Slots + " fichiers .lb écrits dans " + Folder);
        }

        public static string Json(int slot, DateTime firstResetUtc) =>
            "{\n" +
            "  \"$schema\": \"https://ugs-config-schemas.unity3d.com/v1/leaderboards.schema.json\",\n" +
            "  \"Name\": \"Defi du jour " + slot + "\",\n" +
            "  \"SortOrder\": \"desc\",\n" +
            "  \"UpdateType\": \"keepBest\",\n" +
            "  \"ResetConfig\": {\n" +
            "    \"Start\": \"" + firstResetUtc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'") + "\",\n" +
            "    \"Schedule\": \"@every 168h\",\n" +
            "    \"Archive\": false\n" +
            "  }\n" +
            "}\n";
    }
}
