// FlutterMessageHandler.cs
// 将此脚本附加到 Unity 场景中名为 "FlutterMessageHandler" 的 GameObject 上

using UnityEngine;
using UnityEngine.UI;

public class FlutterMessageHandler : MonoBehaviour
{
    [Header("导航设置")]
    public GameObject navigationArrow;  // 导航箭头对象
    public Transform arCamera;          // AR 摄像机
    
    [Header("数字人设置")]
    public GameObject digitalHuman;     // 数字人模型
    
    [Header("UI 反馈")]
    public Text debugText;              // 调试文本（可选）
    
    private string currentTargetId;
    private bool isNavigating = false;
    private bool digitalHumanEnabled = true;

    void Start()
    {
        Debug.Log("✅ FlutterMessageHandler 已初始化");
        
        // 初始化状态
        if (digitalHuman != null)
        {
            digitalHuman.SetActive(digitalHumanEnabled);
        }
    }

    #region Flutter 消息接收方法

    /// <summary>
    /// 接收目标位置 ID
    /// Flutter 在页面加载时会自动调用此方法
    /// </summary>
    /// <param name="targetId">目标可行走区域的 ID</param>
    public void SetTargetID(string targetId)
    {
        Debug.Log($"📍 收到目标ID: {targetId}");
        currentTargetId = targetId;
        
        // 开始导航
        StartNavigation(targetId);
        
        // 更新调试信息
        UpdateDebugText($"导航目标: {targetId}");
    }

    /// <summary>
    /// 接收文字消息
    /// 用户在 Flutter UI 中输入文字并发送时调用
    /// </summary>
    /// <param name="message">用户输入的文字内容</param>
    public void ReceiveTextMessage(string message)
    {
        Debug.Log($"💬 收到文字消息: {message}");
        
        // 处理文字消息，可以用于：
        // 1. 智能问答
        // 2. 导航指令
        // 3. 店铺查询等
        
        ProcessTextCommand(message);
        
        // 如果有数字人，可以让数字人"说"这个内容
        if (digitalHumanEnabled && digitalHuman != null)
        {
            PlayDigitalHumanResponse(message);
        }
        
        UpdateDebugText($"消息: {message}");
    }

    /// <summary>
    /// 接收语音命令
    /// 用户在 Flutter UI 中使用语音输入时调用
    /// </summary>
    /// <param name="command">识别出的语音命令</param>
    public void ReceiveVoiceCommand(string command)
    {
        Debug.Log($"🎤 收到语音命令: {command}");
        
        // 处理语音命令
        ProcessVoiceCommand(command);
        
        UpdateDebugText($"语音命令: {command}");
    }

    /// <summary>
    /// 接收位置获取请求
    /// 用户点击"获取位置"按钮时调用
    /// </summary>
    /// <param name="empty">空参数（Flutter 传递）</param>
    public void RequestLocation(string empty)
    {
        Debug.Log("📸 收到位置获取请求");
        
        // 触发摄像头定位功能
        // 1. 捕获当前摄像头画面
        // 2. 分析画面中的特征点
        // 3. 确定用户当前位置
        CaptureAndAnalyzeLocation();
        
        UpdateDebugText("正在获取位置...");
    }

    /// <summary>
    /// 接收数字人状态
    /// 用户在设置中切换数字人开关时调用
    /// </summary>
    /// <param name="state">"true" 或 "false"</param>
    public void SetDigitalHumanState(string state)
    {
        digitalHumanEnabled = state == "true";
        Debug.Log($"🤖 数字人状态: {digitalHumanEnabled}");
        
        // 显示或隐藏数字人
        if (digitalHuman != null)
        {
            digitalHuman.SetActive(digitalHumanEnabled);
        }
        
        UpdateDebugText($"数字人: {(digitalHumanEnabled ? "开启" : "关闭")}");
    }

    #endregion

    #region 导航逻辑

    /// <summary>
    /// 开始导航到目标位置
    /// </summary>
    private void StartNavigation(string targetId)
    {
        isNavigating = true;
        
        // TODO: 实现实际的导航逻辑
        // 1. 根据 targetId 获取目标位置坐标
        // 2. 计算从当前位置到目标位置的路径
        // 3. 显示导航箭头或路径线
        
        if (navigationArrow != null)
        {
            navigationArrow.SetActive(true);
            // 更新箭头方向指向目标
            UpdateNavigationArrow();
        }
        
        Debug.Log($"🧭 开始导航到: {targetId}");
    }

    /// <summary>
    /// 更新导航箭头方向
    /// </summary>
    private void UpdateNavigationArrow()
    {
        if (!isNavigating || navigationArrow == null) return;
        
        // TODO: 实现箭头方向更新逻辑
        // 根据用户当前位置和目标位置，计算箭头应该指向的方向
    }

