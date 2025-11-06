using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder
{
    public static List<WalkableArea> FindPath(WalkableArea start, WalkableArea goal)
    {
        var openSet = new PriorityQueue<WalkableArea>();
        var cameFrom = new Dictionary<WalkableArea, WalkableArea>();
        var gScore = new Dictionary<WalkableArea, float>();
        var fScore = new Dictionary<WalkableArea, float>();

        openSet.Enqueue(start, 0);
        gScore[start] = 0;
        fScore[start] = Heuristic(start, goal);

        while (openSet.Count > 0)
        {
            var current = openSet.Dequeue();
            if (current == goal)
                return ReconstructPath(cameFrom, current);

            foreach (var neighbor in current.neighbors)
            {
                float tentativeG = gScore[current] + Vector2.Distance(current.centroid, neighbor.centroid);
                if (!gScore.ContainsKey(neighbor) || tentativeG < gScore[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    fScore[neighbor] = tentativeG + Heuristic(neighbor, goal);
                    if (!openSet.Contains(neighbor))
                        openSet.Enqueue(neighbor, fScore[neighbor]);
                }
            }
        }

        return new List<WalkableArea>(); // ÎÞÂ·¾¶
    }

    static float Heuristic(WalkableArea a, WalkableArea b)
    {
        return Vector2.Distance(a.centroid, b.centroid);
    }

    static List<WalkableArea> ReconstructPath(Dictionary<WalkableArea, WalkableArea> cameFrom, WalkableArea current)
    {
        List<WalkableArea> totalPath = new() { current };
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            totalPath.Insert(0, current);
        }
        return totalPath;
    }
}