using UnityEngine;

namespace Reborn
{
    [CreateAssetMenu(fileName = "Weapon", menuName = "REBORN/Weapon Definition")]
    public class WeaponDefinition : ScriptableObject
    {
        [Header("Basic")]
        public string weaponName = "Rifle";
        public string modelKey = "Rifle";
        public Color crosshairColor = Color.green;

        [Header("Damage by part")]
        public int damageHead = 120;
        public int damageBody = 40;
        public int damageLeg = 28;

        [Header("Ammo and fire rate")]
        public int magazineSize = 30;
        public float fireInterval = 0.11f;
        public float reloadTime = 2.2f;
        public bool autoFire = true;

        [Header("Accuracy and feel")]
        public float weaponRange = 120f;
        public float baseSpread = 0.018f;
        public float moveSpread = 0.07f;
        public float adsSpreadMultiplier = 0.35f;
        public float recoilPitch = 1.4f;
        public float recoilYaw = 0.8f;
        public float reloadDip = 0.07f;

        [Header("Aiming")]
        public bool canScope = false;
        public float scopeFov = 40f;
        public float adsFov = 65f;
    }
}