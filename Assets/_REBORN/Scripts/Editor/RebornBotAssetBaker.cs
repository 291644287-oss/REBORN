using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Reborn.EditorTools
{
    public static class RebornBotAssetBaker
    {
        private const string ResourcesDir = "Assets/_REBORN/Resources";
        private const string ControllerPath = ResourcesDir + "/RebornBotAnimator.controller";
        private const string PrefabPath = ResourcesDir + "/RebornBotPolice.prefab";
        private const string RobotXPrefabPath = ResourcesDir + "/RebornBotRobotX.prefab";
        private const string RobotYPrefabPath = ResourcesDir + "/RebornBotRobotY.prefab";
        private const string ModelPath = "Assets/Models/Policeman/Policeman.fbx";
        private const string RobotXModelPath = "Assets/Models/Robot_X/X_Bot.fbx";
        private const string RobotYModelPath = "Assets/Models/Robot_Y/Y_Bot.fbx";

        [InitializeOnLoadMethod]
        private static void AutoEnsure()
        {
            if (SessionState.GetBool("REBORN_BOT_ASSETS_OK", false)) return;
            EditorApplication.delayCall += () =>
            {
                bool missing = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath) == null ||
                               AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null ||
                               AssetDatabase.LoadAssetAtPath<GameObject>(RobotXPrefabPath) == null ||
                               AssetDatabase.LoadAssetAtPath<GameObject>(RobotYPrefabPath) == null;
                if (missing)
                {
                    CreateAll();
                }
                SessionState.SetBool("REBORN_BOT_ASSETS_OK", true);
            };
        }

        [MenuItem("REBORN/生成警察Bot资源")]
        public static void CreateAll()
        {
            CreateController();
            CreatePrefab(ModelPath, PrefabPath, "police");
            CreatePrefab(RobotXModelPath, RobotXPrefabPath, "robot-x");
            CreatePrefab(RobotYModelPath, RobotYPrefabPath, "robot-y");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("REBORN bot assets ready.");
        }

        private static void CreateController()
        {
            EnsureFolder(ResourcesDir);
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            {
                AssetDatabase.DeleteAsset(ControllerPath);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("State", AnimatorControllerParameterType.Int);
            AnimatorStateMachine root = controller.layers[0].stateMachine;

            AnimatorState idleState = AddState(root, "Idle", LoadClip("Assets/Models/Policeman/Policeman@idle.fbx", "idle"), new Vector3(0f, 0f, 0f));
            AnimatorState walkState = AddState(root, "Walk", LoadClip("Assets/Models/Policeman/Policeman@walk_forward.fbx", "walk_forward"), new Vector3(80f, 0f, 0f));
            AnimatorState runState = AddState(root, "Run", LoadClip("Assets/Models/Policeman/Policeman@run_forward.fbx", "run_forward"), new Vector3(160f, 0f, 0f));
            AnimatorState fireState = AddState(root, "Fire", LoadClip("Assets/Models/Policeman/Policeman@firing_rifle.fbx", "firing_rifle"), new Vector3(240f, 0f, 0f));
            AnimatorState deathState = AddState(root, "Death", LoadClip("Assets/Models/Policeman/Policeman@rifle_run_to_dying.fbx", "rifle_run_to_dying"), new Vector3(320f, 0f, 0f));
            root.defaultState = idleState;

            AddAnyTransition(root, idleState, 0);
            AddAnyTransition(root, walkState, 1);
            AddAnyTransition(root, runState, 2);
            AddAnyTransition(root, fireState, 3);
            AddAnyTransition(root, deathState, 4);
        }

        private static AnimatorState AddState(AnimatorStateMachine sm, string name, AnimationClip clip, Vector3 pos)
        {
            AnimatorState state = sm.AddState(name, pos);
            state.motion = clip;
            state.writeDefaultValues = true;
            return state;
        }

        private static void AddAnyTransition(AnimatorStateMachine sm, AnimatorState dst, int stateValue)
        {
            AnimatorStateTransition transition = sm.AddAnyStateTransition(dst);
            transition.hasExitTime = false;
            transition.duration = 0.12f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(AnimatorConditionMode.Equals, stateValue, "State");
        }

        private static AnimationClip LoadClip(string path, string clipName)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            for (int i = 0; i < assets.Length; i++)
            {
                AnimationClip clip = assets[i] as AnimationClip;
                if (clip != null && clip.name == clipName) return clip;
            }
            return null;
        }

        private static void CreatePrefab(string modelPath, string prefabPath, string label)
        {
            EnsureFolder(ResourcesDir);
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (src == null)
            {
                Debug.LogWarning("REBORN bot model missing: " + modelPath);
                return;
            }

            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
            if (inst == null) return;

            Animator anim = inst.GetComponent<Animator>();
            if (anim == null) anim = inst.AddComponent<Animator>();
            anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
            anim.applyRootMotion = false;

            CapsuleCollider body = inst.GetComponent<CapsuleCollider>();
            if (body == null) body = inst.AddComponent<CapsuleCollider>();
            body.center = new Vector3(0f, 0.95f, 0f);
            body.height = 1.8f;
            body.radius = 0.35f;

            Transform head = inst.transform.Find("HeadHit");
            if (head == null)
            {
                GameObject headGo = new GameObject("HeadHit");
                headGo.transform.SetParent(inst.transform, false);
                head = headGo.transform;
            }
            head.localPosition = new Vector3(0f, 1.72f, 0.05f);
            SphereCollider headCol = head.GetComponent<SphereCollider>();
            if (headCol == null) headCol = head.gameObject.AddComponent<SphereCollider>();
            headCol.radius = 0.22f;

            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
            {
                AssetDatabase.DeleteAsset(prefabPath);
            }
            PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
            Object.DestroyImmediate(inst);
            Debug.Log("REBORN bot prefab generated: " + label);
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
}
