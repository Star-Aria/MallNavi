import 'package:flutter/material.dart';
import 'dart:async';
import 'dart:ui';
import '../models/store.dart';
import 'package:flutter_unity_widget/flutter_unity_widget.dart';

class ARNavigationPage extends StatefulWidget {
  final Store targetStore;
  
  const ARNavigationPage({
    Key? key,
    required this.targetStore,
  }) : super(key: key);

  @override
  State<ARNavigationPage> createState() => _ARNavigationPageState();
}

class _ARNavigationPageState extends State<ARNavigationPage> {
  bool _showSettings = false;
  bool _digitalHumanEnabled = true;
  bool _isVoiceMode = true;
  bool _showViewfinder = false;
  bool _isRecording = false;  // ✅ 新增：录音状态
  bool _isUnityLoading = true;  // ✅ 新增：Unity加载状态
  final TextEditingController _textController = TextEditingController();
  final FocusNode _focusNode = FocusNode();
  
  // ✅ Unity控制器
  UnityWidgetController? _unityController;

  @override
  void initState() {
    super.initState();
    print('🟢 AR导航页面初始化，_isUnityLoading = true');
    
    // ✅ 4秒后隐藏加载遮罩（足够覆盖Unity启动画面）
    Future.delayed(const Duration(seconds: 4), () {
      if (mounted) {
        print('🔴 4秒到，隐藏加载遮罩');
        setState(() {
          _isUnityLoading = false;
        });
      }
    });
  }

  @override
  void dispose() {
    _textController.dispose();
    _focusNode.dispose();
    super.dispose();
  }

  // ✅ Unity初始化回调
  void _onUnityCreated(UnityWidgetController controller) {
    _unityController = controller;
    print('✅ Unity控制器已创建');
    
    // 发送目标店铺信息给Unity
    _sendUnityMessage('OnNavigationTargetSet', widget.targetStore.id);
  }

  // ✅ 处理Unity发来的消息
  void _onUnityMessage(dynamic message) {
    print('📩 收到Unity消息: $message');
    // 可以在这里处理Unity发来的其他消息
  }

  // ✅ Unity消息发送辅助函数
  Future<void> _sendUnityMessage(String functionName, String message) async {
    if (_unityController == null) {
      print('⚠️ Unity控制器未初始化');
      return;
    }
    
    try {
      await _unityController!.postMessage(
        'FlutterMessageManager',  // Unity游戏对象名
        functionName,             // Unity中的函数名
        message,                  // 传递的参数
      );
      print('✅ 发送Unity消息: $functionName($message)');
    } catch (e) {
      print('❌ 发送Unity消息失败: $e');
    }
  }

  // 显示取景框2秒
  void _showViewfinderTemporarily() {
    setState(() {
      _showViewfinder = true;
    });
    
    Timer(const Duration(seconds: 2), () {
      if (mounted) {
        setState(() {
          _showViewfinder = false;
        });
      }
    });
    
    // ✅ 调用Unity拍照定位功能
    // Unity函数名: OnCameraCapture
    // 参数: 空字符串（触发拍照）
    _sendUnityMessage('OnCameraCapture', '');
  }

  // 切换输入模式
  void _toggleInputMode() {
    setState(() {
      _isVoiceMode = !_isVoiceMode;
      if (!_isVoiceMode) {
        // 切换到文字模式时,显示键盘
        Future.delayed(const Duration(milliseconds: 100), () {
          _focusNode.requestFocus();
        });
      } else {
        // 切换到语音模式时,隐藏键盘
        _focusNode.unfocus();
      }
    });
    
    // ✅ 通知Unity切换输入模式
    // Unity函数名: OnInputModeChanged
    // 参数: "voice" 或 "text"
    _sendUnityMessage('OnInputModeChanged', _isVoiceMode ? 'voice' : 'text');
  }

