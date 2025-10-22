using UnityEngine;

namespace Caenos.CaenosRelics
{
    public class HornOfThor : MonoBehaviour
    {
        public void PlayHornSound()
        {
            GameObject sfx = ZNetScene.instance?.GetPrefab("sfx_gjall_alerted");
            if (sfx != null)
            {
                AudioSource src = sfx.GetComponent<AudioSource>();
                if (src && src.clip)
                {
                    AudioSource.PlayClipAtPoint(src.clip, transform.position);
                }
            }
        }
    }
}
