using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;

namespace Reborn
{
    public class MapData
    {
        public GameObject Root;
        public string MapName = "City Arena";
        public Vector3 PlayerSpawn;
        public List<Vector3> BotSpawns = new List<Vector3>();
        public List<Vector4> BuildingRects = new List<Vector4>();
        public List<Vector3> PatrolWaypoints = new List<Vector3>();
        public Bounds ArenaBounds;
        public NavMeshSurface NavSurface;
    }

    public struct MapThemeColors
    {
        public Color Ground;
        public Color Wall;
        public Color Building;
        public Color Accent;
        public Color Crate;
        public Color Dark;
        public Color Roof;
        public Color Ramp;
    }

    public static class MapBuilder
    {
        public static MapData Build(RebornMapTheme theme, Transform parent)
        {
            GameObject root = new GameObject("Map_" + theme);
            root.transform.SetParent(parent, false);

            MapData data = new MapData();
            data.Root = root;
            data.ArenaBounds = new Bounds(Vector3.zero, new Vector3(230f, 60f, 170f));

            if (theme == RebornMapTheme.City)
            {
                BuildCity(root.transform, data);
            }
            else if (theme == RebornMapTheme.Desert)
            {
                BuildDesert(root.transform, data);
            }
            else
            {
                BuildJungle(root.transform, data);
            }

            NavMeshSurface nav = root.AddComponent<NavMeshSurface>();
            nav.collectObjects = CollectObjects.Children;
            nav.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            nav.BuildNavMesh();
            data.NavSurface = nav;
            return data;
        }

        private static void BuildCity(Transform root, MapData data)
        {
            data.MapName = "城市竞技场";
            MapThemeColors c;
            c.Ground = new Color(0.28f, 0.3f, 0.34f);
            c.Wall = new Color(0.45f, 0.46f, 0.5f);
            c.Building = new Color(0.55f, 0.42f, 0.3f);
            c.Accent = new Color(0.18f, 0.45f, 0.72f);
            c.Crate = new Color(0.62f, 0.45f, 0.25f);
            c.Dark = new Color(0.2f, 0.22f, 0.26f);
            c.Roof = new Color(0.5f, 0.5f, 0.55f);
            c.Ramp = new Color(0.42f, 0.4f, 0.38f);
            BuildCompetitiveLayout(root, data, c);
        }

        private static void BuildDesert(Transform root, MapData data)
        {
            data.MapName = "荒漠遗迹";
            MapThemeColors c;
            c.Ground = new Color(0.76f, 0.65f, 0.42f);
            c.Wall = new Color(0.55f, 0.42f, 0.3f);
            c.Building = new Color(0.55f, 0.42f, 0.3f);
            c.Accent = new Color(0.78f, 0.55f, 0.3f);
            c.Crate = new Color(0.5f, 0.42f, 0.3f);
            c.Dark = new Color(0.4f, 0.32f, 0.25f);
            c.Roof = new Color(0.68f, 0.55f, 0.4f);
            c.Ramp = new Color(0.45f, 0.36f, 0.28f);
            BuildCompetitiveLayout(root, data, c);
        }

        private static void BuildJungle(Transform root, MapData data)
        {
            data.MapName = "丛林遗迹";
            MapThemeColors c;
            c.Ground = new Color(0.34f, 0.5f, 0.25f);
            c.Wall = new Color(0.42f, 0.45f, 0.4f);
            c.Building = new Color(0.42f, 0.45f, 0.4f);
            c.Accent = new Color(0.12f, 0.55f, 0.5f);
            c.Crate = new Color(0.5f, 0.36f, 0.22f);
            c.Dark = new Color(0.22f, 0.3f, 0.2f);
            c.Roof = new Color(0.36f, 0.42f, 0.32f);
            c.Ramp = new Color(0.3f, 0.36f, 0.26f);
            BuildCompetitiveLayout(root, data, c);
        }

