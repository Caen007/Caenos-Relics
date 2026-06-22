using System.Collections.Generic;
using System.Linq;
using Jotunn.Entities;
using Jotunn.Configs;
using UnityEngine;
using UnityEngine.Rendering;
using Jotunn.Managers;
using Caenos.CaenosRelics;


namespace Caenos.CaenosRelics
{
    public class RelicRegistration
    {
        public string PrefabName;
        public string DisplayName;
        public RequirementConfig[] Requirements;
        public string Description;
        public string Category;
        public int Comfort;

        public RelicRegistration(string prefab, string display, RequirementConfig[] reqs, string desc, string cat, int comfort = 0)
        {
            PrefabName = prefab;
            DisplayName = display;
            Requirements = reqs;
            Description = desc;
            Category = cat;
            Comfort = comfort;
        }
    }

    public static class RelicRegistrar
    {
        private static readonly List<GameObject> placedWerewolves = new(); // left harmless as requested
        private static bool wasAlreadyRegistered = false; // HOTFIX stays untouched

        public static readonly List<RelicRegistration> AllRegistrations = new()
        {
            // ---------------------- Statue ----------------------

            // 1.
            new RelicRegistration("v2_undertaker","Undertaker", new[]{
                new RequirementConfig("Coins",200), new RequirementConfig("FineWood",20)
            },"A custom decorative piece.","statue"),

           

            // ---------------------- Train / Tracks --------------

           
                        // 47.
           // new RelicRegistration("D_Wall","Dragon Wall", new[]{
            //    new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
           // },"","building"),

            // 47.
            new RelicRegistration("DragonPen","Dragon Pen", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),


        };

        public static IEnumerable<string> GetAllCategories() =>
            AllRegistrations.Select(r => CategoryToTab(r.Category)).Distinct();

        private static string CategoryToTab(string category) =>
            category.ToLower() switch
            {
                "statue" => "Caenos Statues",
                "clutter" => "Caenos Clutter",
                "building" => "Caenos Building",
                "furniture" => "Caenos Furniture",
                _ => category
            };

        public static void RegisterAllRelics(AssetBundle bundle)
        {
            if (wasAlreadyRegistered) return;
            foreach (var reg in AllRegistrations)
                RegisterRelic(bundle, reg);
            wasAlreadyRegistered = true; // HOTFIX preserved
        }

