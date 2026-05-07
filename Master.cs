using Modding;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UObject = UnityEngine.Object;
using MenuChanger;
using UnityEngine.SceneManagement;
using Modding.Utils;
using ItemChanger.Internal;
using System.ComponentModel.Design.Serialization;
using System.EnterpriseServices;
using GlobalEnums;
using System.Reflection;

namespace MasterNMSPC
{
    public class Master : Mod, ILocalSettings<SaveStateSettings>
    {
        #region SaveSettings definitions

        public static SaveStateSettings saveSettings { get; set; } = new SaveStateSettings();
        public void OnLoadLocal(SaveStateSettings s) => saveSettings = s;
        public SaveStateSettings OnSaveLocal() => saveSettings;

        #endregion

        #region DataDefinitions

        internal static Master Instance;

        public static SpriteManager SpriteManager { get; private set; }

        public static Assembly Assembly { get; } = typeof(Master).Assembly;

        #endregion

        //public override List<ValueTuple<string, string>> GetPreloadNames()
        //{
        //    return new List<ValueTuple<string, string>>
        //    {
        //        new ValueTuple<string, string>("White_Palace_18", "White Palace Fly")
        //    };
        //}

        #region LocalModDefinitions

        public Master() : base("Master")
        {
            Instance = this;
        }

        public override string GetVersion() => "1.0.0.0";

        #endregion

        #region SaveState Data

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            Log("Initializing");

            Instance = this;

            ModeMenu.AddMode(new OrdinairyMenuConstructor());
            ModeMenu.AddMode(new HarderMenuConstructor());
            ModeMenu.AddMode(new GraveBoundMenuConstructor());

            SpriteManager = new (Assembly, "Master.Resources.");

            On.HeroController.FixedUpdate += CheckAndSetHealth;
            On.GameManager.OnNextLevelReady += SetEnemyHP;
            /*UnityEngine.SceneManagement.SceneManager.activeSceneChanged += CheckForEnemiesAndAddHP;
            On.HeroController.Attack += FirstTimeCFEAAHP;*/

            Log("Initialized");
        }

        public void CheckAndSetHealth(On.HeroController.orig_FixedUpdate orig, HeroController self)
        {
            if (saveSettings.SaveStateMasterType == 1|| saveSettings.SaveStateMasterType == 2 || saveSettings.SaveStateMasterType == 3) {

                if (PlayerData.instance.health != 1)
                {
                    PlayerData.instance.health = 1;
                }

                if (PlayerData.instance.CurrentMaxHealth != 1)
                {
                    PlayerData.instance.maxHealth = 1;
                }
            }

            orig(self);
        }
        /*
        public void CheckForEnemiesAndAddHP(Scene oldActiveScene, Scene newActiveScene/*, LoadSceneMode mode)
        {
            if (saveSettings.SaveStateMasterType == 1 || saveSettings.SaveStateMasterType == 0) return;

            if (saveSettings.SaveStateMasterType == 2)
            {
                foreach (GameObject scene in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    foreach (HealthManager hm in scene.GetComponentsInChildren<HealthManager>(true))
                    {
                        hm.hp = hm.hp * 2;
                    }
                }
            }
            else if (saveSettings.SaveStateMasterType == 3)
            {
                foreach (GameObject scene in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    foreach (HealthManager hm in scene.GetComponentsInChildren<HealthManager>(true))
                    {
                        hm.hp = hm.hp * 4;
                    }
                }
            }


        }

        public void FirstTimeCFEAAHP(On.HeroController.orig_Attack orig, HeroController self, AttackDirection attackDir)
        {
            orig(self, attackDir);
            // == true is just for the check :)
            if (saveSettings.AttackEnemyHPSet == true) return;

            if (saveSettings.SaveStateMasterType == 2 || saveSettings.SaveStateMasterType == 3)
            {
                if (saveSettings.SaveStateMasterType == 2)
                {
                    foreach (GameObject scene in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                    {
                        foreach (HealthManager hm in scene.GetComponentsInChildren<HealthManager>(true))
                        {
                            hm.hp = hm.hp * 2;
                        }
                    }
                }

                else if (saveSettings.SaveStateMasterType == 3)
                {
                    foreach (GameObject scene in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                    {
                        foreach (HealthManager hm in scene.GetComponentsInChildren<HealthManager>(true))
                        {
                            hm.hp = hm.hp * 4;
                        }
                    }
                }
            }

            saveSettings.AttackEnemyHPSet = true;

            //ModHooks.HeroUpdateHook -= FirstTimeCFEAAHP;
        }*/

        private void SetEnemyHP(On.GameManager.orig_OnNextLevelReady orig, GameManager self)
        {
            orig(self);

            if (saveSettings.SaveStateMasterType == 1 || saveSettings.SaveStateMasterType == 0) return;

            if (saveSettings.SaveStateMasterType == 2)
            {
                foreach (GameObject scene in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    foreach (HealthManager hm in scene.GetComponentsInChildren<HealthManager>(true))
                    {
                        hm.hp = hm.hp * 2;
                    }
                }
            }
            else if (saveSettings.SaveStateMasterType == 3)
            {
                foreach (GameObject scene in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    foreach (HealthManager hm in scene.GetComponentsInChildren<HealthManager>(true))
                    {
                        hm.hp = hm.hp * 4;
                    }
                }
            }
        }

        #endregion
    }
}