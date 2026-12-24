using R2API;
using Summit;
using RoR2;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AncientWisp;

namespace Summit
{
    public class AncientWispCompat
    {
        public static void AddEnemies()
        {
            if (Summit.toggleAncientWisp.Value && !IsInStageList(Summit.RegularSceneName)) //checking if the stage isn't already in the stage list to avoid adding an extra spawn card
            {
                DirectorAPI.Helpers.AddNewMonsterToStage(AncientWisp.AWContent.AncientWispCard, false, DirectorAPI.Stage.Custom, Summit.RegularSceneName);
                //Log.Info("Ancient Wisp added to Hollow Crest's spawn pool.");
            }
            if (Summit.toggleAncientWisp.Value && !IsInStageList(Summit.SnowySceneName))
            {
                DirectorAPI.Helpers.AddNewMonsterToStage(AncientWisp.AWContent.AncientWispCard, false, DirectorAPI.Stage.Custom, Summit.SnowySceneName);
                //Log.Info("Ancient Wisp added to Frozen Crest's spawn pool.");
            }
            if (Summit.toggleAncientWisp.Value && !IsInStageList(Summit.SimuSceneName))
            {
                DirectorAPI.Helpers.AddNewMonsterToStage(AncientWisp.AWContent.AncientWispCard, false, DirectorAPI.Stage.Custom, Summit.SimuSceneName);
                //Log.Info("Ancient Wisp added to Hollow Crest's Simulacrum spawn pool.");
            }
        }

        //StageSpawnInfo is a class without an Equals override, so StageList.Contains never matches a new instance
        private static bool IsInStageList(string sceneName)
        {
            foreach (var spawnInfo in AncientWispPlugin.StageList)
            {
                if (spawnInfo.GetStageName() == sceneName)
                {
                    return true;
                }
            }
            return false;
        }
    }
}