using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json.Linq;
using System.IO;

public class MapLoader : MonoBehaviour
{
    public TextAsset geoJsonFile;
    public List<WalkableArea> areas = new();

    public TMP_InputField mapScaleInput;
    public Button updateButton;
    public float mapScale = 1.0f;

    void Start()
    {
        mapScaleInput.text = mapScale.ToString();
        if (updateButton != null)
        {
            updateButton.onClick.AddListener(Reload);
        }
        LoadGeoJson();
        LinkNeighbors();
    }
    void Reload()
    {
        areas.Clear();
        mapScale = float.Parse(mapScaleInput.text);
        LoadGeoJson();
        LinkNeighbors();
    }
    void LoadGeoJson()
    {
        JObject root = JObject.Parse(geoJsonFile.text);
        JArray features = (JArray)root["features"];

        foreach (var feature in features)
        {
            string id = (string)feature["properties"]["id"];
            int floor = (int)feature["properties"]["floor"];
            JArray coords = (JArray)feature["geometry"]["coordinates"][0];

            List<Vector2> polygon = new();
            foreach (var point in coords)
            {
                float x = (float)point[0] * mapScale;
                float y = (float)point[1] * mapScale;
                polygon.Add(new Vector2(x, y));
            }

            WalkableArea area = new WalkableArea(id, floor, polygon);
            areas.Add(area);
            //Debug.Log($"Loaded area: {id}, floor: {floor}, points: {polygon.Count}");
        }
    }

    // 判断两个区域是否共边
    bool SharesEdge(WalkableArea a, WalkableArea b)
    {
        int match = 0;
        foreach (var p1 in a.polygon)
        {
            foreach (var p2 in b.polygon)
            {
                if (Vector2.Distance(p1, p2) < 0.01f)
                {
                    match++;
                    if (match >= 2) return true;
                }
            }
        }
        return false;
    }

    void LinkNeighbors()
    {
        for (int i = 0; i < areas.Count; i++)
        {
            for (int j = i + 1; j < areas.Count; j++)
            {
                if (areas[i].floor == areas[j].floor && SharesEdge(areas[i], areas[j]))
                {
                    areas[i].neighbors.Add(areas[j]);
                    areas[j].neighbors.Add(areas[i]);
                }
            }
        }
    }
}