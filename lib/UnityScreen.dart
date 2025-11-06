import 'package:flutter/material.dart';
import 'package:flutter_unity_widget/flutter_unity_widget.dart';

class UnityScreen extends StatefulWidget {
  const UnityScreen({super.key});

  @override
  State<UnityScreen> createState() => _UnityScreenState();
}

class _UnityScreenState extends State<UnityScreen> {
  UnityWidgetController? _unityController;

  void _onUnityCreated(UnityWidgetController controller) {
    _unityController = controller;

    print('✅ Unity 已启动并创建控制器');
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: UnityWidget(
        onUnityCreated: _onUnityCreated,
        fullscreen: true, // ✅ 全屏展示 Unity 视图
      ),
    );
  }
}