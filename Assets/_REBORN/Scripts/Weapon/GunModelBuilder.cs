using UnityEngine;

namespace Reborn
{
    public static class GunModelBuilder
    {
        public static GameObject Build(WeaponDefinition def, Transform parent)
        {
            if (def == null)
            {
                return null;
            }

            GameObject root = new GameObject("Gun_" + def.weaponName);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0.24f, -0.22f, 0.58f);
            root.transform.localRotation = Quaternion.identity;

            if (def.modelKey == "Rifle")
            {
                BuildRifle(root.transform);
            }
            else if (def.modelKey == "Pistol")
            {
                BuildPistol(root.transform);
            }
            else
            {
                BuildSniper(root.transform);
            }
            return root;
        }

        private static void BuildRifle(Transform parent)
        {
            GameObject prefab = Resources.Load<GameObject>("REBORN_AK47");
            if (prefab != null)
            {
                GameObject inst = Object.Instantiate(prefab, parent);
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
                inst.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
                Part(parent, "OpticRail", PrimitiveType.Cube, new Vector3(0.06f, 0.05f, 0.22f), new Vector3(0f, 0.2f, 0.02f), new Color(0.08f, 0.08f, 0.09f));
                Part(parent, "Foregrip", PrimitiveType.Cube, new Vector3(0.07f, 0.14f, 0.12f), new Vector3(0f, -0.18f, -0.32f), new Color(0.1f, 0.12f, 0.13f));
                return;
            }

            Color dark = new Color(0.12f, 0.13f, 0.15f);
            Color wood = new Color(0.42f, 0.25f, 0.12f);
            Part(parent, "Receiver", PrimitiveType.Cube, new Vector3(0.11f, 0.16f, 0.62f), new Vector3(0f, 0.02f, -0.08f), dark);
            Part(parent, "Barrel", PrimitiveType.Cylinder, new Vector3(0.045f, 0.32f, 0.045f), new Vector3(0f, 0.05f, -0.45f), dark).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "Magazine", PrimitiveType.Cube, new Vector3(0.08f, 0.24f, 0.14f), new Vector3(0f, -0.18f, -0.08f), dark);
            Part(parent, "Stock", PrimitiveType.Cube, new Vector3(0.1f, 0.14f, 0.3f), new Vector3(0f, -0.02f, 0.24f), wood);
            Part(parent, "Grip", PrimitiveType.Cube, new Vector3(0.08f, 0.18f, 0.1f), new Vector3(0f, -0.13f, 0.02f), wood).transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
            Part(parent, "Sight", PrimitiveType.Cube, new Vector3(0.04f, 0.06f, 0.14f), new Vector3(0f, 0.13f, -0.14f), Color.black);
            Part(parent, "Muzzle", PrimitiveType.Cube, new Vector3(0.05f, 0.05f, 0.12f), new Vector3(0f, 0.04f, -0.72f), new Color(0.35f, 0.35f, 0.36f));
        }

        private static void BuildPistol(Transform parent)
        {
            Color steel = new Color(0.32f, 0.33f, 0.36f);
            Color dark = new Color(0.14f, 0.15f, 0.17f);
            Color grip = new Color(0.1f, 0.09f, 0.08f);
            Part(parent, "Frame", PrimitiveType.Cube, new Vector3(0.075f, 0.1f, 0.32f), new Vector3(0f, 0.02f, 0f), steel);
            Part(parent, "Slide", PrimitiveType.Cube, new Vector3(0.082f, 0.06f, 0.28f), new Vector3(0f, 0.09f, 0f), dark);
            Part(parent, "SlideSerration1", PrimitiveType.Cube, new Vector3(0.084f, 0.055f, 0.018f), new Vector3(0f, 0.09f, 0.06f), new Color(0.08f, 0.08f, 0.09f));
            Part(parent, "SlideSerration2", PrimitiveType.Cube, new Vector3(0.084f, 0.055f, 0.018f), new Vector3(0f, 0.09f, 0.09f), new Color(0.08f, 0.08f, 0.09f));
            Part(parent, "SlideSerration3", PrimitiveType.Cube, new Vector3(0.084f, 0.055f, 0.018f), new Vector3(0f, 0.09f, 0.12f), new Color(0.08f, 0.08f, 0.09f));
            Part(parent, "Barrel", PrimitiveType.Cylinder, new Vector3(0.026f, 0.13f, 0.026f), new Vector3(0f, 0.08f, -0.22f), steel).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "GuideRod", PrimitiveType.Cube, new Vector3(0.018f, 0.018f, 0.08f), new Vector3(0f, 0.06f, -0.28f), new Color(0.2f, 0.21f, 0.22f));
            Part(parent, "FrontSight", PrimitiveType.Cube, new Vector3(0.02f, 0.045f, 0.02f), new Vector3(0f, 0.135f, -0.14f), Color.black);
            Part(parent, "RearSight", PrimitiveType.Cube, new Vector3(0.05f, 0.04f, 0.025f), new Vector3(0f, 0.125f, 0.1f), Color.black);
            Part(parent, "Grip", PrimitiveType.Cube, new Vector3(0.07f, 0.2f, 0.12f), new Vector3(0f, -0.11f, 0.02f), grip).transform.localRotation = Quaternion.Euler(14f, 0f, 0f);
            Part(parent, "GripPanelL", PrimitiveType.Cube, new Vector3(0.02f, 0.13f, 0.11f), new Vector3(-0.035f, -0.1f, 0.02f), dark);
            Part(parent, "GripPanelR", PrimitiveType.Cube, new Vector3(0.02f, 0.13f, 0.11f), new Vector3(0.035f, -0.1f, 0.02f), dark);
            Part(parent, "Magazine", PrimitiveType.Cube, new Vector3(0.06f, 0.13f, 0.09f), new Vector3(0f, -0.18f, 0f), dark);
            Part(parent, "MagazineBase", PrimitiveType.Cube, new Vector3(0.066f, 0.025f, 0.1f), new Vector3(0f, -0.24f, 0.01f), grip);
            Part(parent, "TriggerGuard", PrimitiveType.Cube, new Vector3(0.02f, 0.05f, 0.07f), new Vector3(0f, -0.1f, 0.08f), dark);
            Part(parent, "Trigger", PrimitiveType.Cube, new Vector3(0.015f, 0.04f, 0.015f), new Vector3(0f, -0.05f, 0.09f), Color.black);
            Part(parent, "Hammer", PrimitiveType.Cube, new Vector3(0.04f, 0.035f, 0.015f), new Vector3(0f, 0.06f, 0.16f), dark);
            Part(parent, "EjectionPort", PrimitiveType.Cube, new Vector3(0.08f, 0.02f, 0.05f), new Vector3(0f, 0.12f, -0.03f), new Color(0.06f, 0.06f, 0.07f));
            Part(parent, "Rail", PrimitiveType.Cube, new Vector3(0.07f, 0.02f, 0.1f), new Vector3(0f, 0.01f, -0.12f), dark);
            Part(parent, "MuzzleTip", PrimitiveType.Cylinder, new Vector3(0.03f, 0.035f, 0.03f), new Vector3(0f, 0.08f, -0.29f), new Color(0.2f, 0.21f, 0.22f)).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }
        private static void BuildSniper(Transform parent)
        {
            Color olive = new Color(0.24f, 0.28f, 0.18f);
            Color dark = new Color(0.12f, 0.13f, 0.15f);
            Color steel = new Color(0.32f, 0.33f, 0.36f);
            Color wood = new Color(0.16f, 0.14f, 0.11f);
            Part(parent, "Receiver", PrimitiveType.Cube, new Vector3(0.1f, 0.15f, 0.75f), new Vector3(0f, 0.02f, -0.12f), olive);
            Part(parent, "Barrel", PrimitiveType.Cylinder, new Vector3(0.035f, 0.62f, 0.035f), new Vector3(0f, 0.06f, -0.75f), dark).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "BarrelFlute1", PrimitiveType.Cube, new Vector3(0.04f, 0.04f, 0.06f), new Vector3(0f, 0.06f, -0.62f), steel);
            Part(parent, "BarrelFlute2", PrimitiveType.Cube, new Vector3(0.04f, 0.04f, 0.06f), new Vector3(0f, 0.06f, -0.78f), steel);
            Part(parent, "MuzzleBrake", PrimitiveType.Cube, new Vector3(0.06f, 0.06f, 0.16f), new Vector3(0f, 0.06f, -1.1f), dark);
            Part(parent, "MuzzleBrakePort", PrimitiveType.Cube, new Vector3(0.065f, 0.02f, 0.06f), new Vector3(0f, 0.06f, -1.1f), new Color(0.05f, 0.05f, 0.06f));
            Part(parent, "ScopeMount", PrimitiveType.Cube, new Vector3(0.09f, 0.07f, 0.14f), new Vector3(0f, 0.22f, -0.08f), dark);
            Part(parent, "ScopeBody", PrimitiveType.Cylinder, new Vector3(0.055f, 0.26f, 0.055f), new Vector3(0f, 0.17f, -0.08f), Color.black).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "ScopeFront", PrimitiveType.Cylinder, new Vector3(0.06f, 0.08f, 0.06f), new Vector3(0f, 0.17f, -0.21f), dark).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "ScopeRear", PrimitiveType.Cylinder, new Vector3(0.062f, 0.07f, 0.062f), new Vector3(0f, 0.17f, 0.03f), dark).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "ScopeRing1", PrimitiveType.Cylinder, new Vector3(0.075f, 0.05f, 0.075f), new Vector3(0f, 0.17f, -0.2f), steel).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "ScopeRing2", PrimitiveType.Cylinder, new Vector3(0.075f, 0.05f, 0.075f), new Vector3(0f, 0.17f, 0.02f), steel).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "ScopeTurret", PrimitiveType.Cube, new Vector3(0.05f, 0.06f, 0.05f), new Vector3(0f, 0.23f, -0.08f), dark);
            Part(parent, "ScopeDial", PrimitiveType.Cube, new Vector3(0.06f, 0.03f, 0.06f), new Vector3(0f, 0.27f, -0.08f), steel);
            Part(parent, "ScopeLensRing", PrimitiveType.Cylinder, new Vector3(0.064f, 0.02f, 0.064f), new Vector3(0f, 0.17f, -0.25f), Color.black).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "Stock", PrimitiveType.Cube, new Vector3(0.1f, 0.14f, 0.36f), new Vector3(0f, -0.02f, 0.3f), wood);
            Part(parent, "CheekPad", PrimitiveType.Cube, new Vector3(0.09f, 0.055f, 0.26f), new Vector3(0f, -0.09f, 0.31f), dark);
            Part(parent, "Buttpad", PrimitiveType.Cube, new Vector3(0.105f, 0.15f, 0.03f), new Vector3(0f, -0.02f, 0.49f), Color.black);
            Part(parent, "Magazine", PrimitiveType.Cube, new Vector3(0.08f, 0.17f, 0.15f), new Vector3(0f, -0.13f, -0.05f), dark);
            Part(parent, "MagazineFloorPlate", PrimitiveType.Cube, new Vector3(0.085f, 0.025f, 0.16f), new Vector3(0f, -0.21f, -0.05f), steel);
            Part(parent, "BipodBase", PrimitiveType.Cube, new Vector3(0.06f, 0.05f, 0.08f), new Vector3(0f, -0.12f, -0.62f), Color.black);
            Part(parent, "BipodLegL", PrimitiveType.Cube, new Vector3(0.035f, 0.25f, 0.035f), new Vector3(-0.06f, -0.28f, -0.62f), dark).transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
            Part(parent, "BipodLegR", PrimitiveType.Cube, new Vector3(0.035f, 0.25f, 0.035f), new Vector3(0.06f, -0.28f, -0.62f), dark).transform.localRotation = Quaternion.Euler(0f, 0f, -18f);
            Part(parent, "BoltHandle", PrimitiveType.Cylinder, new Vector3(0.02f, 0.1f, 0.02f), new Vector3(0.1f, 0.1f, 0.03f), steel).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(parent, "BoltKnob", PrimitiveType.Sphere, new Vector3(0.035f, 0.035f, 0.035f), new Vector3(0.13f, 0.1f, 0.03f), Color.black);
            Part(parent, "TopRail", PrimitiveType.Cube, new Vector3(0.1f, 0.02f, 0.2f), new Vector3(0f, 0.25f, -0.08f), dark);
            Part(parent, "FrontSight", PrimitiveType.Cube, new Vector3(0.025f, 0.04f, 0.025f), new Vector3(0f, 0.13f, -0.58f), Color.black);
            Part(parent, "RearSight", PrimitiveType.Cube, new Vector3(0.04f, 0.04f, 0.02f), new Vector3(0f, 0.13f, 0.08f), Color.black);
        }
        private static GameObject Part(Transform parent, string name, PrimitiveType type, Vector3 scale, Vector3 pos, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localScale = scale;
            go.transform.localPosition = pos;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = CreateMaterial(color);
            }
            return go;
        }

        public static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = Shader.Find("Legacy Shaders/Diffuse");
            }
            Material mat = new Material(shader);
            mat.color = color;
            return mat;
        }
    }
}
