using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Reborn.EditorTools
{
    public static class RebornSceneBuilder
    {
        private const string SceneDir = "Assets/_REBORN/Scenes";
        private const string ScenePath = SceneDir + "/REBORN_Main.unity";

        [MenuItem("REBORN/一键搭建正式场景")]
        public static void CreateScene()
        {
            EnsureFolder(SceneDir);
            AssetDatabase.DeleteAsset(ScenePath);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject go = new GameObject("REBORN_GameManager");
            go.AddComponent<RebornGameManager>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorSceneManager.OpenScene(ScenePath);
            Selection.activeGameObject = go;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("REBORN formal scene created: " + ScenePath);
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = folder.Substring(0, folder.LastIndexOf('/'));
            string name = folder.Substring(folder.LastIndexOf('/') + 1);
            if (!AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    public static class RebornAssetFactory
    {
        [MenuItem("REBORN/生成武器与资源")]
        public static void RunAll()
        {
            CreateWeaponAssets();
            CreateRuntimeCopies();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateWeaponAssets()
        {
            string dir = "Assets/_REBORN/Resources/Weapons";
            if (!AssetDatabase.IsValidFolder("Assets/_REBORN/Resources"))
            {
                AssetDatabase.CreateFolder("Assets/_REBORN", "Resources");
            }
            if (!AssetDatabase.IsValidFolder(dir))
            {
                AssetDatabase.CreateFolder("Assets/_REBORN/Resources", "Weapons");
            }

            WeaponDefinition rifle = ScriptableObject.CreateInstance<WeaponDefinition>();
            rifle.weaponName = "Rifle";
            rifle.modelKey = "Rifle";
            rifle.crosshairColor = Color.green;
            rifle.damageHead = 120; rifle.damageBody = 40; rifle.damageLeg = 28;
            rifle.magazineSize = 30; rifle.fireInterval = 0.11f; rifle.reloadTime = 2.2f;
            rifle.weaponRange = 120f; rifle.baseSpread = 0.018f; rifle.moveSpread = 0.07f;
            rifle.recoilPitch = 0.6f; rifle.recoilYaw = 0.3f; rifle.autoFire = true; rifle.canScope = false;
            SaveAsset(rifle, dir + "/Weapon_Rifle.asset");

            WeaponDefinition pistol = ScriptableObject.CreateInstance<WeaponDefinition>();
            pistol.weaponName = "Pistol";
            pistol.modelKey = "Pistol";
            pistol.crosshairColor = Color.yellow;
            pistol.damageHead = 180; pistol.damageBody = 28; pistol.damageLeg = 20;
            pistol.magazineSize = 15; pistol.fireInterval = 0.18f; pistol.reloadTime = 1.4f;
            pistol.weaponRange = 80f; pistol.baseSpread = 0.02f; pistol.moveSpread = 0.08f;
            pistol.recoilPitch = 0.45f; pistol.recoilYaw = 0.2f; pistol.autoFire = false; pistol.canScope = false;
            SaveAsset(pistol, dir + "/Weapon_Pistol.asset");

            WeaponDefinition sniper = ScriptableObject.CreateInstance<WeaponDefinition>();
            sniper.weaponName = "Sniper";
            sniper.modelKey = "Sniper";
            sniper.crosshairColor = Color.red;
            sniper.damageHead = 400; sniper.damageBody = 150; sniper.damageLeg = 90;
            sniper.magazineSize = 5; sniper.fireInterval = 1.1f; sniper.reloadTime = 3.2f;
            sniper.weaponRange = 200f; sniper.baseSpread = 0.006f; sniper.moveSpread = 0.09f;
            sniper.recoilPitch = 1.6f; sniper.recoilYaw = 0.9f; sniper.autoFire = false;
            sniper.canScope = true; sniper.scopeFov = 35f;
            SaveAsset(sniper, dir + "/Weapon_Sniper.asset");
        }

        private static void CreateRuntimeCopies()
        {
            string resourcesDir = "Assets/_REBORN/Resources";
            if (!AssetDatabase.IsValidFolder(resourcesDir))
            {
                AssetDatabase.CreateFolder("Assets/_REBORN", "Resources");
            }

            GameObject ak = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Gun/Ak-47.fbx");
            if (ak != null)
            {
                GameObject inst = Object.Instantiate(ak);
                PrefabUtility.SaveAsPrefabAsset(inst, resourcesDir + "/REBORN_AK47.prefab");
                Object.DestroyImmediate(inst);
            }

            string[] audioGuids = AssetDatabase.FindAssets("Player GunShot t:AudioClip", new[] { "Assets/Audio" });
            if (audioGuids.Length > 0)
            {
                string src = AssetDatabase.GUIDToAssetPath(audioGuids[0]);
                string dst = resourcesDir + "/REBORN_Gunshot.wav";
                if (!AssetDatabase.LoadAssetAtPath<AudioClip>(dst))
                {
                    AssetDatabase.CopyAsset(src, dst);
                }
            }
        }

        private static void SaveAsset(Object asset, string path)
        {
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(asset, path);
        }
    }
}