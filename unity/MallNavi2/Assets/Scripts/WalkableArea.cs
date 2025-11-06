using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkableArea
{
    public string id;
    public int floor;
    public List<Vector2> polygon;  // 2D点集
    public Vector2 centroid => CalculateCentroid(polygon);
    public List<WalkableArea> neighbors = new();  // 相邻节点

    public WalkableArea(string id, int floor, List<Vector2> polygon)
    {
        this.id = id;
        this.floor = floor;
        this.polygon = polygon;
    }
    public static Vector2 CalculateCentroid(List<Vector2> points) 
    { 
        Vector2 centroid = Vector2.zero;
        for (int i = 0; i < points.Count - 1; i++) { 
            centroid += points[i]; 
        }
        centroid /= points.Count-1;
        return centroid;
    }
}