        private static void BuildCompetitiveLayout(Transform root, MapData data, MapThemeColors c)
        {
            Cube(root, "Ground", new Vector3(0f, -1f, 0f), new Vector3(230f, 2f, 170f), c.Ground);
            Wall(root, new Vector3(0f, 5f, -86f), new Vector3(232f, 10f, 1f), c.Wall);
            Wall(root, new Vector3(0f, 5f, 86f), new Vector3(232f, 10f, 1f), c.Wall);
            Wall(root, new Vector3(-116f, 5f, 0f), new Vector3(1f, 10f, 174f), c.Wall);
            Wall(root, new Vector3(116f, 5f, 0f), new Vector3(1f, 10f, 174f), c.Wall);

            data.BuildingRects.Add(new Vector4(0f, -24f, 20f, 34f));
            BuildCentralComplex(root, c);
            BuildSite(root, -58f, -52f, c);
            BuildSite(root, 58f, -52f, c);
            BuildMidCover(root, c);
            BuildLane(root, -35f, c.Crate);
            BuildLane(root, 35f, c.Crate);
            BuildLane(root, -75f, c.Building);
            BuildLane(root, 75f, c.Building);
            BuildElevatedWalkway(root, c);

            data.BuildingRects.Add(new Vector4(0f, 42f, 14f, 12f));
            data.BuildingRects.Add(new Vector4(-90f, 25f, 16f, 16f));
            data.BuildingRects.Add(new Vector4(90f, 25f, 16f, 16f));
            data.BuildingRects.Add(new Vector4(-70f, -25f, 12f, 14f));
            data.BuildingRects.Add(new Vector4(70f, -25f, 12f, 14f));
            data.BuildingRects.Add(new Vector4(-35f, 60f, 10f, 12f));
            data.BuildingRects.Add(new Vector4(35f, 60f, 10f, 12f));
            BuildOpenBuilding(root, new Vector3(0f, 0f, 42f), new Vector3(14f, 7f, 12f), c.Building);
            BuildOpenBuilding(root, new Vector3(-90f, 0f, 25f), new Vector3(16f, 8f, 16f), c.Building);
            BuildOpenBuilding(root, new Vector3(90f, 0f, 25f), new Vector3(16f, 8f, 16f), c.Building);
            BuildOpenBuilding(root, new Vector3(-70f, 0f, -25f), new Vector3(12f, 7f, 14f), c.Building);
            BuildOpenBuilding(root, new Vector3(70f, 0f, -25f), new Vector3(12f, 7f, 14f), c.Building);
            BuildOpenBuilding(root, new Vector3(-35f, 0f, 60f), new Vector3(10f, 6f, 12f), c.Building);
            BuildOpenBuilding(root, new Vector3(35f, 0f, 60f), new Vector3(10f, 6f, 12f), c.Building);

            BuildTower(root, new Vector3(-95f, 0f, -40f), c);
            BuildTower(root, new Vector3(95f, 0f, -40f), c);
            BuildTower(root, new Vector3(-95f, 0f, 40f), c);
            BuildTower(root, new Vector3(95f, 0f, 40f), c);

            BuildMidCorridor(root, c);
            BuildSmallLanes(root, c);
            BuildCornerRooms(root, c);
            BuildSiteUpgrade(root, c);

            ScatterCrates(root, c);

            data.PlayerSpawn = new Vector3(0f, 0f, 64f);
            data.BotSpawns.Add(new Vector3(-58f, 1.5f, -52f));
            data.BotSpawns.Add(new Vector3(58f, 1.5f, -52f));
            data.BotSpawns.Add(new Vector3(0f, 0.2f, 56f));
            data.BotSpawns.Add(new Vector3(0f, 1.5f, 10f));
            data.BotSpawns.Add(new Vector3(-90f, 1.5f, 25f));
            data.BotSpawns.Add(new Vector3(90f, 1.5f, 25f));
            data.BotSpawns.Add(new Vector3(-70f, 1.5f, -25f));
            data.BotSpawns.Add(new Vector3(70f, 1.5f, -25f));
            data.BotSpawns.Add(new Vector3(-35f, 1.5f, 60f));
            data.BotSpawns.Add(new Vector3(35f, 1.5f, 60f));
            data.BotSpawns.Add(new Vector3(0f, 1.5f, 45f));

            data.PatrolWaypoints.Add(new Vector3(0f, 0f, 60f));
            data.PatrolWaypoints.Add(new Vector3(0f, 0f, -20f));
            data.PatrolWaypoints.Add(new Vector3(-35f, 0f, 0f));
            data.PatrolWaypoints.Add(new Vector3(35f, 0f, 0f));
            data.PatrolWaypoints.Add(new Vector3(-58f, 0f, -52f));
            data.PatrolWaypoints.Add(new Vector3(58f, 0f, -52f));
            data.PatrolWaypoints.Add(new Vector3(-90f, 0f, 20f));
            data.PatrolWaypoints.Add(new Vector3(90f, 0f, 20f));
            data.PatrolWaypoints.Add(new Vector3(0f, 0f, -60f));
            data.PatrolWaypoints.Add(new Vector3(0f, 0f, 30f));
        }

