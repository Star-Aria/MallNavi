using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;
using System.Linq;

[System.Serializable]
public class Store
{
    public string id;
    public string name;
    public int floor;
    public List<Vector2> polygon;
    public Vector2 centroid;

    public Store(string id, string name, int floor, List<Vector2> polygon)
    {
        this.id = id;
        this.name = name;
        this.floor = floor;
        this.polygon = polygon;
        this.centroid = GetCentroid(polygon);
    }

    private Vector2 GetCentroid(List<Vector2> points)
    {
        float x = 0, y = 0;
        foreach (var p in points)
        {
            x += p.x;
            y += p.y;
        }
        return new Vector2(x / points.Count, y / points.Count);
    }
}

public class StoreLocator : MonoBehaviour
{
    public TextAsset storeGeoJson;         // 你的 Store geojson
    public MapLoader mapLoader;            // 已加载 WalkableArea
    public float neighborThreshold = 0.1f;   // Store 和 WalkableArea 距离阈值
    public ScreenLogger screenLogger;

    private List<Store> stores = new();

    void Start()
    {
        LoadStores();

        EventManager.OnEventFindFacingWalkableArea += FindFacingWalkableArea;
    }

    void LoadStores()
    {
        JObject root = JObject.Parse(storeGeoJson.text);
        JArray features = (JArray)root["features"];

        foreach (var feature in features)
        {
            string id = (string)feature["properties"]["id"];
            string name = (string)feature["properties"]["name"];
            int floor = (int)feature["properties"]["floor"];
            JArray coords = (JArray)feature["geometry"]["coordinates"][0];

            List<Vector2> polygon = new();
            foreach (var point in coords)
            {
                float x = (float)point[0] * mapLoader.mapScale;
                float y = (float)point[1] * mapLoader.mapScale;
                polygon.Add(new Vector2(x, y));
            }

            stores.Add(new Store(id, name, floor, polygon));
            
        }

        Debug.Log($"Loaded {stores.Count} stores");
    }

    public void FindFacingWalkableArea(string storeId, float heading)
    {
        Store store = stores.FirstOrDefault(s => s.id == storeId);
        if (store == null) return;

        // 归一化 heading 到 [0,360)
        heading = (heading % 360 + 360) % 360f;

        List<(WalkableArea area, float angleDiff)> candidates = new();

        foreach (var area in mapLoader.areas)
        {
            if (area.floor != store.floor) continue;

            // 判断是否相邻
            float minDist = MinDistanceBetweenPolygons(store.polygon, area.polygon);
            if (minDist < neighborThreshold)
            {
                // 计算从 store 指向 area 的向量（假设 Vector2: x=东, y=北）
                Vector2 dir = store.centroid - area.centroid;

                // 计算标准 atan2（以东为 0°, 逆时针为正）
                float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; // [-180,180]

                // 转换为以北为 0°, 顺时针为正的方位角（bearing）
                // bearing = (90 - angleDeg) 使得:
                //  - 当 angleDeg = 90 (指向北) -> bearing = 0
                //  - 当 angleDeg = 0  (指向东)  -> bearing = 90
                float areaAngle = 90f - angleDeg;
                // 归一化到 [0,360)
                areaAngle = (areaAngle % 360f + 360f) % 360f;

                // 计算两角度差（绝对值），DeltaAngle 自动处理环绕
                float diff = Mathf.Abs(Mathf.DeltaAngle(heading, areaAngle));
                candidates.Add((area, diff));
            }
        }

        if (candidates.Count == 0) return;

        var best = candidates.OrderBy(c => c.angleDiff).First();
        Debug.Log($"Store {storeId} faces WalkableArea {best.area.id} (angleDiff={best.angleDiff})");
        screenLogger.Log($"Store {storeId} faces WalkableArea {best.area.id} (angleDiff={best.angleDiff})");
        EventManager.CallEnd(best.area.id);
    }

    float MinDistanceBetweenPolygons(List<Vector2> polyA, List<Vector2> polyB)
    {
        float minDist = float.MaxValue;
        foreach (var a in polyA)
        {
            foreach (var b in polyB)
            {
                float d = Vector2.Distance(a, b);
                if (d < minDist) minDist = d;
            }
        }
        return minDist;
    }
}
