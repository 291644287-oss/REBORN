using System;
using UnityEngine;

namespace Reborn
{
    public enum RebornMapTheme
    {
        City = 0,
        Desert = 1,
        Jungle = 2
    }

    public enum RebornBotMode
    {
        Patrol = 0,
        Strafe = 1,
        Track = 2,
        Crouch = 3
    }

    public enum RebornHitPart
    {
        Head = 0,
        Body = 1,
        Leg = 2
    }

    public enum RebornGameState
    {
        Menu = 0,
        Playing = 1,
        Dead = 2,
        Paused = 3
    }

    [Serializable]
    public class RebornSettings
    {
        public int mapTheme = 0;
        public int botCount = 3;
        public int botMode = 0;
        public bool includeHeavy = true;
        public string playerName = "Player";
        public float walkSpeed = 6f;
        public float runSpeed = 11f;
        public float aimSpeed = 2.8f;
        public float jumpSpeed = 7.5f;
        public float mouseSensitivity = 2f;

        public RebornMapTheme MapTheme { get { return (RebornMapTheme)mapTheme; } }
        public RebornBotMode BotMode { get { return (RebornBotMode)botMode; } }
    }

    public static class RebornSave
    {
        private const string SaveKey = "REBORN_SAVE_V1";

        public static RebornSettings Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                try
                {
                    return JsonUtility.FromJson<RebornSettings>(json);
                }
                catch (Exception)
                {
                    // Ignore corrupted saves and fall through to defaults.
                }
            }
            return new RebornSettings();
        }

        public static void Save(RebornSettings settings)
        {
            if (settings == null)
            {
                settings = new RebornSettings();
            }
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(settings));
            PlayerPrefs.Save();
        }
    }

    [Serializable]
    public class RebornWeaponStats
    {
        public int damageHead = 120;
        public int damageBody = 40;
        public int damageLeg = 28;
        public int magazineSize = 30;
        public float fireInterval = 0.11f;
        public float reloadTime = 2.2f;
        public float baseSpread = 0.018f;
        public float moveSpread = 0.07f;
        public float recoilPitch = 0.6f;
        public float recoilYaw = 0.3f;
    }

    [Serializable]
    public class RebornWeaponConfig
    {
        public RebornWeaponStats rifle = new RebornWeaponStats();
        public RebornWeaponStats pistol = new RebornWeaponStats
        {
            damageHead = 180,
            damageBody = 28,
            damageLeg = 20,
            magazineSize = 15,
            fireInterval = 0.18f,
            reloadTime = 1.4f,
            baseSpread = 0.02f,
            moveSpread = 0.08f,
            recoilPitch = 0.45f,
            recoilYaw = 0.2f
        };
        public RebornWeaponStats sniper = new RebornWeaponStats
        {
            damageHead = 400,
            damageBody = 150,
            damageLeg = 90,
            magazineSize = 5,
            fireInterval = 1.1f,
            reloadTime = 3.2f,
            baseSpread = 0.006f,
            moveSpread = 0.09f,
            recoilPitch = 1.6f,
            recoilYaw = 0.9f
        };
    }

    public static class RebornWeaponSave
    {
        private const string SaveKey = "REBORN_WEAPON_V1";
        private static RebornWeaponConfig current;

        public static RebornWeaponConfig Current
        {
            get
            {
                if (current == null) current = Load();
                return current;
            }
        }

        public static RebornWeaponConfig Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                try
                {
                    return JsonUtility.FromJson<RebornWeaponConfig>(json);
                }
                catch (Exception)
                {
                    // Ignore corrupted saves and fall through to defaults.
                }
            }
            return new RebornWeaponConfig();
        }

        public static void Save(RebornWeaponConfig config)
        {
            current = config;
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(config));
            PlayerPrefs.Save();
        }

        public static void Apply(WeaponDefinition[] defs)
        {
            if (defs == null || defs.Length < 3) return;
            RebornWeaponConfig config = Current;
            ApplyStats(defs[0], config.rifle);
            ApplyStats(defs[1], config.pistol);
            ApplyStats(defs[2], config.sniper);
        }

        private static void ApplyStats(WeaponDefinition def, RebornWeaponStats stats)
        {
            def.damageHead = stats.damageHead;
            def.damageBody = stats.damageBody;
            def.damageLeg = stats.damageLeg;
            def.magazineSize = stats.magazineSize;
            def.fireInterval = stats.fireInterval;
            def.reloadTime = stats.reloadTime;
            def.baseSpread = stats.baseSpread;
            def.moveSpread = stats.moveSpread;
            def.recoilPitch = stats.recoilPitch;
            def.recoilYaw = stats.recoilYaw;
        }
    }

    [Serializable]
    public class RebornCrosshairConfig
    {
        public bool followWeaponColor = true;
        public int colorIndex = 0;
        public float thickness = 2f;
        public float length = 10f;
        public float gap = 4f;
        public bool dotEnabled = true;
        public float dotSize = 3f;
        public bool outlineEnabled = true;
        public float opacity = 1f;
        public float spreadScale = 1f;
    }

    public static class GunSoundConfig
    {
        private const string SaveKey = "REBORN_GUNSOUND_V2";
        private static int current = -1;

        public static int Current
        {
            get
            {
                if (current < 0) current = PlayerPrefs.GetInt(SaveKey, 3);
                return current;
            }
        }

        public static void Save(int index)
        {
            current = index;
            PlayerPrefs.SetInt(SaveKey, index);
            PlayerPrefs.Save();
        }

        public static string[] VariantNames = { "SV1 合成-清脆", "SV2 手枪原声", "SV3 左轮重音", "SV4 机枪连发", "SV5 黑火药-闷响" };

        public static string CurrentName
        {
            get
            {
                int i = Mathf.Clamp(Current, 0, VariantNames.Length - 1);
                return VariantNames[i];
            }
        }
    }
    public static class RebornCrosshairSave
    {
        private const string SaveKey = "REBORN_CROSSHAIR_V1";
        private static RebornCrosshairConfig current;

        public static RebornCrosshairConfig Current
        {
            get
            {
                if (current == null) current = Load();
                return current;
            }
        }

        public static RebornCrosshairConfig Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                try
                {
                    return JsonUtility.FromJson<RebornCrosshairConfig>(json);
                }
                catch (Exception)
                {
                    // Ignore corrupted saves and fall through to defaults.
                }
            }
            return new RebornCrosshairConfig();
        }

        public static void Save(RebornCrosshairConfig config)
        {
            current = config;
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(config));
            PlayerPrefs.Save();
        }

        public static Color ResolveColor(RebornCrosshairConfig config, Color weaponColor)
        {
            if (config == null) return weaponColor;
            if (config.followWeaponColor) return weaponColor;
            switch (config.colorIndex)
            {
                case 0: return Color.green;
                case 1: return Color.yellow;
                case 2: return Color.red;
                case 3: return Color.white;
                case 4: return new Color(0f, 1f, 1f, 1f);
                case 5: return new Color(1f, 0.3f, 0.7f, 1f);
                default: return Color.green;
            }
        }
    }
}
