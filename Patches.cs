using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;
using static ErrorMessage;

namespace Custom_Develper_Menu
{
    internal class Patches
    {
        static List<GameObject> playerBases = new List<GameObject>();
        static int teleportPosArraySize;
        static bool firstRun = true;
        static Dictionary<string, string> baseEntrances = new Dictionary<string, string> {
            {"BaseRoomHatch", "BaseCorridorHatch/ExitPoint" },
            {"BaseCorridorHatch", "ExitPoint" },
            {"BaseLargeRoomHatch", "BaseCorridorHatch/ExitPoint" },
            {"BaseLargeRoomHatchShort","BaseCorridorHatch/ExitPoint" },
            {"BaseCorridorIShapeHatchSide","ExitPoint" },
        };

        [HarmonyPatch(typeof(IngameMenu), "OnEnable")]
        class IngameMenu_OnEnable_Patch
        {
            static void Postfix(IngameMenu __instance)
            {
                if (__instance.developerMode == false)
                {
                    __instance.developerMode = true;
                    __instance.developerButton.gameObject.SetActive(true);
                }
            }
        }

        public static void CleanUp()
        {
            firstRun = true;
            playerBases.Clear();
        }

        [HarmonyPatch(typeof(SubRoot))]
        public static class SubRoot_Patch
        {
            [HarmonyPostfix, HarmonyPatch("Start")]
            static void Postfix(SubRoot __instance)
            {
                //AddDebug(" SubRoot Start " + __instance.name);
                if (__instance.isBase)
                {
                    playerBases.Add(__instance.gameObject);
                }
            }
            [HarmonyPrefix, HarmonyPatch("OnDestroy")]
            static void Prefix(SubRoot __instance)
            {
                if (__instance.isBase)
                {
                    //AddDebug(" SubRoot OnDestroy " + __instance.name);
                    playerBases.Remove(__instance.gameObject);
                }
            }
        }

        [HarmonyPatch(typeof(uGUI_DeveloperPanel))]
        class uGUI_DeveloperPanel_Patch
        {
            static int teleportIndex;
            static List<TeleportPosition> newTeleportPositions;
            static Vector3 yMinus2 = new Vector3(0, -2, 0);

            [HarmonyPrefix, HarmonyPatch("AddTabs")]
            public static bool AwakePrefix(uGUI_DeveloperPanel __instance)
            {
                if (Main.devMenuModLoaded)
                    return true;

                //Main.logger.LogDebug("uGUI_DeveloperPanel  tabs " + __instance.tabs.Count);
                AddCommandsTab(__instance);
                AddGiveTab(__instance);
                __instance.AddGraphicsTab();
                AddTeleportTab(__instance);
                __instance.AddPhotoToursTab();
                return false;
            }

            static void ShowTab(uGUI_DeveloperPanel devPanel, int tabIndex, bool show)
            {
                uGUI_DeveloperPanel.Tab tab = devPanel.tabs[tabIndex];
                tab.tab.SetActive(show);
            }

            static void AddCommandsTab(uGUI_DeveloperPanel devPanel)
            {
                int commandsIndex = devPanel.AddTab("Commands");
                foreach (string command in Main.config.commands)
                {
                    devPanel.AddConsoleCommandButton(commandsIndex, command, command, true);
                }
            }

            static void AddGiveTab(uGUI_DeveloperPanel devPanel)
            {
                int tabIndex = devPanel.AddTab("Give");
                devPanel.AddConsoleCommandButton(tabIndex, "spawn seamoth", "Seamoth", true);
                devPanel.AddConsoleCommandButton(tabIndex, "spawn exosuit", "Exosuit", true);
                devPanel.AddConsoleCommandButton(tabIndex, "sub cyclops", "Cyclops", true);
                devPanel.AddConsoleCommandButton(tabIndex, "tools", "Tools", true);
                devPanel.AddConsoleCommandButton(tabIndex, "precursorkeys", "Precursor Keys", true);
                devPanel.AddConsoleCommandButton(tabIndex, "eggs", "Eggs", true);

                foreach (string techtype in Main.config.items)
                    devPanel.AddConsoleCommandButton(tabIndex, $"item {techtype}", Language.main.Get(techtype), true);
            }

