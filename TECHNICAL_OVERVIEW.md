## 技术拆解文档（从零构建解析）

> 本文档从工程结构、依赖、XR 配置、输入/交互、场景、构建流水线与 PICO 适配等维度，系统性拆解该项目是如何构建与运行的，以便你在其基础上扩展或迁移。

---

### 1. 项目概览

- **定位**: 面向 PICO 头显的 Unity VR 小游戏样板，包含 XR Interaction Toolkit 示例资源与基础移动输入示例。
- **Unity 版本**: 2021.3.44f1c1（必须与工程一致，避免包/序列化兼容问题）。
- **平台目标**: Android（ARM64），XR 运行时由 PICO XR 插件提供。

关键版本锚点：

```1:3:ProjectSettings/ProjectVersion.txt
m_EditorVersion: 2021.3.44f1c1
m_EditorVersionWithRevision: 2021.3.44f1c1 (0c301d0bd4e3)
```

---

### 2. 依赖与技术栈

- **核心依赖**（节选）：
  - XR Interaction Toolkit（Samples 已导入）
  - PICO XR Unity Integration（自定义包路径导入）
  - TextMeshPro、Timeline、UGUI、Visual Scripting 等常用包

依赖声明：

```12:16:Packages/manifest.json
    "com.unity.ugui": "1.0.0",
    "com.unity.visualscripting": "1.9.4",
    "com.unity.xr.picoxr": "file:D:/翻墙/PICO Unity Integration SDK-3.0.5-20241105",
    "com.unity.modules.ai": "1.0.0",
```

说明：`com.unity.xr.picoxr` 通过 `file:` 指向本地 SDK 目录，在其他机器上需按 README 第 3 节修复为“从磁盘导入”或“相对路径”。

---

### 3. XR 管线与 PICO XR 集成

- 使用 `XR Plugin Management` 管理各平台的 XR Loader。
- Android 平台启用了 PICO XR Loader，Standalone 平台未配置 Loader（编辑器内可用设备模拟器）。

全局 XR 设置：

```41:80:Assets/XR/XRGeneralSettingsPerBuildTarget.asset
--- !u!114 &1771090881240273348
MonoBehaviour:
  m_Name: Android Settings
  m_LoaderManagerInstance: {fileID: 8625570638589769183}
  m_InitManagerOnStart: 1
--- !u!114 &8625570638589769183
MonoBehaviour:
  m_Name: Android Providers
  m_AutomaticLoading: 0
  m_AutomaticRunning: 0
  m_Loaders:
  - {fileID: 11400000, guid: c966d734eb14c5345b1aaae3c691f27c, type: 2}
```

PICO XR 运行参数：

```11:20:Assets/XR/Settings/PXR_Settings.asset
MonoBehaviour:
  m_Name: PXR_Settings
  stereoRenderingModeAndroid: 0
  systemDisplayFrequency: 0
  optimizeBufferDiscards: 1
  enableAppSpaceWarp: 0
  systemSplashScreen: {fileID: 0}
```

补充：旧版 `XRSettings.asset` 处于关闭告警状态，影响不大。

```1:10:ProjectSettings/XRSettings.asset
{
    "m_SettingKeys": [
        "VR Device Disabled",
        "VR Device User Alert"
    ],
    "m_SettingValues": [
        "False",
        "False"
    ]
}
```

---

### 4. 输入与交互（Input + XRI）

- 样例主要依赖 XRI（XR Interaction Toolkit）提供的交互器、移动与传送组件。
- 额外自定义脚本 `InputManager.cs` 展示了基于 `UnityEngine.XR` 低层 API 读取控制器摇杆并做简单位移：

```6:25:Assets/InputManager.cs
public class InputManager : MonoBehaviour
{
    public InputDevice leftHandController;//...

    private void Start()
    {
        leftHandController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);//...

    }
        private void Update()
    {
            Vector2 pos;//...

            leftHandController.TryGetFeatureValue(CommonUsages.primary2DAxis, out pos);

            if (pos.y > 0)
            {
                transform.position += new Vector3(0, 0, 0.1f);
            }
            else
            {
                if (pos.y < 0)
                {
                    transform.position -= new Vector3(0, 0, 0.1f);
                }
            }
    }
}
```

实践建议：若后续迁移到新输入系统（Input System），可使用 `Action Based Controller` 映射摇杆到 `Move`，由 `DynamicMoveProvider` 驱动角色移动，避免直接位移 `transform`。

---

### 5. 场景结构（SampleScene）

- 主场景：`Assets/Scenes/SampleScene.unity`，在构建设置中已加入：

