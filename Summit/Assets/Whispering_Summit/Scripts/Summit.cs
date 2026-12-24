using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HG;
using R2API;
using R2API.AddressReferencedAssets;
using R2API.Utils;
using RoR2;
using On.RoR2;
using RoR2.ContentManagement;
using RoR2BepInExPack.GameAssetPaths;
using RoR2BepInExPack.GameAssetPathsBetter;
using Summit.Content;
using Summit.ModChecks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Diagnostics;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using static Summit.ModChecks.IsClayMen;
//Copied from a private Unity project I use for testing maps copied from Ancient Observatory copied from Wetland Downpour copied from Fogbound Lagoon copied from Nuketown


#pragma warning disable CS0618 // Type or member is obsolete
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618 // Type or member is obsolete
[assembly: HG.Reflection.SearchableAttribute.OptIn]

namespace Summit
{
    [BepInPlugin(GUID, Name, Version)]
    public class Summit : BaseUnityPlugin
    {
        public const string Author = "wormsworms";

        public const string Name = "Hollow_Summit";

        public const string Version = "1.1.2";

        public const string GUID = Author + "." + Name;

        public const string RegularSceneName = "hollowsummit_wormsworms";

        public const string SnowySceneName = "hollowsummitnight_wormsworms";

        public const string SimuSceneName = "itsummit_wormsworms";

        public static Summit instance;

        public static ConfigEntry<bool> enableRegular;
        public static ConfigEntry<bool> enableVariant;
        public static ConfigEntry<bool> loopExclusiveVariant;
        public static ConfigEntry<bool> swapVariantPlaces;
        public static ConfigEntry<bool> enableSimulacrum;
        public static ConfigEntry<bool> simulacrumStage1;
        public static ConfigEntry<bool> toggleAncientWisp;
        public static ConfigEntry<bool> toggleArchaicWisp;
        public static ConfigEntry<bool> toggleClayMen;
        public static ConfigEntry<bool> toggleLynxTotems;
        public static ConfigEntry<bool> toggleIfrit;
        public static ConfigEntry<bool> toggleIotaConstructs;
        public static ConfigEntry<bool> toggleDeltaConstructs;

        private void Awake()
        {
            instance = this;

            Log.Init(Logger);

            ConfigSetup();

            ContentManager.collectContentPackProviders += GiveToRoR2OurContentPackProviders;

            RoR2.Language.collectLanguageRootFolders += CollectLanguageRootFolders;

            RoR2.RoR2Application.onLoadFinished += AddModdedEnemies;

            SceneManager.sceneLoaded += SceneSetup;

            RoR2.Run.onRunStartGlobal += InitializeBazaarSeerValues;

            On.RoR2.Run.PickNextStageScene += SwapBazaarFilters;

        }

