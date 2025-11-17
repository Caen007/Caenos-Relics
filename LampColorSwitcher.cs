using UnityEngine;

namespace Caenos.CaenosRelics
{
    public class LampColorSwitcher : MonoBehaviour, Interactable, Hoverable
    {
        private int index = 0;
        private Light[] lights;
        private Renderer[] renderers;

        private readonly Color[] colors = new Color[]
        {
            new Color(1.0f * 1.7f, 0.65f * 1.7f, 0.10f * 1.7f),
            new Color(0.20f * 1.7f, 1.00f * 1.7f, 0.30f * 1.7f),
            new Color(0.20f * 1.7f, 0.55f * 1.7f, 1.00f * 1.7f),
            new Color(1.00f * 2.0f, 0.10f * 2.0f, 0.90f * 2.0f)
        };

        private readonly string[] names = new string[]
        {
            "Yellow", "Green", "Blue", "Dvergr Pink"
        };

        void Awake()
        {
            lights = GetComponentsInChildren<Light>(true);
            renderers = GetComponentsInChildren<Renderer>(true);

            Collider col = GetComponentInChildren<Collider>();
            if (col == null)
            {
                var c = gameObject.AddComponent<CapsuleCollider>();
                c.isTrigger = true;
                c.radius = 0.25f;
                c.height = 1.2f;
            }

            index = Random.Range(0, colors.Length);
            ApplyColor();
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold) return false;
            index = (index + 1) % colors.Length;
            ApplyColor();
            return true;
        }

        public bool Interact(Humanoid user, bool hold) =>
            Interact(user, hold, false);

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        private void ApplyColor()
        {
            Color c = colors[index];

            // Light brightness now 50% reduced total
            foreach (var l in lights)
            {
                if (!l) continue;
                l.color = c;
                l.intensity = 1.95f;     // (2.6 → 1.95) 25% more reduction
                l.range = 6.75f;         // (9 → 6.75) 25% more reduction
            }

            // Emission brightness also reduced 50% total
            foreach (var r in renderers)
            {
                if (!r) continue;
                foreach (var m in r.materials)
                {
                    if (m.HasProperty("_EmissionColor"))
                    {
                        m.EnableKeyword("_EMISSION");
                        m.SetColor("_EmissionColor", c * 1.0f);
                        // (1.35 → 1.0) 25% more reduction
                    }
                }
            }
        }

        public string GetHoverText() => $"[E] Change color ({names[index]})";
        public string GetHoverName() => "Lamp";
    }
}
