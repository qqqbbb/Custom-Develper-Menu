using BepInEx;
using Nautilus.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Custom_Develper_Menu
{
    public class Config : JsonFile
    {
        public Config()
        {
        }

        string ConfigPath => Paths.ConfigPath + Path.DirectorySeparatorChar + Main.PLUGIN_NAME;
        public override string JsonFilePath => ConfigPath + Path.DirectorySeparatorChar + "config.json";

        public List<string> commands = new List<string> { "bobthebuilder", "clearinventory", "creative", "cyclopsupgrades", "day", "destroycyclops", "ency all", "exosuitarms", "exosuitupgrades", "explodeship", "fastbuild", "fastscan", "fastswim", "fasthatch", "fastgrow", "filterfast", "fly", "fog", "freecam", "freedom", "ghost", "hardcore", "instagib", "invisible", "kill", "night", "noblueprints", "nocost", "nodamage", "noenergy", "nopressure", "noshadows", "nosurvival", "oxygen", "pdalog all", "radiation", "restorecyclops", "schedule", "seamothupgrades", "shotgun", "showresources", "stopphototour", "survival", "target", "tooltipdebug", "unlock all", "unlockdoors", "vehicleupgrades", "warpforward" };

        public List<string> items = new List<string> { "Constructor", "PrecursorIonCrystal", "Tank", "Fins" };

        public Dictionary<string, Dictionary<string, Vector3>> teleportLocations = new Dictionary<string, Dictionary<string, Vector3>>
        {
            {"Cuddlefish eggs", new Dictionary<string, Vector3>{
                {"Deep Grand Reef base", new Vector3(-642, -505, -943) },
                {"Dunes", new Vector3(-1500, -414, 500) },
                {"Lost River cache", new Vector3(-1124, -684, -694) },
                {"Mushroom Forest east", new Vector3(711, -225, 530) },
                {"Mushroom Forest west", new Vector3(-867, -147, 597) },
            }},
            {"Juvenile Sea Emperors", new Dictionary<string, Vector3>{
                {"Juvenile Sea Emperor 1", new Vector3 (-250.4f, -102.6f, 1197.6f) },
                {"Juvenile Sea Emperor 2", new Vector3(291.2f, -68.8f, -1283.2f)},
                {"Juvenile Sea Emperor 3", new Vector3 (1284.8f, -208.8f, 1123.2f)},
                {"Juvenile Sea Emperor 4", new Vector3 (-1404.8f, -114.4f, 74.4f)},
                {"Juvenile Sea Emperor 5", new Vector3 (-1048.8f, -107.2f, -1098.4f)},
            }},
        };
    }
}
