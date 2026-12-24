using R2API;
using Summit;
using RoR2;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ClayMen;

namespace Summit
{
    public class ClayMenCompat
    {
        public static void AddEnemies()
        {
            if (Summit.toggleClayMen.Value)
            {
                if (!IsInStageList(Summit.RegularSceneName)) //checking if the stage isn't already in the stage list to avoid adding an extra spawn card
                {
                    DirectorAPI.Helpers.AddNewMonsterToStage(ClayMen.ClayMenContent.ClayManCard, false, DirectorAPI.Stage.Custom, Summit.RegularSceneName);
                    //Log.Info("Clay Man added to Hollow Crest's spawn pool.");
                }
                DirectorAPI.Helpers.RemoveExistingMonsterFromStage(DirectorAPI.Helpers.MonsterNames.Imp, DirectorAPI.Stage.Custom, Summit.RegularSceneName);
                //Log.Info("Imps removed from Hollow Crest's spawn pool.");
            }
        }

        //StageSpawnInfo is a class without an Equals override, so StageList.Contains never matches a new instance
        private static bool IsInStageList(string sceneName)
        {
            foreach (var spawnInfo in ClayMenPlugin.StageList)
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