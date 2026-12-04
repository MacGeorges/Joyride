using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

// Adds a "CarPlacements" child to Environment models on import, holding one empty per possible car location,
// each with a CarSpawnLocation component. A point's +X is the car's forward (cars drive along their local +X).
// - Road_N:     along every lane of the Env_Asphalt / Env_Dirt rectangles of *_Roads meshes, one per interval, facing the traffic
// - Parking_N:  one per stall (the slot between two neighbouring white stall lines standing on Env_Parking)
// - Driveway_N: one per 3.5 m wide Env_Concrete rectangle of *_Blocks meshes
// The interval (longest vehicle prefab + 1 m) is read from IntervalFile, written by Tools > Generate Car Placements,
// which also reimports the models. Run it again after changing a vehicle prefab or a setting below.
public class CarPlacementPostprocessor : AssetPostprocessor
{
    const bool RightHandTraffic = true;
    const string IntervalFile = "Assets/Models/Environment/CarPlacementInterval.txt";

    const float Eps = 0.01f;
    const float LineMaxWidth = 0.2f;              // lane and stall lines are 0.15 m wide; crosswalk stripes (0.6 m) are not
    const float MinLaneWidth = 2.5f;              // narrower strips (gap in a double yellow, inner shoulder) are not lanes
    const float StallMin = 2f, StallMax = 3.5f;   // spacing of the two stall lines that bound one slot
    const float StallDepth = 5f;                  // a slot at least twice this long holds two stalls nose to nose
    const float DrivewayWidth = 3.5f;

    // Horizontal axis-aligned rectangle, in CarPlacements space.
    struct Box
    {
        public float x0, z0, x1, z1, y;
        public bool AlongX => x1 - x0 >= z1 - z0;
        public float Width => AlongX ? z1 - z0 : x1 - x0;
        public float A0 => AlongX ? x0 : z0;   // along the long side
        public float A1 => AlongX ? x1 : z1;
        public float C0 => AlongX ? z0 : x0;   // across
        public float C1 => AlongX ? z1 : x1;
        public float C => (C0 + C1) / 2;
    }

    enum Bound { Edge, Yellow, White }

    public override uint GetVersion() => 1;