        private static void RegisterRelic(AssetBundle bundle, RelicRegistration reg)
        {
            if (bundle == null) return;
            GameObject prefab = bundle.LoadAsset<GameObject>(reg.PrefabName);
            if (prefab == null) return;

            prefab.name = reg.PrefabName;

            var znv = prefab.GetComponent<ZNetView>() ?? prefab.AddComponent<ZNetView>();
            znv.m_persistent = true;
            znv.m_syncInitialScale = true;

            if (!prefab.GetComponent<ZSyncTransform>())
                prefab.AddComponent<ZSyncTransform>();

            Piece piece = prefab.GetComponent<Piece>() ?? prefab.AddComponent<Piece>();
            piece.m_name = reg.DisplayName;
            piece.m_description = reg.Description;
            piece.m_groundOnly = false;

            GameObject vfxPlace = null, sfxPlace = null, destroyVFX = null, destroySFX = null;

            string n = reg.PrefabName.ToLowerInvariant();

            HashSet<string> ceramic = new()
            {
                ""
            };

            bool isCeramic = ceramic.Contains(reg.PrefabName);
            bool isRug = n.Contains("rug") || n.Contains("carpet");
            bool isLamp = n.Contains("lamp") || n.Contains("lantern") || n.Contains("light");
            bool isTrackOrTrain = n.Contains("track") || n.Contains("train");

            if (isCeramic)
            {
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_crystal");
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_clay_pot_break");
            }
            else if (isRug)
            {
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_wood");
                destroyVFX = ZNetScene.instance?.GetPrefab("vfx_destroyed");
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_wood_break");
            }
            else if (isLamp || isTrackOrTrain)
            {
                vfxPlace = ZNetScene.instance?.GetPrefab("vfx_Place_stone");
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_metal");
                destroyVFX = ZNetScene.instance?.GetPrefab("vfx_destroyed");
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_metal_blocked");
            }
            else
            {
                vfxPlace = ZNetScene.instance?.GetPrefab("vfx_Place_stone");
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_stone");
                destroyVFX = ZNetScene.instance?.GetPrefab("vfx_destroyed");
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_rock_destroyed");
            }

            var placeFX = new EffectList();
            var placeList = new List<EffectList.EffectData>();
            if (vfxPlace != null) placeList.Add(new EffectList.EffectData { m_prefab = vfxPlace });
            if (sfxPlace != null) placeList.Add(new EffectList.EffectData { m_prefab = sfxPlace });
            placeFX.m_effectPrefabs = placeList.ToArray();
            piece.m_placeEffect = placeFX;

            WearNTear wear = prefab.GetComponent<WearNTear>() ?? prefab.AddComponent<WearNTear>();
            wear.m_health = 1000f;
            wear.m_noRoofWear = true;

            var destroyFX = new EffectList();
            var destroyList = new List<EffectList.EffectData>();
            if (destroyVFX != null) destroyList.Add(new EffectList.EffectData { m_prefab = destroyVFX });
            if (destroySFX != null) destroyList.Add(new EffectList.EffectData { m_prefab = destroySFX });
            destroyFX.m_effectPrefabs = destroyList.ToArray();
            wear.m_destroyedEffect = destroyFX;

            if (reg.Comfort > 0)
                piece.m_comfort = reg.Comfort;

            Sprite icon = bundle.LoadAsset<Sprite>(reg.PrefabName);
            if (icon != null)
                piece.m_icon = icon;
            else
                Debug.LogWarning($"[CaenosRelics] Icon not found for prefab: {reg.PrefabName}");

            // Attach LampColorSwitcher to all lamps
            if (isLamp && prefab.GetComponent<LampColorSwitcher>() == null)
            {
                prefab.AddComponent<LampColorSwitcher>();
            }

            if (reg.PrefabName == "DragonPen")
            {
                ConfigureDragonPenDoors(prefab, znv, bundle);
            }

            // Force proper shadows for all window prefabs
            bool isWindow = reg.DisplayName != null && reg.DisplayName.ToLowerInvariant().Contains("window");
            if (!isWindow)
            {
                isWindow = reg.PrefabName != null && reg.PrefabName.ToLowerInvariant().Contains("mozaic");
            }
            if (isWindow)
            {
                Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
                foreach (Renderer r in renderers)
                {
                    if (!r) continue;
                    r.shadowCastingMode = ShadowCastingMode.On;
                    r.receiveShadows = true;
                }
            }

            var config = new PieceConfig
            {
                PieceTable = "Hammer",
                Category = CategoryToTab(reg.Category),
                CraftingStation = "piece_workbench",
                Requirements = reg.Requirements
            };

            PieceManager.Instance.AddPiece(new CustomPiece(prefab, true, config));
        }

        private static void ConfigureDragonPenDoors(GameObject prefab, ZNetView rootZNetView, AssetBundle bundle)
        {
            if (prefab == null || rootZNetView == null) return;

            foreach (ZNetView childZNetView in prefab.GetComponentsInChildren<ZNetView>(true))
            {
                if (childZNetView != null && childZNetView != rootZNetView)
                {
                    UnityEngine.Object.DestroyImmediate(childZNetView, true);
                }
            }

            GameObject mainGateOpenSfx = bundle != null ? bundle.LoadAsset<GameObject>("sfx_M_Dragongate_Open") : null;
            GameObject mainGateCloseSfx = bundle != null ? bundle.LoadAsset<GameObject>("sfx_M_Dragongate_Close") : null;
            GameObject smallDoorOpenSfx = bundle != null ? bundle.LoadAsset<GameObject>("v2_sfx_door_open") : null;
            GameObject smallDoorCloseSfx = bundle != null ? bundle.LoadAsset<GameObject>("v2_sfx_door_close") : null;

            if (mainGateOpenSfx == null)
            {
                Debug.LogWarning("[CaenosRelics] Missing DragonPen main gate open SFX prefab: sfx_M_Dragongate_Open");
            }

            if (mainGateCloseSfx == null)
            {
                Debug.LogWarning("[CaenosRelics] Missing DragonPen main gate close SFX prefab: sfx_M_Dragongate_Close");
            }

            if (smallDoorOpenSfx == null)
            {
                Debug.LogWarning("[CaenosRelics] Missing DragonPen small door open SFX prefab: v2_sfx_door_open");
            }

            if (smallDoorCloseSfx == null)
            {
                Debug.LogWarning("[CaenosRelics] Missing DragonPen small door close SFX prefab: v2_sfx_door_close");
            }

            string[] doorNames =
            {
                "MainGate",
                "Left_F",
                "Right_F",
                "Left_B",
                "Right_B",
                "Left_F_B",
                "Right_F_B",
                "Left_B_B",
                "Right_B_B"
            };

            foreach (string doorName in doorNames)
            {
                Transform doorTransform = FindDeepChild(prefab.transform, doorName);
                if (doorTransform == null)
                {
                    Debug.LogWarning($"[CaenosRelics] DragonPen child door not found: {doorName}");
                    continue;
                }

                if (doorName == "MainGate")
                {
                    ConfigureChildDoor(doorTransform.gameObject, rootZNetView, doorName, mainGateOpenSfx, mainGateCloseSfx);
                }
                else
                {
                    ConfigureChildDoor(doorTransform.gameObject, rootZNetView, doorName, smallDoorOpenSfx, smallDoorCloseSfx);
                }
            }

            Transform roofDoorTransform = FindDeepChild(prefab.transform, "Roof_Door");
            if (roofDoorTransform == null)
            {
                Debug.LogWarning("[CaenosRelics] DragonPen roof door not found: Roof_Door");
            }
            else
            {
                Transform roofDoor1Transform = FindDeepChild(roofDoorTransform, "Door1");
                Transform roofDoor2Transform = FindDeepChild(roofDoorTransform, "Door2");

                if (roofDoor1Transform == null)
                {
                    Debug.LogWarning("[CaenosRelics] DragonPen roof door child not found: Roof_Door/Door1");
                }
                else
                {
                    ConfigureChildDoor(roofDoor1Transform.gameObject, rootZNetView, "Roof_Door_Door1", smallDoorOpenSfx, smallDoorCloseSfx);
                }

                if (roofDoor2Transform == null)
                {
                    Debug.LogWarning("[CaenosRelics] DragonPen roof door child not found: Roof_Door/Door2");
                }
                else
                {
                    ConfigureChildDoor(roofDoor2Transform.gameObject, rootZNetView, "Roof_Door_Door2", smallDoorOpenSfx, smallDoorCloseSfx);
                }

                RoofDoorAxisRemapperInstaller.Apply(roofDoorTransform.gameObject, rootZNetView);
            }
        }