            static void AddTeleportTab(uGUI_DeveloperPanel devPanel)
            {
                newTeleportPositions = new List<TeleportPosition>();
                teleportIndex = devPanel.AddTab("Teleport");
                //List<TeleportPosition> defaultList = new List<TeleportPosition>(GotoConsoleCommand.main.data.locations);
                //defaultList.Sort((a, b) => a.name.CompareTo(b.name));
                if (firstRun)
                {
                    teleportPosArraySize = GotoConsoleCommand.main.data.locations.Length;
                    //Main.logger.LogDebug("AddTeleportTab last Teleport location " + GotoConsoleCommand.main.data.locations[teleportPosArraySize - 1].name);
                }
                AddPlayerBases(devPanel);
                AddAbandonedBases(devPanel);
                AddBiomes(devPanel);
                AddEscapePods(devPanel);
                AddPrecursor(devPanel);
                AddAurora(devPanel);
                AddWrecks(devPanel);
                //AddTeleportCategory(devPanel, "wreck", Language.main.Get("wreck"), true);
                AddTeleportCategory(devPanel, "scatter", "Scattered debris", true);
                //AddTeleportCategory(devPanel, "juvenile", Language.main.Get("SeaEmperorJuvenile"));
                AddCustomLocations(devPanel);
                if (firstRun == false)
                {
                    Array.Resize(ref GotoConsoleCommand.main.data.locations, teleportPosArraySize);
                    //Main.logger.LogDebug("AddTeleportTab Resize last Teleport location " + GotoConsoleCommand.main.data.locations[teleportPosArraySize - 1].name);
                }
                List<TeleportPosition> teleportPositions = new List<TeleportPosition>(GotoConsoleCommand.main.data.locations);
                teleportPositions.AddRange(newTeleportPositions);
                GotoConsoleCommand.main.data.locations = teleportPositions.ToArray();
                newTeleportPositions = null;
                //Main.logger.LogDebug($"AddTeleportTab Positions {GotoConsoleCommand.main.data.locations.Length}");
                firstRun = false;
            }

            private static void AddWrecks(uGUI_DeveloperPanel devPanel)
            {
                string wreck = Language.main.Get("Wreck").Replace(' ', '_');
                if (wreck == "Wreck")
                    wreck = "Wrecks";

                //Main.logger.LogDebug("Current Language " + Language.main.GetCurrentLanguage());
                List<TeleportPosition> list = new List<TeleportPosition> { };
                AddTeleportPosition("Blood_kelp_zone_wreck", new Vector3(-1206, -326, -394), list);// 8
                AddTeleportPosition("Bulb_zone_wreck", new Vector3(929, -196, 602), list);//3
                AddTeleportPosition("Dunes_wreck", new Vector3(-1445, -331, 721), list); // 6
                AddTeleportPosition("Grand_reef_wreck_1", new Vector3(-278, -268, -797), list);// 10
                AddTeleportPosition("Grand_reef_wreck_2", new Vector3(-899, -421, -1427), list);// 11
                AddTeleportPosition("Grassy_plateau_wreck_1", new Vector3(344, -92, 430), list);//1
                AddTeleportPosition("Grassy_plateau_wreck_2", new Vector3(-624, -67, -17), list);//2
                AddTeleportPosition("Grassy_plateau_wreck_3", new Vector3(-390, -122, 631), list);//12
                AddTeleportPosition("Grassy_plateau_wreck_4", new Vector3(-27, -90, -614), list);//13
                AddTeleportPosition("Grassy_plateau_wreck_5", new Vector3(-427, -106, -277), list);//14
                AddTeleportPosition("Kelp_forest_wreck_1", new Vector3(66, -27, 385), list);// 17
                AddTeleportPosition("Kelp_forest_wreck_2", new Vector3(-317, -77, 260), list);// 18
                AddTeleportPosition("Mountains_wreck_1", new Vector3(719, -372, 1191), list);// 5
                AddTeleportPosition("Mountains_wreck_2", new Vector3(1073, -272, 1348), list);// 19
                AddTeleportPosition("Mushroom_forest_wreck", new Vector3(-645, -95, 773), list);// 9
                AddTeleportPosition("Safe_shallows_wreck_1", new Vector3(-36, -26, -398), list);// 15
                AddTeleportPosition("Safe_shallows_wreck_2", new Vector3(391, -13, -192), list);// 16
                AddTeleportPosition("Sea_treader_path_wreck", new Vector3(-1159, -158, -741), list); // 7
                AddTeleportPosition("Sparse_reef_wreck", new Vector3(-798, -218, -715), list);// 20
                AddTeleportPosition("Underwater_islands_wreck", new Vector3(-88, -189, 860), list);// 4
                AddTeleportLocations(devPanel, list, wreck);
            }

            static void AddCustomLocations(uGUI_DeveloperPanel devPanel)
            {
                foreach (KeyValuePair<string, Dictionary<string, Vector3>> categoryKV in Main.config.teleportLocations)
                {
                    List<TeleportPosition> list = new List<TeleportPosition> { };
                    foreach (var kv in categoryKV.Value)
                    {
                        string name = kv.Key.Replace(' ', '_');
                        AddTeleportPosition(name, kv.Value, list);
                    }
                    AddTeleportLocations(devPanel, list, categoryKV.Key);
                }
            }