        private static void BuildCentralComplex(Transform root, MapThemeColors c)
        {
            BuildOpenBuilding(root, new Vector3(0f, 0f, -24f), new Vector3(20f, 10f, 34f), c.Building);

            Cube(root, "SecondFloor", new Vector3(0f, 4.5f, 8f), new Vector3(16f, 0.6f, 10f), c.Roof);
            BuildRamp(root, new Vector3(-10f, 0f, 8f), new Vector3(5f, 0.3f, 9f), -16f, c.Ramp);
            BuildRamp(root, new Vector3(10f, 0f, 8f), new Vector3(5f, 0.3f, 9f), 16f, c.Ramp);
            for (float x = -6f; x <= 6f; x += 4f)
            {
                Cube(root, "SecondWall", new Vector3(x, 6.3f, 8f), new Vector3(1.2f, 3f, 0.8f), c.Dark);
            }
        }

        private static void BuildSite(Transform root, float x, float z, MapThemeColors c)
        {
            Cube(root, "SitePad", new Vector3(x, 0.2f, z), new Vector3(16f, 0.4f, 16f), c.Accent);
            Cube(root, "SiteCrate1", new Vector3(x - 3f, 1.2f, z - 2f), new Vector3(2f, 2.4f, 2f), c.Crate);
            Cube(root, "SiteCrate2", new Vector3(x + 3f, 0.9f, z + 2f), new Vector3(1.6f, 1.8f, 2f), c.Crate);
            Cube(root, "SiteCrate3", new Vector3(x, 1.5f, z + 4f), new Vector3(3f, 3f, 1.5f), c.Crate);
            Cube(root, "SiteHigh", new Vector3(x - 5f, 2f, z + 1f), new Vector3(1.5f, 4f, 1.5f), c.Dark);
        }

        private static void BuildMidCover(Transform root, MapThemeColors c)
        {
            for (int i = 0; i < 9; i++)
            {
                float z = -56f + i * 10f;
                float x = i % 2 == 0 ? -6f : 6f;
                Cube(root, "MidCover", new Vector3(x, 1.5f, z), new Vector3(2.5f, 3f, 1.5f), c.Crate);
                if (i % 3 == 2)
                {
                    Cube(root, "MidLow", new Vector3(-x, 0.8f, z + 2f), new Vector3(3f, 1.6f, 1f), c.Dark);
                }
            }
        }

        private static void BuildLane(Transform root, float x, Color color)
        {
            for (int i = 0; i < 8; i++)
            {
                float z = -50f + i * 12f;
                float side = i % 2 == 0 ? 3.5f : -3.5f;
                Cube(root, "LaneCover", new Vector3(x + side, 1.5f, z), new Vector3(1.8f, 3f, 2.5f), color);
                if (i % 2 == 1)
                {
                    Cube(root, "LaneWall", new Vector3(x, 2f, z), new Vector3(1f, 4f, 1f), color);
                }
                if (i % 4 == 3)
                {
                    Cube(root, "LaneCrate", new Vector3(x - side, 0.9f, z - 2f), new Vector3(2f, 1.8f, 1.5f), color);
                }
            }
        }

