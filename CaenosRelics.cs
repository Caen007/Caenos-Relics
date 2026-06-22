using System.Reflection;
using System.IO;
using BepInEx;
using UnityEngine;
using Jotunn.Managers;
using HarmonyLib;
using System.Collections.Generic;

namespace Caenos.CaenosRelics
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    public class CaenosRelics : BaseUnityPlugin
    {
        public const string PluginGUID = "Caenos.CaenosRelics";
        public const string PluginName = "Caenos Relics";
        public const string PluginVersion = "3.6.9";

        private AssetBundle relicsBundle;

        private static readonly List<GameObject> placedObjects = new();

        public static void TrackAllPrefabsInBundle(AssetBundle bundle)
        {
            foreach (var prefab in bundle.LoadAllAssets<GameObject>())
            {
                if (prefab != null && prefab.GetComponent<PlacementWatcher>() == null)
                {
                    prefab.AddComponent<PlacementWatcher>().RegisterList = placedObjects;
                }
            }
        }

        private void Awake()
        {
            new Harmony("caenos.scalingdebug").PatchAll();

            string resourcePath = "CaenosRelics.underworld";
            relicsBundle = EmbeddedAssetBundleLoader.LoadBundle(resourcePath);

            if (relicsBundle == null)
            {
                Logger.LogError("Failed to load embedded AssetBundle.");
                return;
            }

            TrackAllPrefabsInBundle(relicsBundle);

            foreach (var category in RelicRegistrar.GetAllCategories())
                PieceManager.Instance.AddPieceCategory(category);

            PrefabManager.OnPrefabsRegistered += () =>
            {
                RelicRegistrar.RegisterAllRelics(relicsBundle);
            };
        }
    }

    public static class EmbeddedAssetBundleLoader
    {
        public static AssetBundle LoadBundle(string resourcePath)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream(resourcePath))
            {
                if (stream == null)
                {
                    Debug.LogError("AssetBundle resource not found: " + resourcePath);
                    return null;
                }
                byte[] buffer = new byte[stream.Length];
                stream.Read(buffer, 0, buffer.Length);
                return AssetBundle.LoadFromMemory(buffer);
            }
        }
    }
}