```7:13:ProjectSettings/EditorBuildSettings.asset
EditorBuildSettings:
  m_Scenes:
  - enabled: 1
    path: Assets/Scenes/SampleScene.unity
  m_configObjects:
    Unity.XR.PXR.Settings: {fileID: 11400000, guid: a50ffdad9ff0aa34c9671e547e4a310d, type: 2}
    com.unity.xr.management.loader_settings: {fileID: 11400000, guid: ca23f7eb2ecadda449ffee4c95219571, type: 2}
```

- 典型对象（示意）：
  - XR Origin / Camera Offset / 主相机
  - Left/Right Controller（基于 XRI 的交互器、线框可视化、输入绑定）
  - 交互对象（可抓取、传送区域等，来源于 XRI 样例）

说明：详细层级较长，核心是 XRI 的 `XR Ray Interactor`、`Teleportation Provider`、`Action Based Controller` 等标准组件。

---

### 6. 构建流水线（Android + PICO）

1) 平台切换：File → Build Settings → Android → Switch Platform。
2) XR Plugin Management（Android）：勾选 PICO XR（加载 `PXR_Loader`）。
3) Player Settings（关键）：
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64（仅）
   - Minimum API Level: ≥ 29（Android 10）
   - Graphics API: Vulkan（若兼容问题可用 OpenGLES3）
   - Color Space: Linear（推荐）
4) Scenes In Build：确保 `SampleScene` 已勾选。
5) Build 或 Build And Run：连接头显（ADB），生成并安装 APK。

环境一致性与 SDK：
 - 使用 Unity Hub 安装 Android SDK/NDK/OpenJDK，避免路径问题。
 - PICO XR 包需按 README 修复为可被本机识别的来源。

---

### 7. 目录与资源要点

- `Assets/Scenes/SampleScene.unity`：示例主场景
- `Assets/XR/Settings/PXR_Settings.asset`：PICO XR 运行时参数
- `Assets/XR/Loaders/PXR_Loader.asset`：PICO Loader 资源句柄（由 XR Plugin Management 引用）
- `Assets/Samples/XR Interaction Toolkit/2.6.3`：XRI 示例与设备模拟器
- `Assets/InputManager.cs`：自定义输入示例脚本
- `Packages/manifest.json`：包依赖清单（包含 PICO XR）

---

### 8. 扩展与定制建议

- 输入系统：
  - 从 `UnityEngine.XR` 迁移到 Input System 的 `InputAction`，统一管理控制器输入。
  - 使用 `Action Based Controller` + `DynamicMoveProvider`/`Teleportation Provider` 组合可快速扩展移动方式。

- 交互与 UI：
  - 使用 `XR UI Input Module` 支持世界空间 UI 交互。
  - 为抓取/射线交互配置交互图层与可视化反馈（Line Visual、Reticle）。

- 性能与质量：
  - 在 PICO 上优先保证 72/90Hz 稳定帧率；必要时降低分辨率、关掉过高质量照明/阴影。
  - Shader/后处理效果谨慎启用，VR 中成本较高。

- 打包发布：
  - 使用自定义 keystore；区分 Debug/Release；为商店发布准备合规权限与隐私策略。

---

### 9. 常见问题（工程层面）

- `com.unity.xr.picoxr` 找不到：
  - 见 README“修复 PICO XR 包”章节，改为“从磁盘导入”或“相对路径”。

- 构建后黑屏/崩溃：
  - 切换 Graphics API（Vulkan ↔ OpenGLES3）；确认 ARM64 + IL2CPP + Min API ≥ 29。

- 编辑器模拟与真机不一致：
  - 设备模拟器仅供逻辑验证，追踪/控制器行为以真机为准。

---

### 10. 从零复现最小可运行版本（操作清单）

1) 新建 2021.3.44f1c1 工程（3D URP/内置渲染均可）。
2) 安装依赖：
   - Package Manager：导入 XRI + Samples（Device Simulator、Starter Assets）。
   - 导入 PICO XR SDK（与本工程一致版本），Android 平台勾选 `PICO XR`。
3) 创建 XR Origin（XRI 模板），添加 Teleportation Provider、Ray Interactor、Line Visual。
4) 创建基本交互对象（Grab/Teleport Anchors）。
5) 将示例 `InputManager.cs` 挂在一个可见对象上，验证摇杆前后移动。
6) 切换 Android 平台，设置 IL2CPP/ARM64/API Level/Graphics API，Build And Run 至 PICO。

---

### 11. 附录：更多参考片段

- PXR_Loader 资源标识：

```12:15:Assets/XR/Loaders/PXR_Loader.asset
MonoBehaviour:
  m_Name: PXR_Loader
```

---

如需，我可以基于你的目标设备与交互需求，补充项目结构图、输入映射表与构建自动化（CI）示例。


