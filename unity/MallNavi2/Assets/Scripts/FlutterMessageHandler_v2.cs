// FlutterMessageHandler_v2.cs
// 将此脚本附加到 Unity 场景中名为 "FlutterMessageHandler" 的 GameObject 上
// 此版本通过调用 ChatAgent 的现有方法来实现功能

using UnityEngine;
using UnityEngine.UI;

public class FlutterMessageHandler : MonoBehaviour
{
    [Header("核心引用 - 必须设置")]
    public GameObject chatAgent;           // ChatAgent 游戏对象
    public InputField inputField;          // 输入框
    public Button captureButton;           // 获取位置按钮
    public Button sendButton;              // 发送按钮
    
    [Header("要隐藏的UI元素")]
    public GameObject postGUI;             // PostGUI - 包含输入框和按钮的容器
    public GameObject captureButtonObj;    // CaptureButton - 获取位置按钮
    
    private MonoBehaviour chatSampleScript; // ChatAgent 上的 Chat Sample 脚本

    void Start()
    {
        Debug.Log("✅ FlutterMessageHandler 已初始化");
        
        // 自动查找引用（如果没有手动设置）
        AutoFindReferences();
        
        // 隐藏 Unity 原有的 UI 元素
        HideUnityUI();
        
        // 获取 ChatAgent 上的脚本
        if (chatAgent != null)
        {
            // 尝试获取 ChatSample 脚本（根据实际脚本名称调整）
            chatSampleScript = chatAgent.GetComponent<MonoBehaviour>();
            if (chatSampleScript != null)
            {
                Debug.Log($"✅ 找到 ChatAgent 脚本: {chatSampleScript.GetType().Name}");
            }
            else
            {
                Debug.LogWarning("⚠️ 未找到 ChatAgent 上的脚本组件");
            }
        }
    }

    /// <summary>
    /// 自动查找场景中的引用
    /// </summary>
    void AutoFindReferences()
    {
        // 查找 ChatAgent
        if (chatAgent == null)
        {
            chatAgent = GameObject.Find("ChatAgent");
            if (chatAgent != null)
            {
                Debug.Log("✅ 自动找到 ChatAgent");
            }
        }
        
        // 查找输入框
        if (inputField == null)
        {
            GameObject inputFieldObj = GameObject.Find("InputField");
            if (inputFieldObj != null)
            {
                inputField = inputFieldObj.GetComponent<InputField>();
                Debug.Log("✅ 自动找到 InputField");
            }
        }
        
        // 查找获取位置按钮
        if (captureButton == null)
        {
            GameObject captureObj = GameObject.Find("CaptureButton");
            if (captureObj != null)
            {
                captureButton = captureObj.GetComponent<Button>();
                captureButtonObj = captureObj;
                Debug.Log("✅ 自动找到 CaptureButton");
            }
        }
        
        // 查找发送按钮
        if (sendButton == null)
        {
            // 发送按钮可能在 Commit > Button 路径下
            GameObject commitObj = GameObject.Find("Commit");
            if (commitObj != null)
            {
                Transform buttonTransform = commitObj.transform.Find("Button");
                if (buttonTransform != null)
                {
                    sendButton = buttonTransform.GetComponent<Button>();
                    Debug.Log("✅ 自动找到发送按钮");
                }
            }
        }
        
        // 查找 PostGUI
        if (postGUI == null)
        {
            postGUI = GameObject.Find("PostGUI");
            if (postGUI != null)
            {
                Debug.Log("✅ 自动找到 PostGUI");
            }
        }
    }

    /// <summary>
    /// 隐藏 Unity 原有的 UI 元素
    /// </summary>
    void HideUnityUI()
    {
        // 隐藏输入框和发送按钮所在的容器
        if (postGUI != null)
        {
            postGUI.SetActive(false);
            Debug.Log("✅ 已隐藏 PostGUI（输入框和发送按钮）");
        }
        
        // 隐藏获取位置按钮
        if (captureButtonObj != null)
        {
            captureButtonObj.SetActive(false);
            Debug.Log("✅ 已隐藏 CaptureButton");
        }
    }

    #region Flutter 消息接收方法

    /// <summary>
    /// 接收目标位置 ID
    /// </summary>
    public void SetTargetID(string targetId)
    {
        Debug.Log($"📍 收到目标ID: {targetId}");
        
        // TODO: 在这里实现导航到目标位置的逻辑
        // 可能需要调用 NavigationPath 或其他导航脚本
        
        StartNavigation(targetId);
    }

    /// <summary>
    /// 接收文字消息（Flutter 输入框发送的文字）
    /// </summary>
    public void ReceiveTextMessage(string message)
    {
        Debug.Log($"💬 收到文字消息: {message}");
        
        if (inputField != null && sendButton != null)
        {
            // 1. 设置输入框的文字
            inputField.text = message;
            
            // 2. 模拟点击发送按钮
            sendButton.onClick.Invoke();
            
            Debug.Log("✅ 已触发发送按钮");
        }
        else
        {
            Debug.LogWarning("⚠️ InputField 或 SendButton 未设置");
        }
    }

    /// <summary>
    /// 接收语音命令
    /// </summary>
    public void ReceiveVoiceCommand(string command)
    {
        Debug.Log($"🎤 收到语音命令: {command}");
        
        // 语音命令和文字消息处理方式相同
        ReceiveTextMessage(command);
    }

    /// <summary>
    /// 接收位置获取请求（Flutter 点击"获取位置"按钮）
    /// </summary>
    public void RequestLocation(string empty)
    {
        Debug.Log("📸 收到位置获取请求");
        
        if (captureButton != null)
        {
            // 模拟点击获取位置按钮
            captureButton.onClick.Invoke();
            Debug.Log("✅ 已触发获取位置按钮");
        }
        else
        {
            Debug.LogWarning("⚠️ CaptureButton 未设置");
        }
    }

    /// <summary>
    /// 接收数字人状态
    /// </summary>
    public void SetDigitalHumanState(string state)
    {
        bool enabled = state == "true";
        Debug.Log($"🤖 数字人状态: {enabled}");
        
        // TODO: 根据你的数字人实现来控制显示/隐藏
        // 例如：
        // GameObject digitalHuman = GameObject.Find("DigitalHuman");
        // if (digitalHuman != null)
        // {
        //     digitalHuman.SetActive(enabled);
        // }
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 开始导航到目标位置
    /// </summary>
    void StartNavigation(string targetId)
    {
        // TODO: 实现导航逻辑
        // 可能需要调用 NavigationPath 脚本或其他导航相关的脚本
        
        Debug.Log($"🧭 开始导航到: {targetId}");
    }

    #endregion

    #region 调试方法

    /// <summary>
    /// 在 Inspector 中显示当前引用状态（用于调试）
    /// </summary>
    void OnValidate()
    {
        // 这个方法会在 Inspector 中显示警告
        if (Application.isPlaying)
        {
            return;
        }
        
        if (chatAgent == null)
        {
            Debug.LogWarning("⚠️ ChatAgent 未设置，将在运行时自动查找");
        }
        
        if (inputField == null)
        {
            Debug.LogWarning("⚠️ InputField 未设置，将在运行时自动查找");
        }
        
        if (captureButton == null)
        {
            Debug.LogWarning("⚠️ CaptureButton 未设置，将在运行时自动查找");
        }
    }

    #endregion
}
