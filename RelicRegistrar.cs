using System.Collections.Generic;
using System.Linq;
using Jotunn.Entities;
using Jotunn.Configs;
using UnityEngine;
using Jotunn.Managers;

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
        public bool IsWerewolf;
        public bool IsHorn;

        public RelicRegistration(string prefab, string display, RequirementConfig[] reqs, string desc, string cat, int comfort = 0, bool isWerewolf = false, bool isHorn = false)
        {
            PrefabName = prefab;
            DisplayName = display;
            Requirements = reqs;
            Description = desc;
            Category = cat;
            Comfort = comfort;
            IsWerewolf = isWerewolf;
            IsHorn = isHorn;
        }
    }

    public static class RelicRegistrar
    {
        private static readonly List<GameObject> placedWerewolves = new();
        private static bool wasAlreadyRegistered = false; // Hotfix 01

        public static readonly List<RelicRegistration> AllRegistrations = new()
{
    // 1.
    new RelicRegistration("v2_undertaker", "Undertaker", new[] {
        new RequirementConfig("Coins", 200), new RequirementConfig("FineWood", 20)
    }, "A custom decorative piece.", "statue"),

    // 2.
   new RelicRegistration("v2_PersianRug_1", "Rug 1", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),

      new RelicRegistration("v2_PersianRug_2", "Rug 2", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),

         new RelicRegistration("v2_PersianRug_3", "Rug 3", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),

    new RelicRegistration("Jute_Stairs_Rug", "Jute Rug", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),

        new RelicRegistration("Jute_Stairs_Rug_Blue", "Jute Rug Blue", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),

        new RelicRegistration("Jute_Stairs_Rug_Small", "Jute Rug Small", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),

        new RelicRegistration("Jute_Stairs_Runed", "Jute Rug Runed", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),


        new RelicRegistration("Stairs_Rug_Wool", "Wool Rug for stairs", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),

                new RelicRegistration("Stairs_Rug_Green", "Wool Rug for stairs", new[] {
     new RequirementConfig("Stone", 40), new RequirementConfig("FineWood", 5)
   }, "A custom decorative piece.", "statue"),


    // 3.
    new RelicRegistration("v2_TakersUnderwold", "The Family", new[] {
        new RequirementConfig("Wood", 20), new RequirementConfig("FineWood", 20)
    }, "Takers Underworld Family Picture.", "clutter"),

    // 4.
    new RelicRegistration("v2_EikthyrUS", "The Eikthyr Boss Fight US side.", new[] {
        new RequirementConfig("Wood", 20), new RequirementConfig("FineWood", 20)
    }, "Takers Underworld S2 Eikthyr Boss Fight US side.", "clutter"),

    // 5.
    new RelicRegistration("v2_EikthyrEU", "The Eikthyr Boss Fight EU side.", new[] {
        new RequirementConfig("Wood", 20), new RequirementConfig("FineWood", 20)
    }, "Takers Underworld S2 Eikthyr Boss Fight EU side.", "clutter"),

    // 6.
    new RelicRegistration("v2_ElderBossFight714", "Elder Boss FIght 714.", new[] {
        new RequirementConfig("Wood", 20), new RequirementConfig("FineWood", 20)
    }, "Takers Underworld S2 Elder Boss Fight 714.", "clutter"),

    // 7.
    //new RelicRegistration("v2_LionKing", "The Lion King Banner.", new[] {
      //  new RequirementConfig("Wood", 20), new RequirementConfig("FineWood", 20)
    //}, "King of the jungle.", "clutter"),

    // 8.
    new RelicRegistration("v2_bigplate", "Porcelain Tea Big Plate", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 9.
    new RelicRegistration("v2_cup1", "Porcelain Tea Cup", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 10.
    new RelicRegistration("v2_justplate1", "Porcelain Tea Big Plate II", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 11.
    new RelicRegistration("v2_justcup1", "Porcelain Tea Cup II", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 12.
    new RelicRegistration("v2_teapot", "Porcelain Tea Pot", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 13.
    new RelicRegistration("v2_AsianTeaPot","Asian Tea Pot", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 14.
    new RelicRegistration("v2_AsianTeaCup","Asian Tea Cup", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 15.
    new RelicRegistration("v2_AsianTeaPotLid","Asian Tea Pot Lid", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 16.
    new RelicRegistration("v2_AsianTeaSetPlate","Asian Tea Set Plate", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 17.
    //new RelicRegistration("v2_NiceChair","Just a nice chair", new[] {
      //  new RequirementConfig("FineWood", 15), new RequirementConfig("Resin", 2)
   // }, "A custom decorative piece.", "furniture"),

    // 18.
    new RelicRegistration("v2_ChineseVase","Just a nice Vase", new[] {
        new RequirementConfig("Crystal", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 19.
    new RelicRegistration("v2_ChineseTeaSet","Just a nice Tea Set", new[] {
        new RequirementConfig("Stone", 5), new RequirementConfig("Resin", 2)
    }, "A custom decorative piece.", "clutter"),

    // 20.
    new RelicRegistration("Chinese_Lamp_Purple","Chinese Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4),new RequirementConfig("Resin", 4)
    }, "", "furniture"),

        new RelicRegistration("Classic_Lamp","Street Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4),new RequirementConfig("Resin", 4)
    }, "", "furniture"),

            new RelicRegistration("Classic_Lamp_Pink","Pink Street Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4),new RequirementConfig("Resin", 4)
    }, "", "furniture"),

                        new RelicRegistration("Japanese_Lamp","Japanese Street Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4),new RequirementConfig("Resin", 4)
    }, "", "furniture"),

    // 21.
    new RelicRegistration("v2_Classic_Iron_Bench","Classic Iron Bench", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4)
    }, "Dvergr Forged Classic Iron Bench.", "furniture"),

    // 22.
    new RelicRegistration("v2_Classic_Double_Lamp","Classic Double Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4), new RequirementConfig("Resin", 4)
    }, "Dvergr Forged Classic Iron 2x Lamp.", "furniture"),

    // 23.
    new RelicRegistration("v2_classic_bin","Classic Garden Bin", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4)
    }, "Dvergr Forged Classic Iron Bin.", "furniture"),

    // 24.
    new RelicRegistration("v2_Classic_Single_Lamp","Classic Single Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4),new RequirementConfig("Resin", 4)
    }, "Dvergr Forged Classic Iron 1x Lamp.", "furniture"),

    // 25.
    new RelicRegistration("Chinese_Lamp","Chinese Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4),new RequirementConfig("Resin", 4)
    }, "", "furniture"),

    // 26.
    new RelicRegistration("v2_classic_quad_light","Classic Quad Lamp", new[] {
        new RequirementConfig("Iron", 10), new RequirementConfig("Wood", 4), new RequirementConfig("Resin", 4)
    }, "Dvergr Forged Classic Iron 4x Lamp.", "furniture")
};


        public static IEnumerable<string> GetAllCategories()
        {
            return AllRegistrations.Select(r => CategoryToTab(r.Category)).Distinct();
        }

        private static string CategoryToTab(string category)
        {
            return category.ToLower() switch
            {
                "statue" => "Caenos Statues",
                "clutter" => "Caenos Clutter",
                "building" => "Caenos Building",
                "furniture" => "Caenos Furniture",
                _ => category
            };
        }

        public static void RegisterAllRelics(AssetBundle bundle)
        {
            if (!wasAlreadyRegistered)
            {
                foreach (var reg in AllRegistrations)
                    RegisterRelic(bundle, reg);

                wasAlreadyRegistered = true;
            }
        }

        private static void RegisterRelic(AssetBundle bundle, RelicRegistration reg)
        {
            if (bundle == null) return;
            GameObject prefab = bundle.LoadAsset<GameObject>(reg.PrefabName);
            if (prefab == null) return;

            prefab.name = reg.PrefabName;

            var znv = prefab.GetComponent<ZNetView>();
            if (znv == null)
                znv = prefab.AddComponent<ZNetView>();
            znv.m_persistent = true;
            znv.m_syncInitialScale = true;

            if (!prefab.GetComponent<ZSyncTransform>())
                prefab.AddComponent<ZSyncTransform>();

            Piece piece = prefab.GetComponent<Piece>() ?? prefab.AddComponent<Piece>();
            piece.m_name = reg.DisplayName;
            piece.m_description = reg.Description;
            piece.m_groundOnly = false;

            GameObject vfxPlace = null, sfxPlace = null, destroyVFX = null, destroySFX = null;

            // Wood SFX group
            if (
                reg.PrefabName == "v2_ElderBossFight714" ||
                reg.PrefabName == "v2_EikthyrEU" ||
                reg.PrefabName == "v2_EikthyrUS" ||
                reg.PrefabName == "v2_NiceChair"
            )
            {
                vfxPlace = ZNetScene.instance?.GetPrefab("vfx_Place_wood");
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_wood");
                destroyVFX = ZNetScene.instance?.GetPrefab("vfx_destroyed");
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_wood_break");
            }
            // Ceramics / porcelain group
            else if (
                reg.PrefabName == "v2_teapot" ||
                reg.PrefabName == "v2_cup1" ||
                reg.PrefabName == "v2_justcup1" ||
                reg.PrefabName == "v2_justplate1" ||
                reg.PrefabName == "v2_bigplate" ||
                reg.PrefabName == "v2_AsianTeaPot" ||
                reg.PrefabName == "v2_AsianTeaCup" ||
                reg.PrefabName == "v2_AsianTeaPotLid" ||
                reg.PrefabName == "v2_AsianTeaSetPlate"
            )
            {
                vfxPlace = null;
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_crystal");
                destroyVFX = null;
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_clay_pot_break");
            }
            // Metal group
            else if (
                reg.PrefabName == "v2_Classic_Single_Lamp" ||
                reg.PrefabName == "v2_Classic_Double_Lamp" ||
                reg.PrefabName == "v2_classic_quad_light" ||
                reg.PrefabName == "v2_classic_bin" ||
                reg.PrefabName == "v2_Classic_Iron_Bench"
            )
            {
                vfxPlace = ZNetScene.instance?.GetPrefab("vfx_Place_stone");
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_metal");
                destroyVFX = ZNetScene.instance?.GetPrefab("vfx_destroyed");
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_metal_blocked");
            }
            // Rug
            else if (reg.PrefabName == "v2_PersianRug")
            {
                vfxPlace = null;
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_default");
                destroyVFX = null;
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_wood_destroyed");
            }
            // Default stone group
            else
            {
                vfxPlace = ZNetScene.instance?.GetPrefab("vfx_Place_stone");
                sfxPlace = ZNetScene.instance?.GetPrefab("sfx_build_hammer_stone");
                destroyVFX = ZNetScene.instance?.GetPrefab("vfx_destroyed");
                destroySFX = ZNetScene.instance?.GetPrefab("sfx_rock_destroyed");
            }

            var placeFX = new EffectList();
            var placeList = new List<EffectList.EffectData>();
            if (vfxPlace != null) placeList.Add(new EffectList.EffectData { m_prefab = vfxPlace, m_enabled = true });
            if (sfxPlace != null) placeList.Add(new EffectList.EffectData { m_prefab = sfxPlace, m_enabled = true });
            placeFX.m_effectPrefabs = placeList.ToArray();
            piece.m_placeEffect = placeFX;

            WearNTear wear = prefab.GetComponent<WearNTear>() ?? prefab.AddComponent<WearNTear>();
            wear.m_health = 1000f;
            wear.m_noRoofWear = true;

            var destroyFX = new EffectList();
            var destroyList = new List<EffectList.EffectData>();
            if (destroyVFX != null) destroyList.Add(new EffectList.EffectData { m_prefab = destroyVFX, m_enabled = true });
            if (destroySFX != null) destroyList.Add(new EffectList.EffectData { m_prefab = destroySFX, m_enabled = true });
            destroyFX.m_effectPrefabs = destroyList.ToArray();
            wear.m_destroyedEffect = destroyFX;

            if (reg.Comfort > 0) piece.m_comfort = reg.Comfort;

            Sprite icon = bundle.LoadAsset<Sprite>(reg.PrefabName.ToLowerInvariant());
            if (icon != null) piece.m_icon = icon;

            var config = new PieceConfig
            {
                PieceTable = "Hammer",
                Category = CategoryToTab(reg.Category),
                CraftingStation = "piece_workbench",
                Requirements = reg.Requirements
            };

            if (reg.IsHorn && prefab.GetComponent<HornOfThor>() == null)
                prefab.AddComponent<HornOfThor>();

            PieceManager.Instance.AddPiece(new CustomPiece(prefab, true, config));

            if (reg.IsWerewolf && prefab.GetComponent<PlacementWatcher>() == null)
                prefab.AddComponent<PlacementWatcher>().RegisterList = placedWerewolves;
        }
    }
}