        private static void ConfigureChildDoor(GameObject doorObject, ZNetView rootZNetView, string doorID, GameObject openSfxPrefab, GameObject closeSfxPrefab)
        {
            if (doorObject == null || rootZNetView == null) return;

            Door sourceDoor = doorObject.GetComponent<Door>();
            if (sourceDoor == null)
            {
                sourceDoor = doorObject.GetComponentInChildren<Door>(true);
            }

            CustomChildDoor customDoor = doorObject.GetComponent<CustomChildDoor>();
            if (customDoor == null)
            {
                customDoor = doorObject.AddComponent<CustomChildDoor>();
            }

            customDoor.m_doorID = doorID;
            customDoor.m_rootZNetView = rootZNetView;
            customDoor.m_animator = CustomChildDoor.FindAnimatorComponent(doorObject);

            if (sourceDoor != null)
            {
                customDoor.m_name = sourceDoor.m_name;
                customDoor.m_keyItem = sourceDoor.m_keyItem;
                customDoor.m_canNotBeClosed = sourceDoor.m_canNotBeClosed;
                customDoor.m_invertedOpenClosedText = sourceDoor.m_invertedOpenClosedText;
                customDoor.m_checkGuardStone = sourceDoor.m_checkGuardStone;
                customDoor.m_openEnable = sourceDoor.m_openEnable;
                customDoor.m_openEffects = sourceDoor.m_openEffects;
                customDoor.m_closeEffects = sourceDoor.m_closeEffects;
                customDoor.m_lockedEffects = sourceDoor.m_lockedEffects;
            }
            else
            {
                customDoor.m_name = doorObject.name;
            }

            if (openSfxPrefab != null)
            {
                customDoor.m_openEffects = CreateSingleEffectList(openSfxPrefab);
            }

            if (closeSfxPrefab != null)
            {
                customDoor.m_closeEffects = CreateSingleEffectList(closeSfxPrefab);
            }

            foreach (Door vanillaDoor in doorObject.GetComponentsInChildren<Door>(true))
            {
                if (vanillaDoor != null)
                {
                    UnityEngine.Object.DestroyImmediate(vanillaDoor, true);
                }
            }
        }

        private static EffectList CreateSingleEffectList(GameObject effectPrefab)
        {
            EffectList effectList = new EffectList();

            if (effectPrefab == null)
            {
                effectList.m_effectPrefabs = new EffectList.EffectData[0];
                return effectList;
            }

            effectList.m_effectPrefabs = new[]
            {
                new EffectList.EffectData
                {
                    m_prefab = effectPrefab
                }
            };

            return effectList;
        }

        private static Transform FindDeepChild(Transform parent, string childName)
        {
            if (parent == null) return null;

            foreach (Transform child in parent)
            {
                if (child.name == childName)
                {
                    return child;
                }

                Transform result = FindDeepChild(child, childName);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }
    }
}