    #endregion

    #region 命令处理

    /// <summary>
    /// 处理文字命令
    /// </summary>
    private void ProcessTextCommand(string message)
    {
        string lowerMessage = message.ToLower();
        
        // 简单的命令识别示例
        if (lowerMessage.Contains("停止") || lowerMessage.Contains("暂停"))
        {
            PauseNavigation();
        }
        else if (lowerMessage.Contains("继续") || lowerMessage.Contains("开始"))
        {
            ResumeNavigation();
        }
        else if (lowerMessage.Contains("重新规划") || lowerMessage.Contains("换路线"))
        {
            RerouteNavigation();
        }
        else if (lowerMessage.Contains("到了吗") || lowerMessage.Contains("还有多远"))
        {
            ShowDistanceInfo();
        }
        
        // TODO: 添加更多命令识别逻辑
    }

    /// <summary>
    /// 处理语音命令
    /// </summary>
    private void ProcessVoiceCommand(string command)
    {
        // 语音命令通常和文字命令处理逻辑相同
        ProcessTextCommand(command);
    }

    /// <summary>
    /// 暂停导航
    /// </summary>
    private void PauseNavigation()
    {
        isNavigating = false;
        if (navigationArrow != null)
        {
            navigationArrow.SetActive(false);
        }
        Debug.Log("⏸️ 导航已暂停");
    }

    /// <summary>
    /// 继续导航
    /// </summary>
    private void ResumeNavigation()
    {
        if (!string.IsNullOrEmpty(currentTargetId))
        {
            StartNavigation(currentTargetId);
            Debug.Log("▶️ 导航已继续");
        }
    }

    /// <summary>
    /// 重新规划路线
    /// </summary>
    private void RerouteNavigation()
    {
        if (!string.IsNullOrEmpty(currentTargetId))
        {
            Debug.Log("🔄 正在重新规划路线...");
            // TODO: 实现路线重新规划逻辑
            StartNavigation(currentTargetId);
        }
    }

    /// <summary>
    /// 显示距离信息
    /// </summary>
    private void ShowDistanceInfo()
    {
        // TODO: 计算并显示到目标的距离
        Debug.Log("📏 计算距离中...");
    }

    #endregion

    #region 位置识别

    /// <summary>
    /// 捕获并分析当前位置
    /// </summary>
    private void CaptureAndAnalyzeLocation()
    {
        // TODO: 实现位置识别逻辑
        // 1. 捕获摄像头画面
        // 2. 使用图像识别或 AR 特征点匹配
        // 3. 确定用户在商场中的具体位置
        
        Debug.Log("📸 正在分析摄像头画面...");
        
        // 示例：模拟位置识别完成
        Invoke(nameof(OnLocationIdentified), 2f);
    }

    /// <summary>
    /// 位置识别完成
    /// </summary>
    private void OnLocationIdentified()
    {
        Debug.Log("✅ 位置识别完成");
        
        // TODO: 根据识别出的位置，调整导航路线
        
        UpdateDebugText("位置已确定");
    }

    #endregion

    #region 数字人交互

    /// <summary>
    /// 播放数字人响应
    /// </summary>
    private void PlayDigitalHumanResponse(string message)
    {
        if (digitalHuman == null) return;
        
        // TODO: 实现数字人响应逻辑
        // 1. 根据消息内容生成回复
        // 2. 播放数字人动画
        // 3. 播放语音合成的回复
        
        Debug.Log($"🤖 数字人响应: {message}");
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 更新调试文本
    /// </summary>
    private void UpdateDebugText(string text)
    {
        if (debugText != null)
        {
            debugText.text = $"[{System.DateTime.Now:HH:mm:ss}] {text}";
        }
    }

    void Update()
    {
        // 持续更新导航箭头方向
        if (isNavigating)
        {
            UpdateNavigationArrow();
        }
    }

    #endregion

    #region Unity 到 Flutter 的消息发送（可选）

    /// <summary>
    /// 发送消息到 Flutter
    /// 示例：导航进度更新
    /// </summary>
    private void SendMessageToFlutter(string method, string message)
    {
        // 使用 Unity-Flutter 通信
        // UnityMessageManager.Instance.SendMessageToFlutter(message);
        
        Debug.Log($"📤 发送消息到 Flutter: {method} - {message}");
    }

    /// <summary>
    /// 通知 Flutter 已到达目的地
    /// </summary>
    public void NotifyArrived()
    {
        SendMessageToFlutter("onArrived", currentTargetId);
    }

    /// <summary>
    /// 发送导航进度到 Flutter
    /// </summary>
    public void SendNavigationProgress(float progress)
    {
        SendMessageToFlutter("onProgress", progress.ToString("F2"));
    }

    #endregion
}
