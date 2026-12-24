using R2API;
using Summit;
using RoR2;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ArchaicWisp;

namespace Summit
{
    public class ArchaicWispCompat
    {
        public static void AddEnemies()
        {
            if (Summit.toggleArchaicWisp.Value)
            {
                if (!IsInStageList(Summit.RegularSceneName)) //checking if the stage isn't already in the stage list to avoid adding an extra spawn card
                {
                    DirectorAPI.Helpers.AddNewMonsterToStage(ArchaicWisp.ArchaicWispContent.ArchaicWispCard, false, DirectorAPI.Stage.Custom, Summit.RegularSceneName);
                    //Log.Info("Archaic Wisp added to Hollow Crest's spawn pool.");
                }
                DirectorAPI.Helpers.RemoveExistingMonsterFromStage(DirectorAPI.Helpers.MonsterNames.GreaterWisp, DirectorAPI.Stage.Custom, Summit.RegularSceneName);
                //Log.Info("Greater Wisps removed from Hollow Crest's spawn pool.");
            }
            if (Summit.toggleArchaicWisp.Value)
            {
                if (!IsInStageList(Summit.SnowySceneName))
                {
                    DirectorAPI.Helpers.AddNewMonsterToStage(ArchaicWisp.ArchaicWispContent.ArchaicWispCard, false, DirectorAPI.Stage.Custom, Summit.SnowySceneName);
                    //Log.Info("Archaic Wisp added to Frozen Crest's spawn pool.");
                }
                DirectorAPI.Helpers.RemoveExistingMonsterFromStage(DirectorAPI.Helpers.MonsterNames.GreaterWisp, DirectorAPI.Stage.Custom, Summit.SnowySceneName);
                //Log.Info("Greater Wisps removed from Frozen Crest's spawn pool.");
            }
            if (Summit.toggleArchaicWisp.Value)
            {
                if (!IsInStageList(Summit.SimuSceneName))
                {
                    DirectorAPI.Helpers.AddNewMonsterToStage(ArchaicWisp.ArchaicWispContent.ArchaicWispCard, false, DirectorAPI.Stage.Custom, Summit.SimuSceneName);
                    //Log.Info("Archaic Wisp added to Hollow Crest's Simulacrum spawn pool.");
                }
                DirectorAPI.Helpers.RemoveExistingMonsterFromStage(DirectorAPI.Helpers.MonsterNames.GreaterWisp, DirectorAPI.Stage.Custom, Summit.SimuSceneName);
                //Log.Info("Greater Wisps removed from Hollow Crest's Simulacrum spawn pool.");
            }
        }

        //StageSpawnInfo is a class without an Equals override, so StageList.Contains never matches a new instance
        private static bool IsInStageList(string sceneName)
        {
            foreach (var spawnInfo in ArchaicWispPlugin.StageList)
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