            static void AddTeleportLocations(uGUI_DeveloperPanel devPanel, List<TeleportPosition> locations, string name)
            {
                int tabIndex = devPanel.AddTab(name);
                ShowTab(devPanel, tabIndex, false);

                foreach (TeleportPosition tp in locations)
                {
                    devPanel.AddConsoleCommandButton(tabIndex, $"goto {tp.name}", tp.name, true);
                }
                UnityAction callback = delegate
                {
                    devPanel.SetVisibleTab(tabIndex);
                };
                string buttonName = name.Replace('_', ' ');
                devPanel.AddButton(teleportIndex, buttonName, callback);
            }

            static void AddPlayerBases(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> bases = new List<TeleportPosition> { };
                int baseIndex = 1;
                foreach (GameObject base_ in playerBases)
                {
                    Vector3 pos = GetBaseEntrancePos(base_);
                    if (pos == default)
                        continue;

                    AddTeleportPosition($"Player_base_{baseIndex}", pos, bases);
                    baseIndex++;
                }
                AddTeleportLocations(devPanel, bases, "Player_bases");
            }

            public static Vector3 GetBaseEntrancePos(GameObject base_)
            {
                List<Transform> cells = base_.transform.FindAllChildren("BaseCell(Clone)");
                //AddDebug("GetBaseEntrancePos cells " + cells.Count);
                foreach (Transform cell in cells)
                {
                    foreach (Transform piece in cell)
                    {
                        if (piece.name == "BaseMoonpool(Clone)")
                            return piece.position + yMinus2;

                        foreach (var kv in baseEntrances)
                        {
                            if (piece.name.StartsWith(kv.Key)) // some dont end with 'Clone'
                            {
                                //AddDebug("Base Entrance " + kv.Key);
                                Transform exitPoint = piece.Find(kv.Value);
                                if (exitPoint != null)
                                    return exitPoint.position;
                            }
                        }
                    }
                }
                //playerBases.Remove(base_);
                return default;
            }

            static void AddBiomes(uGUI_DeveloperPanel devPanel)
            {
                int tabIndex = devPanel.AddTab("Biomes");
                ShowTab(devPanel, tabIndex, false);
                UnityAction biomesCallback = delegate
                {
                    devPanel.SetVisibleTab(tabIndex);
                };
                devPanel.AddButton(teleportIndex, "Biomes", biomesCallback);
                List<TeleportPosition> biomesList = new List<TeleportPosition>(BiomeConsoleCommand.main.data.locations);
                biomesList.Sort((a, b) => a.name.CompareTo(b.name));
                foreach (TeleportPosition tp in biomesList)
                    devPanel.AddConsoleCommandButton(tabIndex, $"biome {tp.name}", tp.name, closePanel: true);
            }

            static void AddTeleportPosition(string name_, Vector3 pos, List<TeleportPosition> list)
            {
                //Main.logger.LogDebug($"AddTeleportPosition {name} {pos}");
                TeleportPosition teleportPosition = new TeleportPosition
                {
                    name = name_,
                    position = pos
                };
                list.Add(teleportPosition);
                newTeleportPositions.Add(teleportPosition);
            }

            static void AddPrecursor(uGUI_DeveloperPanel devPanel)
            {
                HashSet<string> facilityNames = new HashSet<string> { "underwaterislandsvent", "sparsereefvent", "prison", "mushroomforestvent", "mushroomforestteleporter", "mountainteleporter", "mountainsvent", "lostriverteleporter", "LostRiverBase", "LavaCastleBase", "kooshzoneteleporter", "incubator", "gunterminal", "gunmoonpool", "gun_inside", "gun_Elevator_Exit", "gun_Elevator_Enter", "gun", "grandreefvent", "dunesvent", "cragfieldteleporter", "antechamber" };

                List<TeleportPosition> facilities = new List<TeleportPosition> { };
                AddTeleportPosition("Blood_Kelp_cache", new Vector3(-631, -559, 1487), facilities);
                AddTeleportPosition("Deep_Sparse_Reef_cache", new Vector3(-889, -306, -813), facilities);
                AddTeleportPosition("Dunes_cache", new Vector3(-1223, -397, 1084), facilities);
                AddTeleportPosition("Lost_River_cache", new Vector3(-1121, -682, -680), facilities);

                foreach (TeleportPosition tp in GotoConsoleCommand.main.data.locations)
                {
                    if (facilityNames.Contains(tp.name))
                        facilities.Add(tp);
                }

                //facilities.Sort((a, b) => a.name.CompareTo(b.name));
                string alienStructure = Language.main.Get("PrecursorPrisonOutposts");
                if (alienStructure == "Alien Structure")
                    alienStructure = "Alien Structures";
                AddTeleportLocations(devPanel, facilities, alienStructure);
            }

