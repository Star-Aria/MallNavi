using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class PathDrawer : MonoBehaviour
{
    public MapLoader mapLoader;
    public string startId;
    public string endId;
    public LineRenderer lineRenderer;
    public NavigationPath navigationPath;
    public StoreLocator storeLocator;

    public TMP_InputField startInput;
    public TMP_InputField endInput;
    public TMP_InputField directionInput;

    public Transform mainCamera;
    public Transform mapRoot;

    public Button callStartButton;
    public Button callEndButton;

    [Tooltip("地图Z轴在现实中应指向的角度（0=北，90=东，180=南，270=西）")]
    public float targetRealWorldDirection = 180f; // 可在Inspector里设置地图应朝南

    // 记录调用开始时的信息
    private Vector3 callStartCamPos;
    private Vector3 callStartCamForward;
    private float callStartCompassHeading;

    public PathFollower characterFollower;
    public PathFollower characterFollower1;

    void Start()
    {
        // 启用指南针
        Input.compass.enabled = true;
        Input.location.Start(); // 必须启动位置服务才能启用指南针


        directionInput.text=targetRealWorldDirection.ToString();

        EventManager.OnEventCallStart += CallStart;
        EventManager.OnEventCallEnd += CallEnd;

    }
    void UpdatePathAndApplyAlignment()
    {
        callStartCamPos = mainCamera.position;
        callStartCamForward = mainCamera.forward;
        callStartCompassHeading = Input.compass.trueHeading;
        ApplyAlignmentFromStart();
        UpdatePath();
    }

    // 模拟大模型调用开始
    public void  CallStart()
    {
        callStartCamPos = mainCamera.position;
        callStartCamForward = mainCamera.forward;
        callStartCompassHeading = Input.compass.trueHeading;
        EventManager.SetHeading(callStartCompassHeading); 
    }

    // 模拟大模型调用返回
    public void CallEnd(string startID)
    {
        startInput.text = startID; // 设置起点ID输入框;
        // 对齐地图（加上位移修正）
        ApplyAlignmentFromStart();
        UpdatePath();
    }

    void UpdatePath()
    {
        targetRealWorldDirection = float.Parse(directionInput.text); // 从输入框获取目标方向  

        string startId = startInput.text;
        string endId = endInput.text;

        var start = mapLoader.areas.Find(a => a.id == startId);
        var end = mapLoader.areas.Find(a => a.id == endId);

        if (start == null || end == null)
        {
            Debug.LogWarning("起点或终点ID无效");
            return;
        }

        var path = AStarPathfinder.FindPath(start, end);
        DrawPath(path);

        // 注意：这里不直接调用 AlignMap，而是在 MockCallEnd 里调用带位移修正的版本
    }

    //void DrawPath(List<WalkableArea> path)
    //{
    //    lineRenderer.positionCount = path.Count;
    //    for (int i = 0; i < path.Count; i++)
    //    {
    //        Vector3 pos = new(path[i].centroid.x, 0, path[i].centroid.y); // 地图为XZ平面
    //        lineRenderer.SetPosition(i, pos);
    //    }
    //}

    void DrawPath(List<WalkableArea> path)
    {
        // 1. 收集点
        List<Vector3> points = new List<Vector3>();
        for (int i = 0; i < path.Count; i++)
        {
            // 你的地图是 XZ 平面，centroid = (x,y)
            Vector3 pos = new Vector3(path[i].centroid.x, 0f, path[i].centroid.y);

            points.Add(pos);
        }

        // 2. 用 NavigationPath 生成平滑带状网格
        if (points.Count >= 2)
        {
            navigationPath.GeneratePath(points, Vector3.up);
        }
        else
        {
            navigationPath.ClearMesh();
        }
        // ✅ 通知数字人开始沿路径走
        if (characterFollower != null)
        {
            characterFollower.SetPath(points);
        }
        if (characterFollower1 != null)
        {
            characterFollower1.SetPath(points);
        }
    }

    void ApplyAlignmentFromStart()
    {
        var start = mapLoader.areas.Find(a => a.id == startInput.text);
        if (start == null)
        {
            Debug.LogWarning("起点无效，无法对齐");
            return;
        }

        float realNorth = callStartCompassHeading;

        // 摄像头方向在XZ平面
        Vector3 forward = callStartCamForward;
        forward.y = 0;
        forward.Normalize();

        float arCamRealHeading = Quaternion.LookRotation(forward).eulerAngles.y;
        float delta = Mathf.DeltaAngle(realNorth - targetRealWorldDirection, arCamRealHeading);

        // Step 1: 旋转地图
        mapRoot.rotation = Quaternion.Euler(0, delta, 0);

        // Step 2: 平移地图
        Vector3 targetWorldPos = new Vector3(start.centroid.x, 1, start.centroid.y); // 加上位移修正
        Vector3 arCamPos = callStartCamPos;

        Vector3 rotatedTargetPos = mapRoot.TransformPoint(targetWorldPos);
        Vector3 offset = arCamPos - rotatedTargetPos;

        mapRoot.position += offset; // 应用偏移
    }
    public void SetTargetArea(string areaName)
    {
        Debug.Log("接收到最近可行走区域: " + areaName);
        endInput.text = areaName;
    }
}
