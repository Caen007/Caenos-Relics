using UnityEngine;
using TMPro;
using Jotunn.Managers;

namespace Caenos.CaenosRelics
{
    public class LocalizeKey : MonoBehaviour
    {
        [Tooltip("The localization key to use for this object.")]
        public string Key;

        void Start()
        {
            if (string.IsNullOrEmpty(Key)) return;

            // Jötunn 2.x: use LocalizationManager
            string text = LocalizationManager.Instance.TryTranslate(Key);
            var tm = GetComponent<TextMeshProUGUI>();
            if (tm != null) tm.text = string.IsNullOrEmpty(text) ? Key : text;
        }
    }
}