            static void AddAurora(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> list = new List<TeleportPosition> { };
                AddTeleportPosition("Cargo_room", new Vector3(957, 13, 0), list);
                AddTeleportPosition("Engine_room", new Vector3(885, 3, -14), list);
                AddTeleportPosition("Entrance_1", new Vector3(1053, 7, 60), list);
                AddTeleportPosition("Entrance_2", new Vector3(1005, 38, 115), list);
                AddTeleportPosition("living_quarters", new Vector3(964, 12, -55), list);
                AddTeleportPosition("Prawn_suit_room", new Vector3(990, 4, -16), list);
                AddTeleportLocations(devPanel, list, "Aurora");
            }

            static void AddAbandonedBases(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> list = new List<TeleportPosition> { };
                AddTeleportPosition("Floating_Island_base", new Vector3(-756, 22, -1111), list);
                AddTeleportPosition("Floating_Island_observatory_1", new Vector3(-804, 79, -1053), list);
                AddTeleportPosition("Floating_Island_observatory_2", new Vector3(-707, 77, -1161), list);
                AddTeleportPosition("Deep_Grand_Reef_base", new Vector3(-650, -503, -951), list);
                AddTeleportPosition("Jellyshroom_Cave_base", new Vector3(114, -258, -372), list);
                AddTeleportLocations(devPanel, list, "Abandoned bases");
            }

            static void AddEscapePods(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> pods = new List<TeleportPosition> { };
                string escapePod = Language.main.Get("EscapePod").Replace(' ', '_');
                AddTeleportPosition($"Player_escape_pod", EscapePod.main.transform.position, pods);
                AddTeleportPosition($"{escapePod}_2", new Vector3(-485, -498, 1329), pods);
                AddTeleportPosition($"{escapePod}-3", new Vector3(-26, -19, 406), pods);
                AddTeleportPosition($"{escapePod}_4", new Vector3(716, 0, 156), pods);
                AddTeleportPosition($"{escapePod}_6", new Vector3(366, -107, 305), pods);
                AddTeleportPosition($"{escapePod}_7", new Vector3(-54, -179, -1032), pods);
                AddTeleportPosition($"{escapePod}_12", new Vector3(1122, -265, 562), pods);
                AddTeleportPosition($"{escapePod}_13", new Vector3(-923, -176, 503), pods);
                AddTeleportPosition($"{escapePod}_17", new Vector3(-508, -95, -60), pods);
                AddTeleportPosition($"{escapePod}_19", new Vector3(-814, -296, -871), pods);
                if (escapePod == "Escape_pod")
                    escapePod = "Escape pods";

                AddTeleportLocations(devPanel, pods, escapePod);
            }

            static void AddTeleportCategory(uGUI_DeveloperPanel devPanel, string oldName, string newName, bool sortNumerically = false)
            {
                //Main.logger.LogDebug($"AddTeleportCategory {oldName} {newName}");
                List<TeleportPosition> list = new List<TeleportPosition>();
                foreach (TeleportPosition tp in GotoConsoleCommand.main.data.locations)
                {
                    //Main.logger.LogDebug($"GotoConsoleCommand  locations {tp.name}");
                    if (tp.name.StartsWith(oldName))
                        list.Add(tp);
                }
                //oldList.RemoveAll(t => t?.name?.StartsWith(oldName) ?? false);

                if (sortNumerically)
                    list = list.OrderBy(s => int.Parse(Regex.Match(s.name, @"\d+").Value)).ToList();
                else
                    list.Sort((a, b) => a.name.CompareTo(b.name));

                AddTeleportLocations(devPanel, list, newName);
            }

        }

        //[HarmonyPatch(typeof(PerformanceConsoleCommands))]
        class PerformanceConsoleCommands_Patch
        {
            //[HarmonyPostfix, HarmonyPatch("OnConsoleCommand_phototour")]
            public static void OnConsoleCommand_phototourPostfix(PerformanceConsoleCommands __instance)
            {
                AddDebug("OnConsoleCommand_phototour");
                AddDebug("Use 'stopphototour' command to exit photo tour mode");
            }
            //[HarmonyPostfix, HarmonyPatch("StartPhototour")]
            public static void StartPhototourPostfix(PerformanceConsoleCommands __instance)
            {
                AddDebug("StartPhototour");
                //AddDebug("Use 'stopphototour' command to exit photo tour mode");
            }
        }


    }
}
