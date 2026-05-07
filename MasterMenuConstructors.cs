using MenuChanger;
using MenuChanger.MenuElements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterNMSPC
{
    internal class OrdinairyMenuConstructor : ModeMenuConstructor
    {
        public override void OnEnterMainMenu(MenuPage modeMenu)
        {
            Master.saveSettings.SaveStateMasterType = 0;
        }

        public override void OnExitMainMenu()
        {
            
        }

        public override bool TryGetModeButton(MenuPage modeMenu, out BigButton button)
        {
            button = new BigButton(modeMenu, Master.SpriteManager.GetSprite("hklevel1"), "Oridinairy", "One mask. Enemies have the same hp.");
            button.OnClick += () => StartGame();
            return true;
        }

        private static void StartGame()
        {
            MenuChangerMod.HideAllMenuPages();
            Master.saveSettings.SaveStateMasterType = 1;

            UIManager.instance.ContinueGame();
            GameManager.instance.ContinueGame();
        }
    }

    internal class HarderMenuConstructor : ModeMenuConstructor
    {
        public override void OnEnterMainMenu(MenuPage modeMenu)
        {
            Master.saveSettings.SaveStateMasterType = 0;
        }

        public override void OnExitMainMenu()
        {

        }

        public override bool TryGetModeButton(MenuPage modeMenu, out BigButton button)
        {
            button = new BigButton(modeMenu, Master.SpriteManager.GetSprite("hklevel2"), "Harder", "One mask.Enemies have *2 the hp");
            button.OnClick += () => StartGame();
            return true;
        }

        private static void StartGame()
        {
            MenuChangerMod.HideAllMenuPages();
            Master.saveSettings.SaveStateMasterType = 2;

            UIManager.instance.ContinueGame();
            GameManager.instance.ContinueGame();
        }
    }

    internal class GraveBoundMenuConstructor : ModeMenuConstructor
    {
        public override void OnEnterMainMenu(MenuPage modeMenu)
        {
            Master.saveSettings.SaveStateMasterType = 0;
        }
        public override void OnExitMainMenu()
        {
        }
        public override bool TryGetModeButton(MenuPage modeMenu, out BigButton button)
        {
            button = new BigButton(modeMenu, Master.SpriteManager.GetSprite("hklevel3"), "Gravebound", "One mask/life. Enemies have *4 the hp.");
            button.OnClick += () => StartGame();
            return true;
        }
        private static void StartGame()
        {
            MenuChangerMod.HideAllMenuPages();
            Master.saveSettings.SaveStateMasterType = 3;

            UIManager.instance.ContinueGame();
            GameManager.instance.ContinueGame();
            PlayerData.instance.permadeathMode = 1;
        }
    }
}
