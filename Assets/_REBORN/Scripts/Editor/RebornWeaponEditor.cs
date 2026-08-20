using UnityEditor;
using UnityEngine;

namespace Reborn.EditorTools
{
    public class RebornWeaponEditor : EditorWindow
    {
        private WeaponDefinition rifle;
        private WeaponDefinition pistol;
        private WeaponDefinition sniper;
        private Vector2 scroll;

        [MenuItem("REBORN/武器数值调整")]
        public static void Open()
        {
            GetWindow<RebornWeaponEditor>("武器数值调整");
        }

        private void OnEnable()
        {
            LoadAssets();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("REBORN 武器数值调整", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            scroll = EditorGUILayout.BeginScrollView(scroll);
            DrawWeapon("步枪（1）", rifle);
            DrawWeapon("手枪（2）", pistol);
            DrawWeapon("狙击（3）", sniper);
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("保存数值"))
            {
                SaveAssets();
            }
            if (GUILayout.Button("恢复推荐数值"))
            {
                ApplyRecommended();
                SaveAssets();
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawWeapon(string title, WeaponDefinition w)
        {
            if (w == null) return;
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            w.damageHead = EditorGUILayout.IntField("爆头伤害", w.damageHead);
            w.damageBody = EditorGUILayout.IntField("身体伤害", w.damageBody);
            w.damageLeg = EditorGUILayout.IntField("腿部伤害", w.damageLeg);
            w.magazineSize = EditorGUILayout.IntField("弹匣容量", w.magazineSize);
            w.fireInterval = EditorGUILayout.FloatField("射击间隔（秒）", w.fireInterval);
            w.reloadTime = EditorGUILayout.FloatField("换弹时间（秒）", w.reloadTime);
            w.baseSpread = EditorGUILayout.FloatField("基础散布", w.baseSpread);
            w.moveSpread = EditorGUILayout.FloatField("移动散布", w.moveSpread);
            w.recoilPitch = EditorGUILayout.FloatField("后坐力上跳", w.recoilPitch);
            w.recoilYaw = EditorGUILayout.FloatField("后坐力左右", w.recoilYaw);
            w.adsSpreadMultiplier = EditorGUILayout.FloatField("开镜散布倍率", w.adsSpreadMultiplier);
            EditorGUILayout.Space();
        }

        private void LoadAssets()
        {
            rifle = AssetDatabase.LoadAssetAtPath<WeaponDefinition>("Assets/_REBORN/Resources/Weapons/Weapon_Rifle.asset");
            pistol = AssetDatabase.LoadAssetAtPath<WeaponDefinition>("Assets/_REBORN/Resources/Weapons/Weapon_Pistol.asset");
            sniper = AssetDatabase.LoadAssetAtPath<WeaponDefinition>("Assets/_REBORN/Resources/Weapons/Weapon_Sniper.asset");
        }

        private void SaveAssets()
        {
            EditorUtility.SetDirty(rifle);
            EditorUtility.SetDirty(pistol);
            EditorUtility.SetDirty(sniper);
            AssetDatabase.SaveAssets();
            Debug.Log("REBORN weapon values saved.");
        }

        private void ApplyRecommended()
        {
            if (rifle != null)
            {
                rifle.recoilPitch = 0.6f;
                rifle.recoilYaw = 0.3f;
                rifle.baseSpread = 0.018f;
                rifle.moveSpread = 0.07f;
                rifle.damageHead = 120;
                rifle.damageBody = 40;
                rifle.damageLeg = 28;
            }
            if (pistol != null)
            {
                pistol.recoilPitch = 0.45f;
                pistol.recoilYaw = 0.2f;
                pistol.baseSpread = 0.02f;
                pistol.moveSpread = 0.08f;
                pistol.damageHead = 180;
                pistol.damageBody = 28;
                pistol.damageLeg = 20;
            }
            if (sniper != null)
            {
                sniper.recoilPitch = 1.6f;
                sniper.recoilYaw = 0.9f;
                sniper.baseSpread = 0.006f;
                sniper.moveSpread = 0.09f;
                sniper.damageHead = 400;
                sniper.damageBody = 150;
                sniper.damageLeg = 90;
            }
        }
    }
}