  // 发送文字消息
  void _sendTextMessage() {
    final text = _textController.text.trim();
    if (text.isEmpty) return;
    
    // ✅ 将文字信息发送给Unity
    // Unity函数名: OnTextMessageReceived
    // 参数: 用户输入的文字
    _sendUnityMessage('OnTextMessageReceived', text);
    
    // 清空输入框
    _textController.clear();
  }

  // ✅ 语音录制开始
  void _handleVoiceRecordStart() {
    setState(() {
      _isRecording = true;
    });
    
    // ✅ 调用Unity录音开始功能
    // Unity函数名: OnVoiceRecordStart
    // 参数: 空字符串（开始录音）
    _sendUnityMessage('OnVoiceRecordStart', '');
  }

  // ✅ 语音录制停止
  void _handleVoiceRecordStop() {
    setState(() {
      _isRecording = false;
    });
    
    // ✅ 调用Unity录音停止功能
    // Unity函数名: OnVoiceRecordStop
    // 参数: 空字符串（停止录音并发送）
    _sendUnityMessage('OnVoiceRecordStop', '');
  }

  // 切换数字人显示
  void _toggleDigitalHuman(bool enabled) {
    setState(() {
      _digitalHumanEnabled = enabled;
    });
    
    // ✅ 通知Unity切换数字人显示
    // Unity函数名: OnDigitalHumanToggle
    // 参数: "true" 或 "false"
    _sendUnityMessage('OnDigitalHumanToggle', enabled ? 'true' : 'false');
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Container(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topCenter,
            end: Alignment.bottomCenter,
            colors: [
              Color(0xFF87CEEB),
              Color(0xFF2E86AB),
            ],
          ),
        ),
        child: SafeArea(
          child: Stack(
            children: [
              // ✅ Unity AR界面 - 居中显示，露出顶部和底部
              _buildUnityView(),
              
              // 取景框(点击获取位置后显示)
              if (_showViewfinder)
                _buildViewfinder(),
              
              // 左上角返回键
              _buildBackButton(),
              
              // 右上角设置按钮
              _buildSettingsButton(),
              
              // 设置弹窗
              if (_showSettings)
                _buildSettingsDialog(),
              
              // 获取位置按钮
              _buildLocationButton(),
              
              // 底部对话栏
              _buildChatBar(),
              
              // ✅ Unity加载遮罩层（覆盖在最上面）
              if (_isUnityLoading)
                _buildLoadingOverlay(),
            ],
          ),
        ),
      ),
    );
  }

  // ✅ Unity视图 - 居中显示，露出顶部和底部Flutter UI
  Widget _buildUnityView() {
    return Positioned(
      top: 65,      // 留出顶部空间给返回按钮和设置按钮
      bottom: 90,  // 留出底部空间给输入框
      left: 0,
      right: 0,
      child: Container(
        decoration: BoxDecoration(
          borderRadius: BorderRadius.circular(20),
          boxShadow: [
            BoxShadow(
              color: Colors.black.withOpacity(0.3),
              blurRadius: 20,
              offset: const Offset(0, 10),
            ),
          ],
        ),
        child: ClipRRect(
          borderRadius: BorderRadius.circular(20),
          child: UnityWidget(
            onUnityCreated: _onUnityCreated,
            onUnityMessage: _onUnityMessage,  // ✅ 使用新的消息处理方法
            useAndroidViewSurface: false,
            borderRadius: const BorderRadius.all(Radius.circular(20)),
          ),
        ),
      ),
    );
  }

  // 取景框
  Widget _buildViewfinder() {
    return Align(
      alignment: Alignment(0, -0.15),  // 稍微往上移一点，避开底部输入框
      child: SizedBox(
        width: 200,
        height: 200,
        child: CustomPaint(
          painter: ViewfinderPainter(),
        ),
      ),
    );
  }

  // 左上角返回键
  Widget _buildBackButton() {
    return Positioned(
      left: 16,
      top: 16,
      child: GestureDetector(
        onTap: () {
          Navigator.pop(context);
        },
        child: Container(
          padding: const EdgeInsets.all(8),
          decoration: BoxDecoration(
            borderRadius: BorderRadius.circular(8),
            gradient: LinearGradient(
              begin: Alignment.topLeft,
              end: Alignment.bottomRight,
              colors: [
                Colors.white.withOpacity(0.25),
                Colors.white.withOpacity(0.1),
              ],
            ),
            border: Border.all(
              color: Colors.white.withOpacity(0.3),
              width: 1,
            ),
            boxShadow: [
              BoxShadow(
                color: Colors.black.withOpacity(0.2),
                blurRadius: 4,
                offset: const Offset(0, 2),
              ),
            ],
          ),
          child: ClipRRect(
            borderRadius: BorderRadius.circular(8),
            child: BackdropFilter(
              filter: ImageFilter.blur(sigmaX: 10, sigmaY: 10),
              child: const Icon(
                Icons.arrow_back,
                color: Colors.white,
                size: 24,
              ),
            ),
          ),
        ),
      ),
    );
  }

  // 右上角设置按钮
  Widget _buildSettingsButton() {
    return Positioned(
      right: 16,
      top: 16,
      child: GestureDetector(
        onTap: () {
          setState(() {
            _showSettings = !_showSettings;
          });
        },
        child: Container(
          padding: const EdgeInsets.all(8),
          decoration: BoxDecoration(
            borderRadius: BorderRadius.circular(8),
            gradient: LinearGradient(
              begin: Alignment.topLeft,
              end: Alignment.bottomRight,
              colors: [
                Colors.white.withOpacity(0.25),
                Colors.white.withOpacity(0.1),
              ],
            ),
            border: Border.all(
              color: Colors.white.withOpacity(0.3),
              width: 1,
            ),
            boxShadow: [
              BoxShadow(
                color: Colors.black.withOpacity(0.2),
                blurRadius: 4,
                offset: const Offset(0, 2),
              ),
            ],
          ),
          child: ClipRRect(
            borderRadius: BorderRadius.circular(8),
            child: BackdropFilter(
              filter: ImageFilter.blur(sigmaX: 10, sigmaY: 10),
              child: const Icon(
                Icons.settings,
                color: Colors.white,
                size: 24,
              ),
            ),
          ),
        ),
      ),
    );
  }

  // 设置弹窗
  Widget _buildSettingsDialog() {
    return GestureDetector(
      onTap: () {
        setState(() {
          _showSettings = false;
        });
      },
      child: Container(
        color: Colors.transparent,
        child: Stack(
          children: [
            Positioned(
              right: 60, 
              top: 20,
              child: GestureDetector(
                onTap: () {}, // 阻止点击弹窗内部时关闭
                child: Row(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.start,  
                  children: [
                    // 弹窗主体
                    Container(
                      padding: const EdgeInsets.symmetric(horizontal: 7, vertical: 3),
                      decoration: BoxDecoration(
                        borderRadius: BorderRadius.circular(10),
                        gradient: LinearGradient(
                          begin: Alignment.topLeft,
                          end: Alignment.bottomRight,
                          colors: [
                            Colors.white.withOpacity(0.9),
                            Colors.white.withOpacity(0.85),
                          ],
                        ),
                        border: Border.all(
                          color: Colors.white.withOpacity(0.3),
                          width: 1,
                        ),
                        boxShadow: [
                          BoxShadow(
                            color: Colors.black.withOpacity(0.15),
                            blurRadius: 8,
                            offset: const Offset(0, 3),
                          ),
                        ],
                      ),
                      child: ClipRRect(
                        borderRadius: BorderRadius.circular(10),
                        child: BackdropFilter(
                          filter: ImageFilter.blur(sigmaX: 10, sigmaY: 10),
                          child: Row(
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              const Text(
                                '数字人',
                                style: TextStyle(
                                  color: Colors.black,
                                  fontSize: 12,
                                  fontWeight: FontWeight.w500,
                                ),
                              ),
                              const SizedBox(width: 6),
                              Transform.scale(
                                scale: 0.7,
                                child: Switch(
                                  value: _digitalHumanEnabled,
                                  onChanged: (value) {
                                    _toggleDigitalHuman(value);  // ✅ 修改：使用新的切换函数
                                  },
                                  activeColor: const Color.fromARGB(255, 0, 255, 13),
                                  inactiveThumbColor: Colors.grey[400],
                                  inactiveTrackColor: Colors.grey[300],
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ),
                    // 小三角指示器
                    CustomPaint(
                      painter: TrianglePainter(),
                      size: const Size(6, 12),
                    ),
                  ],
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }

  // 获取位置按钮
  Widget _buildLocationButton() {
    return Positioned(
      right: 16,
      bottom: 140,  // 调整位置，避免被输入框遮挡
      child: GestureDetector(
        onTap: _showViewfinderTemporarily,
        child: Container(
          width: 50,
          height: 50,
          decoration: BoxDecoration(
            shape: BoxShape.circle,
            gradient: LinearGradient(
              begin: Alignment.topLeft,
              end: Alignment.bottomRight,
              colors: [
                Colors.white.withOpacity(0.25),
                Colors.white.withOpacity(0.1),
              ],
            ),
            border: Border.all(
              color: Colors.white.withOpacity(0.3),
              width: 1,
            ),
            boxShadow: [
              BoxShadow(
                color: Colors.black.withOpacity(0.2),
                blurRadius: 8,
                offset: const Offset(0, 4),
              ),
            ],
          ),
          child: ClipOval(
            child: BackdropFilter(
              filter: ImageFilter.blur(sigmaX: 10, sigmaY: 10),
              child: const Icon(
                Icons.camera_alt,
                color: Colors.white,
                size: 24,
              ),
            ),
          ),
        ),
      ),
    );
  }

  // 底部对话栏
  Widget _buildChatBar() {
    return Positioned(
      bottom: 5,
      left: 5,
      right: 5,
      child: Container(
        padding: EdgeInsets.only(
          left: 12,
          right: 12,
          bottom: 12,
          top: 12,
        ),
        decoration: BoxDecoration(
          borderRadius: const BorderRadius.all(
            Radius.circular(10),
          ),
          gradient: LinearGradient(
            begin: Alignment.topLeft,
            end: Alignment.bottomRight,
            colors: [
              Colors.white.withOpacity(0.25),
              Colors.white.withOpacity(0.15),
            ],
          ),
          border: Border.all(
            color: Colors.white.withOpacity(0.3),
            width: 1,
          ),
          boxShadow: [
            BoxShadow(
              color: Colors.black.withOpacity(0.1),
              blurRadius: 8,
              offset: const Offset(0, -2),
            ),
          ],
        ),
        child: ClipRRect(
          borderRadius: BorderRadius.circular(10),
          child: BackdropFilter(
            filter: ImageFilter.blur(sigmaX: 10, sigmaY: 10),
            child: Row(
              children: [
                // 左侧切换按钮(键盘/语音)
                GestureDetector(
                  onTap: _toggleInputMode,
                  child: Container(
                    padding: const EdgeInsets.all(8),
                    decoration: BoxDecoration(
                      color: Colors.grey[200],
                      borderRadius: BorderRadius.circular(8),
                      boxShadow: [
                        BoxShadow(
                          color: Colors.black.withOpacity(0.1),
                          blurRadius: 8,
                          offset: const Offset(0, 4),
                        ),
                      ],
                    ),
                    child: Icon(
                      _isVoiceMode ? Icons.keyboard : Icons.mic,
                      color: Colors.black87,
                      size: 24,
                    ),
                  ),
                ),
                
                const SizedBox(width: 12),
                
                // 中间输入框
                Expanded(
                  child: _isVoiceMode
                      ? _buildVoiceInputButton()
                      : _buildTextInputField(),
                ),
                
                const SizedBox(width: 12),
                
                // 右侧发送按钮(仅文字模式显示)
                if (!_isVoiceMode)
                  GestureDetector(
                    onTap: _sendTextMessage,
                    child: Container(
                      padding: const EdgeInsets.all(8),
                      decoration: BoxDecoration(
                        gradient: const LinearGradient(
                          colors: [Color.fromARGB(255, 129, 247, 198), Color.fromARGB(255, 154, 249, 119)],
                        ),
                        borderRadius: BorderRadius.circular(8),
                        boxShadow: [
                          BoxShadow(
                            color: Colors.black.withOpacity(0.3),
                            blurRadius: 8,
                            offset: const Offset(0, 4),
                          ),
                          BoxShadow(
                            color: const Color.fromARGB(255, 164, 246, 171).withOpacity(0.5),
                            blurRadius: 20,
                            offset: const Offset(0, 2),
                          ),
                        ],
                      ),
                      child: const Text(
                        '发送',
                        style: TextStyle(
                          color: Color.fromARGB(255, 1, 85, 0),
                          fontSize: 14,
                          fontWeight: FontWeight.w500,
                        ),
                      ),
                    ),
                  ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  // 语音输入按钮
  // 语音输入按钮
  Widget _buildVoiceInputButton() {
    return GestureDetector(
      onTapDown: (_) => _handleVoiceRecordStart(),  // ✅ 按下时开始录音
      onTapUp: (_) => _handleVoiceRecordStop(),     // ✅ 松开时停止录音
      onTapCancel: () => _handleVoiceRecordStop(),  // ✅ 取消时停止录音
      child: Container(
        padding: const EdgeInsets.symmetric(vertical: 12, horizontal: 16),
        decoration: BoxDecoration(
          // ✅ 根据录音状态改变颜色
          color: _isRecording ? Colors.grey[300] : Colors.grey[100],
          borderRadius: BorderRadius.circular(20),
          border: Border.all(color: Colors.grey[300]!),
          boxShadow: [
            BoxShadow(
              color: Colors.black.withOpacity(0.08),
              blurRadius: 8,
              offset: const Offset(0, 4),
            ),
          ],
        ),
        child: Center(
          child: Text(
            // ✅ 根据录音状态改变文字
            _isRecording ? '松开 发送' : '按住 说话',
            style: TextStyle(
              // ✅ 录音时文字颜色也加深
              color: _isRecording ? Colors.black87 : Colors.black54,
              fontSize: 14,
              fontWeight: _isRecording ? FontWeight.w600 : FontWeight.normal,
            ),
          ),
        ),
      ),
    );
  }

  // 文字输入框
  Widget _buildTextInputField() {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 16),
      decoration: BoxDecoration(
        color: Colors.grey[100],
        borderRadius: BorderRadius.circular(20),
        border: Border.all(color: Colors.grey[300]!),
        boxShadow: [
          BoxShadow(
            color: Colors.black.withOpacity(0.08),
            blurRadius: 8,
            offset: const Offset(0, 4),
          ),
        ],
      ),
      child: TextField(
        controller: _textController,
        focusNode: _focusNode,
        style: const TextStyle(fontSize: 14),
        decoration: const InputDecoration(
          hintText: '想聊点什么?',
          hintStyle: TextStyle(color: Colors.grey),
          border: InputBorder.none,
          contentPadding: EdgeInsets.symmetric(vertical: 12),
        ),
        onSubmitted: (_) => _sendTextMessage(),
      ),
    );
  }

  // ✅ Unity加载遮罩层
  Widget _buildLoadingOverlay() {
    print('🔵 显示Unity加载遮罩层');
    return Container(
      // 全屏覆盖
      width: double.infinity,
      height: double.infinity,
      decoration: const BoxDecoration(
        gradient: LinearGradient(
          begin: Alignment.topCenter,
          end: Alignment.bottomCenter,
          colors: [
            Color(0xFF87CEEB),
            Color(0xFF2E86AB),
          ],
        ),
      ),
      child: Column(
        mainAxisAlignment: MainAxisAlignment.center,
        children: [
          // AR图标或Logo
          Container(
            width: 100,
            height: 100,
            decoration: BoxDecoration(
              color: Colors.white.withOpacity(0.2),
              shape: BoxShape.circle,
            ),
            child: const Icon(
              Icons.view_in_ar,
              size: 60,
              color: Colors.white,
            ),
          ),
          
          const SizedBox(height: 30),
          
          // 加载指示器
          const SizedBox(
            width: 40,
            height: 40,
            child: CircularProgressIndicator(
              strokeWidth: 3,
              valueColor: AlwaysStoppedAnimation<Color>(Colors.white),
            ),
          ),
          
          const SizedBox(height: 20),
          
          // 加载文字
          const Text(
            'AR导航加载中...',
            style: TextStyle(
              color: Colors.white,
              fontSize: 18,
              fontWeight: FontWeight.w500,
              letterSpacing: 1,
            ),
          ),
          
          const SizedBox(height: 10),
          
          // 提示文字
          Text(
            '正在初始化AR场景',
            style: TextStyle(
              color: Colors.white.withOpacity(0.8),
              fontSize: 14,
            ),
          ),
        ],
      ),
    );
  }
}

// 取景框绘制器
class ViewfinderPainter extends CustomPainter {
  @override
  void paint(Canvas canvas, Size size) {
    final paint = Paint()
      ..color = Colors.white
      ..style = PaintingStyle.stroke
      ..strokeWidth = 3.0;

    const cornerLength = 30.0;

    // 左上角
    canvas.drawLine(
      const Offset(0, 0),
      const Offset(cornerLength, 0),
      paint,
    );
    canvas.drawLine(
      const Offset(0, 0),
      const Offset(0, cornerLength),
      paint,
    );

    // 右上角
    canvas.drawLine(
      Offset(size.width - cornerLength, 0),
      Offset(size.width, 0),
      paint,
    );
    canvas.drawLine(
      Offset(size.width, 0),
      Offset(size.width, cornerLength),
      paint,
    );

    // 左下角
    canvas.drawLine(
      Offset(0, size.height - cornerLength),
      Offset(0, size.height),
      paint,
    );
    canvas.drawLine(
      Offset(0, size.height),
      Offset(cornerLength, size.height),
      paint,
    );

    // 右下角
    canvas.drawLine(
      Offset(size.width, size.height - cornerLength),
      Offset(size.width, size.height),
      paint,
    );
    canvas.drawLine(
      Offset(size.width - cornerLength, size.height),
      Offset(size.width, size.height),
      paint,
    );
  }

  @override
  bool shouldRepaint(covariant CustomPainter oldDelegate) => false;
}

// 小三角指示器绘制器
class TrianglePainter extends CustomPainter {
  @override
  void paint(Canvas canvas, Size size) {
    final paint = Paint()
      ..color = Colors.white.withOpacity(0.9)
      ..style = PaintingStyle.fill;

    final path = Path();
    // 绘制指向右边的小三角
    path.moveTo(0, size.height / 2 - 6); // 顶点
    path.lineTo(size.width, size.height / 2); // 右边尖端
    path.lineTo(0, size.height / 2 + 6); // 底部顶点
    path.close();

    canvas.drawPath(path, paint);

    // 添加阴影效果
    canvas.drawShadow(
      path,
      Colors.black.withOpacity(0.2),
      2.0,
      false,
    );
  }

  @override
  bool shouldRepaint(covariant CustomPainter oldDelegate) => false;
}