        public void InitializeBazaarSeerValues(RoR2.Run run)
        {
            //filtering variants out of bazaar manually to prevent them appearing when they should not. vanilla does not do this
            if (Summit.enableRegular.Value && Summit.enableVariant.Value && Summit.loopExclusiveVariant.Value && !Summit.swapVariantPlaces.Value)
            {
                RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).filterOutOfBazaar = false;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).filterOutOfBazaar = true;
            }
            else if (Summit.enableRegular.Value && Summit.enableVariant.Value && Summit.loopExclusiveVariant.Value && Summit.swapVariantPlaces.Value)
            {
                RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).filterOutOfBazaar = true;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).filterOutOfBazaar = false;
            }
            else
            {
                //neither stage depends on looping here, so each one should be in the bazaar only if it's enabled
                RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).filterOutOfBazaar = !Summit.enableRegular.Value;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).filterOutOfBazaar = !Summit.enableVariant.Value;
            }

            var dlc3 = Addressables.LoadAssetAsync<RoR2.ExpansionManagement.ExpansionDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3.DLC3_asset).WaitForCompletion();
            var dlc2 = Addressables.LoadAssetAsync<RoR2.ExpansionManagement.ExpansionDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Common.DLC2_asset).WaitForCompletion();

            /*
            //Swap boss music if DLC2 is enabled
            if (RoR2.Run.instance.IsExpansionEnabled(dlc2))
            {
                var newBossMusic = Addressables.LoadAssetAsync<RoR2.MusicTrackDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Common.muSong_HelminthBoss_asset).WaitForCompletion();
                RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).bossTrack = newBossMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).bossTrack = newBossMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SimuSceneName).bossTrack = newBossMusic;
            }
            else
            {
                var regularBossMusic = Addressables.LoadAssetAsync<RoR2.MusicTrackDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_MusicTrackDefs.muSong16_asset).WaitForCompletion();
                RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).bossTrack = regularBossMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).bossTrack = regularBossMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SimuSceneName).bossTrack = regularBossMusic;
            }

            //Swap stage music if DLC3 is enabled
            if (RoR2.Run.instance.IsExpansionEnabled(dlc3))
            {
                var newMusic = Addressables.LoadAssetAsync<RoR2.MusicTrackDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3.muGameplayDLC3_01_SH_Map_asset).WaitForCompletion();
                RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).mainTrack = newMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).mainTrack = newMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SimuSceneName).mainTrack = newMusic;
            }
            else
            {
                var regularMusic = Addressables.LoadAssetAsync<RoR2.MusicTrackDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_MusicTrackDefs.muGameplayBase_09_asset).WaitForCompletion();
                RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).mainTrack = regularMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).mainTrack = regularMusic;
                RoR2.SceneCatalog.GetSceneDefFromSceneName(SimuSceneName).mainTrack = regularMusic;
            }
            */

        }

        public void SwapBazaarFilters(On.RoR2.Run.orig_PickNextStageScene orig, RoR2.Run self, WeightedSelection<RoR2.SceneDef> choices)
        {
            orig.Invoke(self, choices);

            if (Summit.enableRegular.Value && Summit.enableVariant.Value && Summit.loopExclusiveVariant.Value && !Summit.swapVariantPlaces.Value)
            {
                //swap bazaar values after clearing 5 stages
                if (RoR2.Run.instance.stageClearCount >= 5 && RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).filterOutOfBazaar != true)
                {
                    RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).filterOutOfBazaar = true;
                    RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).filterOutOfBazaar = false;
                    Log.Debug("Swapped bazaar filter-out values (hollow TRUE, frozen FALSE)");
                }
            }
            else if ((Summit.enableRegular.Value && Summit.enableVariant.Value && Summit.loopExclusiveVariant.Value && Summit.swapVariantPlaces.Value))
            {
                if (RoR2.Run.instance.stageClearCount >= 5 && RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).filterOutOfBazaar != true)
                {
                    RoR2.SceneCatalog.GetSceneDefFromSceneName(RegularSceneName).filterOutOfBazaar = false;
                    RoR2.SceneCatalog.GetSceneDefFromSceneName(SnowySceneName).filterOutOfBazaar = true;
                    Log.Debug("Swapped bazaar filter-out values (hollow FALSE, frozen TRUE. my favoritest movie is forozen i love ana and els a)");
                }
            }
        }



        public static void AddModdedEnemies()
        {
            if (IsEnemiesReturns.enabled)
            {
                EnemiesReturnsCompat.AddEnemies(); //Lynx Totem
            }

            if (IsSandswept.enabled)
            {
                SandsweptCompat.AddEnemies(); //Delta Construct
            }

            if (IsAncientWisp.enabled)
            {
                AncientWispCompat.AddEnemies();
            }

            if (IsArchaicWisp.enabled)
            {
                ArchaicWispCompat.AddEnemies();
            }

            if (IsClayMen.enabled)
            {
                ClayMenCompat.AddEnemies();
            }

            if (IsRecoveredAndReformed.enabled || IsRecoveredAndReformedStripped.enabled)
            {
                RecoveredAndReformedCompat.AddEnemies(); //Iota Construct
            }
        }

        private void Destroy()
        {
            RoR2.Language.collectLanguageRootFolders -= CollectLanguageRootFolders;
        }

        private static void GiveToRoR2OurContentPackProviders(ContentManager.AddContentPackProviderDelegate addContentPackProvider)
        {
            addContentPackProvider(new ContentProvider());
        }

        public void CollectLanguageRootFolders(List<string> folders)
        {
            folders.Add(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(base.Info.Location), "Language"));
            folders.Add(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(base.Info.Location), "Plugins/Language"));
        }

        private void SceneSetup(Scene newScene, LoadSceneMode loadSceneMode)
        {
            if (newScene.name == RegularSceneName || newScene.name == SnowySceneName || newScene.name == SimuSceneName)
            {

                Transform ruinsHolder = GameObject.Find("Ruins n Stuff").transform;
                for (int i = 0; i < ruinsHolder.childCount; i++)
                {
                    if (ruinsHolder.GetChild(i).gameObject.name.Contains("Xi Construct"))
                    {
                        ruinsHolder.GetChild(i).GetChild(0).GetChild(1).gameObject.SetActive(false); // disabling point lights attached to fallen xi constructs
                    }
                }
            }

            if (newScene.name == SnowySceneName)
            {

                Transform treeHolder = GameObject.Find("Trees").transform;
                for (int i = 0; i < treeHolder.childCount; i++)
                {
                    if (treeHolder.GetChild(i).GetChild(0).gameObject.name.Contains("NestBranch"))
                    {
                        treeHolder.GetChild(i).GetChild(0).GetChild(0).GetChild(0).gameObject.layer = 11; // setting layer for branches from Default to World
                    }
                }
            }

            if (newScene.name == RegularSceneName || newScene.name == SnowySceneName)
            {
                ArtifactTeleporterSetup(); // deleting unneeded objects from Sky Meadow artifact teleporter prefab
                
                GameObject moonMesh = GameObject.Find("ShatteredMoonMesh");
                moonMesh.layer = 9; // moving this to the NoCollision layer so the "Moon Light" in the stage can illuminate it
                GameObject moonHolder = GameObject.Find("MoonHolder");
                moonHolder.transform.localScale = Vector3.one * 1.5f; // upscaling the moon
                GameObject donut = GameObject.Find("AtmosphereDonut");
                donut.SetActive(false); //removing halation (becomes offset and looks kinda bad when the moon is upscaled)
                GameObject moonPrefab = GameObject.Find("SM_SkyboxPrefab(Clone)");

                //both loops destroy clouds/particles attached to the moon prefab
                for (int i = 0; i < moonHolder.transform.childCount; i++)
                {
                    if (moonHolder.transform.GetChild(i).gameObject.name.Contains("Cloud"))
                    {
                        UnityEngine.Object.Destroy(moonHolder.transform.GetChild(i).gameObject); // destroy clouds
                    }
                }
                for (int i = 0; i < moonPrefab.transform.childCount; i++)
                {
                    if (moonPrefab.transform.GetChild(i).gameObject.name.Contains("Cloud") || moonPrefab.transform.GetChild(i).gameObject.name.Contains("SmallStars"))
                    {
                        UnityEngine.Object.Destroy(moonPrefab.transform.GetChild(i).gameObject); // destroy clouds or stars
                    }
                }


            }
        }

        // Instantiate Artifact Portal doesn't include props, and some artifact portal props aren't available as prefabs, so instead I just add the prefab with the teleporter + sky meadow island
        // and hide the objects I don't want
        public void ArtifactTeleporterSetup()
        {
            string[] islandObjectNames =
                { "MS_FloatingIsland1", "Final Zone/Grass", "ChainlinkSet", "ChainlinkSet (1)", "ChainlinkSet (2)", "ChainlinkSet (3)", "TP Area Holder/MiscProps",
                "LShapeScaffolding", "StaircaseScaffolding", "Formula/spmSMGrassSmallCluster", "Formula/spmSMGrassSmallCluster (1)", "Formula/spmSMGrassSmallCluster (2)",
                "Formula/spmSMFruitPlant", "PortalDialer/spmSMGrassSmallCluster (3)", "PortalDialer/spmSMGrassSmallCluster (4)",
                "PortalDialerButton 1", "PortalDialerButton 2", "PortalDialerButton 3", "PortalDialerButton 4", "PortalDialerButton 5", "PortalDialerButton 6", "PortalDialerButton 7",
                "PortalDialerButton 8", "PortalDialerButton 9", "PortalDialer", "Final Zone/MiscProps"
                };

            //Deactivate and/or destroy objects
            foreach (string objectName in islandObjectNames)
            {
                if (GameObject.Find(objectName) != null)
                {
                    //GameObject.Find(objectName).SetActive(false);
                    UnityEngine.Object.Destroy(GameObject.Find(objectName));
                }
            }
            
            Material metalMat = SummitContent.MetalMaterial;

            GameObject powerlineHolder1 = GameObject.Find("Final Zone/PowerLines");
            string[] miscMetalItems = { "mega teleporter/PowerLine, Huge", "Powerline/SM_PowerLine(Clone)", "Generator 1/SM_PowerLineGenerator(Clone)",
                "FW_CellTowerSnowy(Clone)/HumanLargeCellTowerMesh", "Generator 2/SM_PowerLineGenerator(Clone)", "PowerCoil, 1/PowerLine1 (1)", "LOP_ArtifactLaptop(Clone)/FW_Crate" };

            for (int i = 0; i < powerlineHolder1.transform.childCount; i++)
            {
                if (powerlineHolder1.transform.GetChild(i).name.Contains("PowerLine"))
                {
                    powerlineHolder1.transform.GetChild(i).TryGetComponent(out MeshRenderer childMeshRenderer);
                    childMeshRenderer.material = metalMat;
                }
            }
            foreach (string objectName in miscMetalItems)
            {
                if (GameObject.Find(objectName) != null)
                {
                    GameObject.Find(objectName).TryGetComponent(out MeshRenderer meshRenderer);
                    meshRenderer.material = metalMat;
                }
            }
        }

        private void ConfigSetup()
        {
            enableRegular =
                base.Config.Bind<bool>("00 - Hollow Summit",
                                       "Enable Hollow Summit",
                                       true,
                                       "If true, Hollow Summit can appear in runs.");
            enableVariant =
                base.Config.Bind<bool>("01 - Frozen Summit",
                                       "Enable Frozen Summit",
                                       true,
                                       "If true, Frozen Summit can appear in runs. If Hollow Summit is disabled, the Loop Variant and Swap Places values are ignored and Frozen Summit can appear at any time, effectively replacing it.");
            loopExclusiveVariant =
                base.Config.Bind<bool>("01 - Frozen Summit",
                                       "Loop Variant",
                                       true,
                                       "If true, Frozen Summit replaces Hollow Summit after looping. If false, it can appear at any time (both variants will have their weight halved to prevent making Summit more common than other stages).");
            swapVariantPlaces =
                base.Config.Bind<bool>("01 - Frozen Summit",
                                       "Swap Places with Hollow Summit",
                                       false,
                                       "If true, Frozen Summit will appear before looping and Hollow Summit will replace it after looping.");
            enableSimulacrum =
                base.Config.Bind<bool>("02 - Simulacrum Variant",
                                       "Enable Simulacrum Variant",
                                       true,
                                       "If true, Hollow Summit can appear in the Simulacrum.");
            simulacrumStage1 =
                base.Config.Bind<bool>("02 - Simulacrum Variant",
                                       "Enable Simulacrum Variant on Stage 1",
                                       true,
                                       "If true, Hollow Summit can appear as the first stage in the Simulacrum. If false, it can only appear on Stage 2 or higher, like Commencement.");
            toggleAncientWisp =
                base.Config.Bind<bool>("03 - Modded Enemies - Ancient Wisp",
                                       "Enable Ancient Wisps",
                                       true,
                                       "If true, Ancient Wisps can appear in Hollow Summit and Frozen Summit.");
            toggleArchaicWisp =
                base.Config.Bind<bool>("04 - Modded Enemies - Archaic Wisp",
                                       "Enable Archaic Wisps",
                                       true,
                                       "If true, Archaic Wisps can appear in Hollow Summit and Frozen Summit (replaces Greater Wisps).");
            toggleClayMen =
                base.Config.Bind<bool>("05 - Modded Enemies - Clay Men",
                                       "Enable Clay Men",
                                       true,
                                       "If true, Clay Men can appear in Hollow Summit (replaces Imps).");
            toggleLynxTotems =
                base.Config.Bind<bool>("06 - Modded Enemies - EnemiesReturns",
                                       "Enable Lynx Totems",
                                       true,
                                       "If true, Lynx Totems can appear in Hollow Summit.");
            toggleIfrit =
                base.Config.Bind<bool>("06 - Modded Enemies - EnemiesReturns",
                                       "Enable Ifrit",
                                       true,
                                       "If true, Ifrit can appear in Frozen Summit.");
            toggleIotaConstructs =
                base.Config.Bind<bool>("07 - Modded Enemies - RecoveredAndReformed",
                                       "Enable Iota Constructs",
                                       true,
                                       "If true, Iota Constructs can appear in Hollow Summit and Frozen Summit.");
            toggleDeltaConstructs =
                base.Config.Bind<bool>("08 - Modded Enemies - Sandswept",
                                       "Enable Delta Constructs",
                                       true,
                                       "If true, Delta Costructs can appear in Hollow Summit.");
        }




    }
}
