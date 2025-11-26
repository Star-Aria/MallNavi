using System;
using UnityEngine;


public class EventManager
{
    public static event Action OnEventCallStart;
    public static event Action<string> OnEventCallEnd;
    public static event Action<string,float> OnEventFindFacingWalkableArea;

    // ✅ 临时缓存参数
    private static string pendingStoreId;
    private static float? pendingHeading; // 用 nullable float 判断是否已赋值
    public static void CallStart()
    {
        OnEventCallStart?.Invoke();
    }
    public static void CallEnd(string walkID)
    {
        OnEventCallEnd?.Invoke(walkID);
    }
    // ✅ A 脚本调用，设置店铺 ID
    public static void SetStoreID(string storeId)
    {
        pendingStoreId = storeId;
        TryTriggerEvent();
    }

    // ✅ B 脚本调用，设置朝向
    public static void SetHeading(float heading)
    {
        pendingHeading = heading;
        TryTriggerEvent();
    }

    // ✅ 检查参数是否都齐了，如果齐了就触发事件
    private static void TryTriggerEvent()
    {
        if (!string.IsNullOrEmpty(pendingStoreId) && pendingHeading.HasValue)
        {
            Debug.Log($"🔔 触发事件：storeId={pendingStoreId}, heading={pendingHeading.Value}");
            OnEventFindFacingWalkableArea?.Invoke(pendingStoreId, pendingHeading.Value);

            // ✅ 重置缓存，防止重复触发
            pendingStoreId = null;
            pendingHeading = null;
        }
    }
}

