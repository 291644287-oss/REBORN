using UnityEngine;

namespace Reborn
{
    public class GunSoundPreview : MonoBehaviour
    {
        public static GunSoundPreview Instance { get; private set; }

        private AudioSource previewSource;
        private float nextToggle;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            previewSource = gameObject.AddComponent<AudioSource>();
            previewSource.playOnAwake = false;
            previewSource.spatialBlend = 0f;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G) && Time.time >= nextToggle)
            {
                nextToggle = Time.time + 0.25f;
                CycleAndPreview();
            }
        }

        private void CycleAndPreview()
        {
            int next = (GunSoundConfig.Current + 1) % GunSoundConfig.VariantNames.Length;
            GunSoundConfig.Save(next);
            AudioClip clip = GunSoundPack.GetClip(next);
            if (clip != null)
            {
                previewSource.pitch = GunSoundPack.GetPitch(next);
                previewSource.PlayOneShot(clip, 1f);
            }
            if (RebornGameManager.Instance != null && RebornGameManager.Instance.Hud != null)
            {
                RebornGameManager.Instance.Hud.UpdateGunSoundName(GunSoundConfig.CurrentName);
            }
            Debug.Log("REBORN_GUNSOUND_VARIANT " + GunSoundConfig.CurrentName);
        }

        public static void RefreshHud()
        {
            if (RebornGameManager.Instance != null && RebornGameManager.Instance.Hud != null)
            {
                RebornGameManager.Instance.Hud.UpdateGunSoundName(GunSoundConfig.CurrentName);
            }
        }
    }
}