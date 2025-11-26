using System.Collections.Generic;
using System.Linq;
using Jotunn.Entities;
using Jotunn.Configs;
using UnityEngine;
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
            // 1.
            new RelicRegistration("v2_undertaker","Undertaker", new[]{
                new RequirementConfig("Coins",200), new RequirementConfig("FineWood",20)
            },"A custom decorative piece.","statue"),

            // 2.
            new RelicRegistration("v2_PersianRug_1","Rug 1", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 3.
            new RelicRegistration("v2_PersianRug_2","Rug 2", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 4.
            new RelicRegistration("v2_PersianRug_3","Rug 3", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 5.
            new RelicRegistration("Jute_Stairs_Rug","Jute Rug", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 6.
            new RelicRegistration("Jute_Stairs_Rug_Blue","Jute Rug Blue", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 7.
            new RelicRegistration("Jute_Stairs_Rug_Blue_Runed","Jute Runed Rug Blue", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 8.
            new RelicRegistration("Jute_Stairs_Rug_Small","Jute Rug Small", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 9.
            new RelicRegistration("Jute_Stairs_Runed","Jute Rug Runed", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 10.
            new RelicRegistration("Stairs_Rug_Wool","Wool Rug for stairs", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 11.
            new RelicRegistration("Stairs_Rug_Green_Runed","Green Runed Rug for stairs", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 12.
            new RelicRegistration("Stairs_Rug_Green","Green Rug for stairs", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 13.
            new RelicRegistration("v2_BlueRug","Blue Rug", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),
            
            // 14.
            new RelicRegistration("Red_2m_semiround_rug","Red Rug 2m semiround", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 15.
            new RelicRegistration("v2_TakersUnderwold","The Family", new[]{
                new RequirementConfig("Wood",20), new RequirementConfig("FineWood",20)
            },"Takers Underworld Family Picture.","clutter"),

            // 16.
            new RelicRegistration("v2_EikthyrUS","The Eikthyr Boss Fight US side.", new[]{
                new RequirementConfig("Wood",20), new RequirementConfig("FineWood",20)
            },"Takers Underworld S2 Eikthyr Boss Fight US side.","clutter"),

            // 17.
            new RelicRegistration("v2_EikthyrEU","The Eikthyr Boss Fight EU side.", new[]{
                new RequirementConfig("Wood",20), new RequirementConfig("FineWood",20)
            },"Takers Underworld S2 Eikthyr Boss Fight EU side.","clutter"),

            // 18.
            new RelicRegistration("v2_ElderBossFight714","Elder Boss FIght 714.", new[]{
                new RequirementConfig("Wood",20), new RequirementConfig("FineWood",20)
            },"Takers Underworld S2 Elder Boss Fight 714.","clutter"),

            // 19.
            new RelicRegistration("v2_bigplate","Porcelain Tea Big Plate", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 20.
            new RelicRegistration("v2_cup1","Porcelain Tea Cup", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 21.
            new RelicRegistration("v2_justplate1","Porcelain Tea Big Plate II", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 22.
            new RelicRegistration("v2_justcup1","Porcelain Tea Cup II", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 23.
            new RelicRegistration("v2_teapot","Porcelain Tea Pot", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 24.
            new RelicRegistration("v2_AsianTeaPot","Asian Tea Pot", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 25.
            new RelicRegistration("v2_AsianTeaCup","Asian Tea Cup", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 26.
            new RelicRegistration("v2_AsianTeaPotLid","Asian Tea Pot Lid", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 26.1
            new RelicRegistration("v2_PersianRug_4","Regal Rug", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

                        // 26.2
            new RelicRegistration("Jute_Round_Red_Rug","Regal Round Rug", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

                                    // 26.3
            new RelicRegistration("v1_2m_semiround_rug","Semi Round Brown Rug", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

                                                // 26.4
            new RelicRegistration("Jute_Red_Simple_Rug","Jute Round Rug", new[]{
                new RequirementConfig("Stone",40), new RequirementConfig("FineWood",5)
            },"A custom decorative piece.","furniture"),

            // 27.
            new RelicRegistration("v2_ChineseVase","Just a nice Vase", new[]{
                new RequirementConfig("Crystal",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // 28.
            new RelicRegistration("v2_ChineseTeaSet","Just a nice Tea Set", new[]{
                new RequirementConfig("Stone",5), new RequirementConfig("Resin",2)
            },"A custom decorative piece.","clutter"),

            // (Chinese_Lamp_Purple) REMOVED ON PURPOSE

            // 29.
            new RelicRegistration("Classic_Lamp","Street Lamp", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // (Classic_Lamp_Pink REMOVED ON PURPOSE)

            // 30.
            new RelicRegistration("Japanese_Lamp","Japanese Street Lamp", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // 31.
            new RelicRegistration("v2_Classic_Iron_Bench","Classic Iron Bench", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4)
            },"Dvergr Forged Classic Iron Bench.","furniture"),

            // 32.
            new RelicRegistration("v2_Classic_Double_Lamp","Classic Double Lamp", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"Dvergr Forged Classic Iron 2x Lamp.","building"),

            // 33.
            new RelicRegistration("Classic_Double_Lamp_2","Classic Double Lamp II", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"Dvergr Forged Classic Iron 2x Lamp.","building"),

            // (Classic_Double_Lamp_Pink_2 REMOVED ON PURPOSE)

            // 34.
            new RelicRegistration("v2_classic_bin","Classic Garden Bin", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4)
            },"Dvergr Forged Classic Iron Bin.","furniture"),

            // 35.
            new RelicRegistration("v2_Classic_Single_Lamp","Classic Single Lamp", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"Dvergr Forged Classic Iron 1x Lamp.","building"),

            // 36.
            new RelicRegistration("Chinese_Lamp","Chinese Lamp", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // 37.
            new RelicRegistration("v2_classic_quad_light","Classic Quad Lamp", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"Dvergr Forged Classic Iron 4x Lamp.","building"),

            // 38.
            new RelicRegistration("Classic_Wall_Lamp","Classic Wall Lamp", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"Dvergr Forged Classic Iron Wall Lamp.","building"),

            // (Classic_Wall_Lamp_Pink REMOVED ON PURPOSE)

            // 39.
            new RelicRegistration("Classic_Wall_Lamp_2","Classic Wall Lamp II", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"Dvergr Forged Classic Iron Wall Lamp.","building"),

            // (Classic_Wall_Lamp_Pink_2 REMOVED ON PURPOSE)

            // 40.
            new RelicRegistration("M_tracks","long track", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // 41.
            new RelicRegistration("M_HTrain","Train", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // 42.
            new RelicRegistration("tracks_1_2_curved","curved track", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // 43.
            new RelicRegistration("tracks_1_2","1/2 track", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // 44.
            new RelicRegistration("OdinMozaic","Odin Window", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),
            // 45.
            new RelicRegistration("Pirate_Ship_Cannon","Pirate Ship Cannon", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),
            // 46.
            new RelicRegistration("Pirate_Ship_Cannon_Balls","Pirate Ship Cannon Balls", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),                
            // 47.
            new RelicRegistration("M1857_12Pounder_Cannon_Cannonballs","M1857 12Pounder Cannon Balls", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),
            // 48.
            new RelicRegistration("M1857_12Pounder_Cannon","M1857 12Pounder Cannon", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),
            // 49.
            new RelicRegistration("BrownBearMozaic","Brown Bear Window", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),
            //  50.
            new RelicRegistration("GreenCloverMozaic","Green Clover Window", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),
            
            // 51.
            new RelicRegistration("CrowMozaic","Crow Window", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

                        // 52.
            new RelicRegistration("RoundMozaic","Round Window", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            // 53.
            new RelicRegistration("ChurchMozaic","Round Church Window", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

                        // 54.
            new RelicRegistration("ChirstmasMozaic_1","Christmas Window I", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building"),

            
                        // 55.
            new RelicRegistration("ChirstmasMozaic_2","Christmas Window II", new[]{
                new RequirementConfig("Iron",10), new RequirementConfig("Wood",4), new RequirementConfig("Resin",4)
            },"","building")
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
                "v2_teapot","v2_cup1","v2_justcup1","v2_justplate1",
                "v2_bigplate","v2_AsianTeaPot","v2_AsianTeaCup",
                "v2_AsianTeaPotLid"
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

            var config = new PieceConfig
            {
                PieceTable = "Hammer",
                Category = CategoryToTab(reg.Category),
                CraftingStation = "piece_workbench",
                Requirements = reg.Requirements
            };

            PieceManager.Instance.AddPiece(new CustomPiece(prefab, true, config));
        }
    }
}
