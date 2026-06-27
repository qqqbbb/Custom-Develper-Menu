using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;
using System.IO;
using System.Reflection;

namespace Custom_Develper_Menu
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    [BepInDependency("com.snmodding.nautilus")]
    public class Main : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "qqqbbb.Subnautica.CustomDeveloperMenu";
        public const string PLUGIN_NAME = "Custom Developer Menu";
        public const string PLUGIN_VERSION = "1.0.0";

        public new static ManualLogSource logger { get; private set; }

        private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();
        public static bool devMenuModLoaded;
        //static string configPath = Paths.ConfigPath + Path.DirectorySeparatorChar + PLUGIN_NAME + Path.DirectorySeparatorChar + "Config.cfg";

        public static Config config = new Config();


        private void Awake()
        {
            logger = base.Logger;

            Harmony.CreateAndPatchAll(Assembly, $"{PLUGIN_GUID}");
            logger.LogInfo($"Plugin {PLUGIN_NAME} is loaded");
            //logger.LogDebug("Awake config JsonFilePath " + configMain.JsonFilePath);
        }

        private void Start()
        {
            config.Load();
            devMenuModLoaded = Chainloader.PluginInfos.ContainsKey("aedenthorn.DeveloperMenu");
            WaitScreenHandler.RegisterLateLoadTask(PLUGIN_NAME, task => LoadedGameSetup());
            SaveUtils.RegisterOnQuitEvent(Patches.CleanUp);
            //logger.LogDebug("Start config JsonFilePath " + configMain.JsonFilePath);
        }

        private void LoadedGameSetup()
        {
            if (devMenuModLoaded)
            {
                BasicText message = new BasicText();
                message.ShowMessage($"You should not use {PLUGIN_NAME} mod with Developer Menu mod", 10);
            }
        }



    }
}