        private static void BuildElevatedWalkway(Transform root, MapThemeColors c)
        {
            Cube(root, "Walkway", new Vector3(0f, 5f, -42f), new Vector3(120f, 0.6f, 6f), c.Roof);
            BuildRamp(root, new Vector3(-62f, 0f, -42f), new Vector3(7f, 0.3f, 10f), -18f, c.Ramp);
            BuildRamp(root, new Vector3(62f, 0f, -42f), new Vector3(7f, 0.3f, 10f), 18f, c.Ramp);
            for (float x = -45f; x <= 45f; x += 15f)
            {
                Cube(root, "WalkWall", new Vector3(x, 6f, -42f), new Vector3(1f, 1.2f, 1f), c.Dark);
            }
        }

        private static void BuildTower(Transform root, Vector3 center, MapThemeColors c)
        {
            float half = 3f;
            for (int i = 0; i < 4; i++)
            {
                float px = center.x + (i < 2 ? -half : half);
                float pz = center.z + (i % 2 == 0 ? -half : half);
                Cube(root, "TowerPillar", new Vector3(px, 2.5f, pz), new Vector3(1f, 5f, 1f), c.Dark);
            }
            Cube(root, "TowerPlatform", new Vector3(center.x, 4.8f, center.z), new Vector3(8f, 0.6f, 8f), c.Roof);
            BuildRamp(root, new Vector3(center.x + 6f, 0f, center.z), new Vector3(5f, 0.3f, 5f), 20f, c.Ramp);
            BuildRamp(root, new Vector3(center.x - 6f, 0f, center.z), new Vector3(5f, 0.3f, 5f), -20f, c.Ramp);
        }

        private static void BuildMidCorridor(Transform root, MapThemeColors c)
        {
            for (int z = -78; z <= 70; z += 12)
            {
                if (z > -42 && z < 12) continue;
                Wall(root, new Vector3(-4.5f, 2f, z), new Vector3(0.8f, 4f, 0.8f), c.Dark);
                Wall(root, new Vector3(4.5f, 2f, z), new Vector3(0.8f, 4f, 0.8f), c.Dark);
            }
            Cube(root, "MidPlatform", new Vector3(0f, 2.6f, 25f), new Vector3(8f, 0.4f, 6f), c.Roof);
            BuildRamp(root, new Vector3(0f, 0f, 31f), new Vector3(3f, 0.25f, 4f), -20f, c.Ramp);
            Cube(root, "MidHighCover", new Vector3(0f, 3.8f, 23f), new Vector3(1.2f, 2.6f, 1.2f), c.Dark);
        }

        private static void BuildSmallLanes(Transform root, MapThemeColors c)
        {
            for (float x = -35f; x <= 35f; x += 70f)
            {
                Cube(root, "SmallLaneWalk", new Vector3(x, 4.3f, 0f), new Vector3(4f, 0.5f, 110f), c.Roof);
                BuildRamp(root, new Vector3(x, 0f, -56f), new Vector3(4f, 0.25f, 6f), 26f, c.Ramp);
                BuildRamp(root, new Vector3(x, 0f, 56f), new Vector3(4f, 0.25f, 6f), -26f, c.Ramp);
                Cube(root, "SmallLaneCover", new Vector3(x, 5.2f, -20f), new Vector3(1.2f, 2.2f, 1.2f), c.Dark);
                Cube(root, "SmallLaneCover2", new Vector3(x, 5.2f, 25f), new Vector3(1.2f, 2.2f, 1.2f), c.Dark);
            }
        }

        private static void BuildCornerRooms(Transform root, MapThemeColors c)
        {
            BuildCornerRoom(root, new Vector3(-90f, 0f, -70f), c);
            BuildCornerRoom(root, new Vector3(90f, 0f, -70f), c);
            BuildCornerRoom(root, new Vector3(-90f, 0f, 70f), c);
            BuildCornerRoom(root, new Vector3(90f, 0f, 70f), c);
        }

