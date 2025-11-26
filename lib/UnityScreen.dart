import 'package:flutter/material.dart';
import 'package:flutter_unity_widget/flutter_unity_widget.dart';

class UnityScreen extends StatefulWidget {
  final String nearestWalkableAreaId; // ✅ 新增参数

  const UnityScreen({
    super.key,
    required this.nearestWalkableAreaId,
  });

  @override
  State<UnityScreen> createState() => _UnityScreenState();
}

class _UnityScreenState extends State<UnityScreen> {
  UnityWidgetController? _unityController;

  void _onUnityCreated(UnityWidgetController controller) {
    _unityController = controller;
    print('✅ Unity 已启动并创建控制器');

    // ✅ 在 Unity 启动后立刻发送参数
    _sendTargetIdToUnity(widget.nearestWalkableAreaId);
  }

  Future<void> _sendTargetIdToUnity(String targetId) async {
    if (_unityController == null) return;

    print('📤 发送目标ID到Unity: $targetId');

    await _unityController!.postMessage(
      'FlutterMessageHandler', // ✅ 游戏对象名
      'SetTargetID',            // ✅ Unity 中的方法名
      targetId,                 // ✅ 传递的参数
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: UnityWidget(
        onUnityCreated: _onUnityCreated,
        fullscreen: true,
      ),
    );
  }
}