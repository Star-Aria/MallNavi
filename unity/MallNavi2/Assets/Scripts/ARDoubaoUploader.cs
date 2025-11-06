//using System;
//using System.Collections;
//using System.IO;
//using System.Text;
//using Newtonsoft.Json.Linq;
//using UnityEngine;
//using UnityEngine.Networking;
//using UnityEngine.UI;
//using UnityEngine.XR.ARFoundation;
//using UnityEngine.XR.ARSubsystems;

//public class ARDoubaoUploader : MonoBehaviour
//{
//    [Header("AR Foundation Camera Manager")]
//    public ARCameraManager arCameraManager;

//    [Header("UI Button")]
//    public Button captureButton;

//    [Header("豆包 API 配置")]
//    public string apiKey = "";
//    public string modelName = "doubao-seed-1-6-250615";
//    public string prompt = "图片主要讲了什么?";
//    public TextAsset extraTextFile;
//    public string detailLevel = "high";

//    public PathDrawer pathDrawer; // 用于路径绘制的脚本引用

//    public ScreenLogger screenLogger;

//    private void Start()
//    {
//        if (captureButton != null)
//        {
//            captureButton.onClick.AddListener(CaptureAndSend);
//        }
//    }

//    void CaptureAndSend()
//    {
//        if (arCameraManager == null)
//        {
//            Debug.LogError("ARCameraManager 未绑定！");
//            screenLogger.Log("ARCameraManager 未绑定！");
//            return;
//        }
//        StartCoroutine(CaptureAndUploadCoroutine());
//    }

//    IEnumerator CaptureAndUploadCoroutine()
//    {
//        // 从 AR 相机获取 CPU 图像
//        if (!arCameraManager.TryAcquireLatestCpuImage(out XRCpuImage cpuImage))
//        {
//            Debug.LogWarning("未能获取 AR 相机画面");
//            screenLogger.Log("未能获取 AR 相机画面");
//            yield break;
//        }

//        // 转成 Texture2D
//        var conversionParams = new XRCpuImage.ConversionParams
//        {
//            inputRect = new RectInt(0, 0, cpuImage.width, cpuImage.height),
//            outputDimensions = new Vector2Int(cpuImage.width, cpuImage.height),
//            outputFormat = TextureFormat.RGBA32,
//            transformation = XRCpuImage.Transformation.MirrorY // 镜像翻转，避免左右颠倒
//        };

//        // 申请 NativeArray 缓冲
//        var buffer = new Unity.Collections.NativeArray<byte>(cpuImage.GetConvertedDataSize(conversionParams), Unity.Collections.Allocator.Temp);

//        try
//        {
//            // 转换 CPU 图像到 buffer
//            cpuImage.Convert(conversionParams, buffer);

//            // 创建 Texture2D 并加载数据
//            Texture2D texture = new Texture2D(cpuImage.width, cpuImage.height, TextureFormat.RGBA32, false);
//            texture.LoadRawTextureData(buffer);
//            texture.Apply();

//            // 编码为 JPG
//            byte[] jpgBytes = texture.EncodeToJPG();
//            Destroy(texture);

//            // 转 Base64
//            string base64Image = Convert.ToBase64String(jpgBytes);

//            // 发送到豆包 API
//            yield return StartCoroutine(SendToDoubao(base64Image));
//        }
//        finally
//        {
//            buffer.Dispose();
//            cpuImage.Dispose();
//        }
//    }

//    IEnumerator SendToDoubao(string base64Image)
//    {
//        string callStartCompassHeading=pathDrawer.CallStart(); // 调用开始，记录起点信息

//        string url = "https://ark.cn-beijing.volces.com/api/v3/chat/completions";

//        string combinedText = $"{prompt} 本次用户拍摄地朝向为: {callStartCompassHeading}";
//        string base64WithPrefix = "data:image/jpeg;base64," + base64Image;
//        string txtContent = extraTextFile != null ? extraTextFile.text : "";
//        // 拼接 JSON
//        string requestJson = $@"{{
//            ""model"": ""{modelName}"",
//            ""messages"": [
//                {{
//                    ""role"": ""user"",
//                    ""content"": [
//                        {{
//                            ""type"": ""image_url"",
//                            ""image_url"": {{
//                                ""url"": ""{base64WithPrefix}"",
//                                ""detail"": ""{detailLevel}""
//                            }}
//                        }},
//                        {{
//                            ""type"": ""text"",
//                            ""text"": ""{combinedText}""
//                        }},
//                        {{
//                            ""type"": ""text"",
//                            ""text"": ""{txtContent.Replace("\"", "\\\"")}""
//                        }}
//                    ]
//                }}
//            ]
//        }}";


//        using (UnityWebRequest www = new UnityWebRequest(url, "POST"))
//        {
//            byte[] bodyRaw = Encoding.UTF8.GetBytes(requestJson);
//            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
//            www.downloadHandler = new DownloadHandlerBuffer();
//            www.SetRequestHeader("Content-Type", "application/json");
//            www.SetRequestHeader("Authorization", $"Bearer {apiKey}");

//            Debug.Log("正在上传到豆包...");
//            screenLogger.Log("正在上传到豆包...");
//            yield return www.SendWebRequest();

//            if (www.result != UnityWebRequest.Result.Success)
//            {
//                Debug.LogError("上传失败: " + www.error);
//                screenLogger.Log("上传失败: " + www.error);
//            }
//            else
//            {
//                string json = www.downloadHandler.text;

//                // 解析 JSON
//                var obj = JObject.Parse(json);
//                string content = (string)obj["choices"][0]["message"]["content"];

//                Debug.Log("content: " + content);
//                screenLogger.Log("content: " + content);
//                pathDrawer.CallEnd(content);
//            }
//        }
//    }
//}