        private static void BuildCornerRoom(Transform root, Vector3 center, MapThemeColors c)
        {
            BuildOpenBuilding(root, center, new Vector3(14f, 7f, 14f), c.Building);
            Cube(root, "CornerFloor2", new Vector3(center.x, 4.2f, center.z), new Vector3(10f, 0.5f, 10f), c.Roof);
            BuildRamp(root, new Vector3(center.x + 8f, 0f, center.z), new Vector3(4f, 0.25f, 5f), 24f, c.Ramp);
            Cube(root, "CornerWall2", new Vector3(center.x - 5f, 5.8f, center.z), new Vector3(1f, 2.6f, 10f), c.Dark);
        }

        private static void BuildSiteUpgrade(Transform root, MapThemeColors c)
        {
            BuildSiteTower(root, -58f, -52f, c);
            BuildSiteTower(root, 58f, -52f, c);
        }

        private static void BuildSiteTower(Transform root, float x, float z, MapThemeColors c)
        {
            Cube(root, "SitePlatform", new Vector3(x + 5f, 2.8f, z - 5f), new Vector3(6f, 0.5f, 6f), c.Roof);
            BuildRamp(root, new Vector3(x + 2f, 0f, z - 5f), new Vector3(3f, 0.25f, 4f), 20f, c.Ramp);
            Wall(root, new Vector3(x - 7f, 2.5f, z - 8f), new Vector3(0.8f, 5f, 12f), c.Building);
            Wall(root, new Vector3(x, 2.5f, z - 12f), new Vector3(16f, 5f, 0.8f), c.Building);
        }

        private static void BuildOpenBuilding(Transform root, Vector3 center, Vector3 size, Color color)
        {
            float h = size.y;
            float hz = size.z * 0.5f;
            float hx = size.x * 0.5f;
            Wall(root, new Vector3(center.x - size.x * 0.25f, h * 0.5f, center.z - hz), new Vector3(size.x * 0.5f, size.y, 0.6f), color);
            Wall(root, new Vector3(center.x + size.x * 0.25f, h * 0.5f, center.z - hz), new Vector3(size.x * 0.5f, size.y, 0.6f), color);
            Wall(root, new Vector3(center.x - size.x * 0.25f, h * 0.5f, center.z + hz), new Vector3(size.x * 0.5f, size.y, 0.6f), color);
            Wall(root, new Vector3(center.x + size.x * 0.25f, h * 0.5f, center.z + hz), new Vector3(size.x * 0.5f, size.y, 0.6f), color);
            Wall(root, new Vector3(center.x - hx, h * 0.5f, center.z), new Vector3(0.6f, size.y, size.z), color);
            Wall(root, new Vector3(center.x + hx, h * 0.5f, center.z), new Vector3(0.6f, size.y, size.z), color);
            Cube(root, "BuildingFloor", new Vector3(center.x, 0.2f, center.z), new Vector3(size.x, 0.4f, size.z), color);
            Cube(root, "BuildingRoof", new Vector3(center.x, h, center.z), new Vector3(size.x, 0.4f, size.z), color);
        }

        private static void ScatterCrates(Transform root, MapThemeColors c)
        {
            for (int i = 0; i < 20; i++)
            {
                float x = -100f + (i % 7) * 28f + (i % 3) * 2f;
                float z = -70f + (i % 5) * 30f;
                if (x > -8f && x < 8f && z > -30f && z < 50f) continue;
                Cube(root, "ScatterCrate", new Vector3(x, 0.8f, z), new Vector3(2f, 1.6f, 2f), c.Crate);
            }
        }

        private static void BuildRamp(Transform root, Vector3 center, Vector3 size, float angle, Color color)
        {
            GameObject ramp = Cube(root, "Ramp", center, size, color);
            ramp.transform.localRotation = Quaternion.Euler(angle, 0f, 0f);
            ramp.transform.localPosition = center + Vector3.up * Mathf.Sin(Mathf.Abs(angle) * Mathf.Deg2Rad) * size.z * 0.5f;
        }

        private static GameObject Wall(Transform root, Vector3 pos, Vector3 size, Color color)
        {
            return Cube(root, "Wall", pos, size, color);
        }

        private static GameObject Cube(Transform root, string name, Vector3 pos, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(root, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = GunModelBuilder.CreateMaterial(color);
            }
            return go;
        }
    }
}