    [MenuItem("Tools/Generate Car Placements")]
    static void Generate()
    {
        float longest = 0f;
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab"))
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (prefab != null && prefab.GetComponent<Vehicle>() != null) longest = Mathf.Max(longest, Length(prefab));
        }
        File.WriteAllText(IntervalFile, (longest + 1f).ToString(CultureInfo.InvariantCulture));
        Debug.Log($"Car placement interval: {longest + 1f} m");

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets/Models/Environment" }))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(guid), ImportAssetOptions.ForceUpdate);
        }
        finally { AssetDatabase.StopAssetEditing(); }
    }

    // Extent of the prefab's meshes along its local X, the driving axis.
    static float Length(GameObject prefab)
    {
        float min = float.MaxValue, max = float.MinValue;
        var toRoot = prefab.transform.worldToLocalMatrix;
        foreach (var mf in prefab.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh == null) continue;
            var m = toRoot * mf.transform.localToWorldMatrix;
            var b = mf.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                var corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1));
                float x = m.MultiplyPoint3x4(corner).x;
                min = Mathf.Min(min, x);
                max = Mathf.Max(max, x);
            }
        }
        return max > min ? max - min : 0f;
    }

    void OnPostprocessModel(GameObject root)
    {
        string path = assetPath.Replace('\\', '/');
        if (!path.StartsWith("Assets/Models/Environment/") || !File.Exists(IntervalFile)) return;
        float interval = float.Parse(File.ReadAllText(IntervalFile).Trim(), CultureInfo.InvariantCulture);

        // Same space as the mesh vertices (x = East, y = Up, z = North), as the Colliders child.
        var meshChild = root.GetComponentInChildren<MeshFilter>(true);
        var holder = new GameObject("CarPlacements").transform;
        holder.SetParent(meshChild != null ? meshChild.transform.parent : root.transform, false);
        if (meshChild != null)
        {
            holder.localPosition = meshChild.transform.localPosition;
            holder.localRotation = meshChild.transform.localRotation;
            holder.localScale = meshChild.transform.localScale;
        }

        var boxes = Collect(root, holder);
        AddRoadPoints(holder, boxes, interval);
        AddParkingPoints(holder, boxes);
        AddDrivewayPoints(holder, boxes);
    }

    // Every horizontal axis-aligned rectangle of the *_Roads and *_Blocks meshes, keyed "Roads/Env_Asphalt" etc.
    static Dictionary<string, List<Box>> Collect(GameObject root, Transform holder)
    {
        var boxes = new Dictionary<string, List<Box>>();
        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
        {
            string group = mf.name.EndsWith("_Roads") ? "Roads" : mf.name.EndsWith("_Blocks") ? "Blocks" : null;
            var mr = mf.GetComponent<MeshRenderer>();
            if (group == null || mr == null || mf.sharedMesh == null) continue;
            var mesh = mf.sharedMesh;
            var verts = mesh.vertices;
            var mats = mr.sharedMaterials;
            var m = holder.worldToLocalMatrix * mf.transform.localToWorldMatrix;
            for (int s = 0; s < mesh.subMeshCount && s < mats.Length; s++)
            {
                if (mats[s] == null) continue;
                string key = group + "/" + mats[s].name;
                if (!boxes.TryGetValue(key, out var list)) boxes[key] = list = new List<Box>();
                var seen = new HashSet<(float, float, float, float, float)>();
                var tris = mesh.GetTriangles(s);
                for (int t = 0; t < tris.Length; t += 3)
                {
                    Vector3 a = verts[tris[t]], b = verts[tris[t + 1]], c = verts[tris[t + 2]];
                    if (Mathf.Abs(a.y - b.y) > Eps || Mathf.Abs(a.y - c.y) > Eps) continue;
                    float x0 = Mathf.Min(a.x, b.x, c.x), x1 = Mathf.Max(a.x, b.x, c.x);
                    float z0 = Mathf.Min(a.z, b.z, c.z), z1 = Mathf.Max(a.z, b.z, c.z);
                    if (x1 - x0 < Eps || z1 - z0 < Eps) continue;
                    // A triangle whose 3 vertices are corners of its bounds is half of an axis-aligned rectangle;
                    // both halves give the same bounds, so each rectangle is kept once.
                    if (!Corner(a, x0, x1, z0, z1) || !Corner(b, x0, x1, z0, z1) || !Corner(c, x0, x1, z0, z1)) continue;
                    if (!seen.Add((x0, z0, x1, z1, a.y))) continue;
                    Vector3 p = m.MultiplyPoint3x4(new Vector3(x0, a.y, z0)), q = m.MultiplyPoint3x4(new Vector3(x1, a.y, z1));
                    list.Add(new Box { x0 = Mathf.Min(p.x, q.x), x1 = Mathf.Max(p.x, q.x), z0 = Mathf.Min(p.z, q.z), z1 = Mathf.Max(p.z, q.z), y = p.y });
                }
            }
        }
        return boxes;
    }

    static bool Corner(Vector3 v, float x0, float x1, float z0, float z1) =>
        (Mathf.Abs(v.x - x0) < Eps || Mathf.Abs(v.x - x1) < Eps) && (Mathf.Abs(v.z - z0) < Eps || Mathf.Abs(v.z - z1) < Eps);

    static List<Box> Get(Dictionary<string, List<Box>> boxes, string key) =>
        boxes.TryGetValue(key, out var list) ? new List<Box>(list) : new List<Box>();

    static void AddRoadPoints(Transform holder, Dictionary<string, List<Box>> boxes, float interval)
    {
        var roads = Get(boxes, "Roads/Env_Asphalt");
        roads.AddRange(Get(boxes, "Roads/Env_Dirt"));
        var yellow = Get(boxes, "Roads/Env_LineYellow");
        var white = Get(boxes, "Roads/Env_LineWhite");
        int n = 0;
        for (int r = 0; r < roads.Count; r++)
        {
            var road = roads[r];
            var bounds = new List<(float pos, Bound kind)> { (road.C0, Bound.Edge), (road.C1, Bound.Edge) };
            var dividers = new List<float>();
            foreach (var l in yellow) if (OnRoad(l, road)) { bounds.Add((l.C, Bound.Yellow)); dividers.Add(l.C); }
            foreach (var l in white) if (OnRoad(l, road)) bounds.Add((l.C, Bound.White));
            if (dividers.Count == 0) { bounds.Add((road.C, Bound.Yellow)); dividers.Add(road.C); }   // unmarked road: two-way
            bounds.Sort((p, q) => p.pos.CompareTo(q.pos));

            Vector3 along = road.AlongX ? Vector3.right : Vector3.forward;
            for (int i = 0; i + 1 < bounds.Count; i++)
            {
                var (p0, k0) = bounds[i];
                var (p1, k1) = bounds[i + 1];
                if (p1 - p0 < MinLaneWidth) continue;
                if ((k0 == Bound.Edge && k1 == Bound.White) || (k0 == Bound.White && k1 == Bound.Edge)) continue;   // shoulder
                float lane = (p0 + p1) / 2;
                float divider = dividers[0];
                foreach (var d in dividers) if (Mathf.Abs(d - lane) < Mathf.Abs(divider - lane)) divider = d;
                // The right-hand side of +along is -Z for a road along X, +X for a road along Z.
                bool rightOfAlong = (lane - divider) * (road.AlongX ? -1f : 1f) > 0;
                Vector3 dir = rightOfAlong == RightHandTraffic ? along : -along;
                // Half an interval from each end, so points of roads meeting at a tile edge stay one interval apart.
                for (float a = road.A0 + interval / 2; a <= road.A1 - interval / 2; a += interval)
                {
                    var pos = road.AlongX ? new Vector3(a, road.y, lane) : new Vector3(lane, road.y, a);
                    if (NearOtherRoad(roads, r, pos, interval / 2)) continue;   // intersections
                    AddPoint(holder, "Road_" + n++, pos, dir);
                }
            }
        }
    }

    static bool OnRoad(Box l, Box road) =>
        l.Width < LineMaxWidth && l.AlongX == road.AlongX && l.C > road.C0 && l.C < road.C1 &&
        l.A1 > road.A0 && l.A0 < road.A1 && Mathf.Abs(l.y - road.y) < 0.5f;

    static bool NearOtherRoad(List<Box> roads, int self, Vector3 p, float clearance)
    {
        for (int j = 0; j < roads.Count; j++)
        {
            var r = roads[j];
            if (j != self && Mathf.Abs(r.y - p.y) < 1f &&
                p.x > r.x0 - clearance && p.x < r.x1 + clearance && p.z > r.z0 - clearance && p.z < r.z1 + clearance)
                return true;
        }
        return false;
    }

    static void AddParkingPoints(Transform holder, Dictionary<string, List<Box>> boxes)
    {
        var lots = Get(boxes, "Roads/Env_Parking");
        lots.AddRange(Get(boxes, "Blocks/Env_Parking"));
        var lines = new List<Box>();
        foreach (var l in Get(boxes, "Roads/Env_LineWhite"))
        {
            if (l.Width >= LineMaxWidth) continue;
            float cx = (l.x0 + l.x1) / 2, cz = (l.z0 + l.z1) / 2;
            if (lots.Exists(p => cx > p.x0 && cx < p.x1 && cz > p.z0 && cz < p.z1 && Mathf.Abs(p.y - l.y) < 0.5f)) lines.Add(l);
        }
        int n = 0;
        foreach (var l in lines)
        {
            // The nearest parallel stall line of the same extent on the + side closes the slot.
            float gap = float.MaxValue;
            foreach (var o in lines)
            {
                if (o.AlongX != l.AlongX || Mathf.Abs(o.A0 - l.A0) > 0.1f || Mathf.Abs(o.A1 - l.A1) > 0.1f) continue;
                float d = o.C - l.C;
                if (d > StallMin && d < StallMax && d < gap) gap = d;
            }
            if (gap == float.MaxValue) continue;
            float c = l.C + gap / 2, len = l.A1 - l.A0;
            int stalls = len >= 2 * StallDepth ? 2 : 1;
            for (int k = 0; k < stalls; k++)
            {
                float a = l.A0 + len * (k + 0.5f) / stalls;
                var pos = l.AlongX ? new Vector3(a, l.y, c) : new Vector3(c, l.y, a);
                AddPoint(holder, "Parking_" + n++, pos, l.AlongX ? Vector3.right : Vector3.forward);
            }
        }
    }

    static void AddDrivewayPoints(Transform holder, Dictionary<string, List<Box>> boxes)
    {
        int n = 0;
        foreach (var d in Get(boxes, "Blocks/Env_Concrete"))
        {
            if (Mathf.Abs(d.Width - DrivewayWidth) > 0.05f) continue;
            var pos = new Vector3((d.x0 + d.x1) / 2, d.y, (d.z0 + d.z1) / 2);
            AddPoint(holder, "Driveway_" + n++, pos, d.AlongX ? Vector3.right : Vector3.forward);
        }
    }

    static void AddPoint(Transform holder, string name, Vector3 pos, Vector3 dir)
    {
        var go = new GameObject(name);
        go.transform.SetParent(holder, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg, 0f);
        go.AddComponent<CarSpawnLocation>();
    }
}
