## 在 PICO 头显上安装、配置并运行本项目的完整指南

> 本项目是一个基于 Unity 的 VR 小游戏工程，目标运行设备为 PICO 系列头显（Neo/4/Pro/3 等）。本文档将从零开始，逐步讲解如何安装工具、修复依赖、配置构建、部署到头显并运行。

---

### 1. 环境与前置条件

- **操作系统**: Windows 10/11（64 位）
- **Unity**: 2021.3.44f1c1（必须与工程一致，以避免兼容性问题）
  - 推荐通过 Unity Hub 安装准确版本（`2021.3.44f1c1`）。
- **Unity 模块（通过 Unity Hub 勾选安装）**:
  - Android Build Support
    - Android SDK & NDK Tools（Hub 会自动安装并指向正确版本）
    - OpenJDK
- **PICO XR Unity Integration SDK**: 3.0.5（工程中引用版本）
  - 因仓库中 `Packages/manifest.json` 指向了开发者本地绝对路径（`D:/.../PICO Unity Integration SDK-3.0.5-20241105`），你需要在本机重新导入该 SDK。
- **ADB/驱动**:
  - 安装 PICO Assistant 或 Android SDK Platform-Tools（包含 adb）。
  - 头显需开启开发者模式与 USB 调试。

---

### 2. 获取与打开项目

1) 克隆或解压本仓库到本地（例如 `E:\unity\vr-game-main`）。

2) 使用 Unity Hub：
   - Add → 选择项目根目录 → 使用 Unity 版本 `2021.3.44f1c1` 打开。

3) 首次导入会触发包解析，等待 Unity 完成 Import。

---

### 3. 修复 PICO XR 包（manifest 本地路径失效问题）

仓库中 `Packages/manifest.json` 将 `com.unity.xr.picoxr` 指向了一个开发者本地路径：

```
"com.unity.xr.picoxr": "file:D:/翻墙/PICO Unity Integration SDK-3.0.5-20241105"
```

这在你的电脑上通常是无效的。请按下述任一方式修复：

- 方式 A（推荐）：通过 Package Manager 从磁盘导入
  1) 在 Unity 菜单：Window → Package Manager。
  2) 左上角 + → Add package from disk...
  3) 选择你本机已下载的 PICO XR SDK 目录中的 `package.json`（例如 `PICO Unity Integration SDK-3.0.5-20241105/package.json`）。
  4) 等待导入完成。

- 方式 B：将 SDK 复制到项目 `Packages` 并相对引用
  1) 将整个 PICO XR SDK 文件夹复制到本项目的 `Packages/com.unity.xr.picoxr/` 目录下（确保其中包含 `package.json`）。
  2) 打开 `Packages/manifest.json`，把依赖改为相对路径：
     ```
     "com.unity.xr.picoxr": "file:Packages/com.unity.xr.picoxr"
     ```
  3) 返回 Unity，等待导入与编译完成。

若你暂未拥有 SDK，请从 PICO 官方文档/开发者中心下载 PICO XR Unity Integration SDK（匹配 2021 LTS 的版本）。

---

### 4. 验证 XR 与示例资源

- 工程已包含 XR Interaction Toolkit 示例与设备模拟器资源，主要场景位于：
  - `Assets/Scenes/SampleScene.unity`
- 工程已包含 PICO XR 设置资源：
  - `Assets/XR/XRGeneralSettingsPerBuildTarget.asset`
  - `Assets/XR/Settings/PXR_Settings.asset`
  - 打开后若 XR 报错，多半是 PICO 包未正确导入（返回第 3 步处理）。

---

### 5. 在 PC 编辑器内预览（无需头显）

1) 打开场景：`Assets/Scenes/SampleScene.unity`。
2) 使用 XR Device Simulator（随 XR Interaction Toolkit 样例一同提供）：
   - Window → Analysis → Input Debugger 可查看输入，或直接在 Game 窗口聚焦后：
   - 常见默认操作（不同版本略有差异）：
     - 鼠标：转动视角
     - WASD：平移相机
     - Q/E：上下
     - Shift：加速
3) 点击 Play 测试交互逻辑（注意：与实际头显的追踪/控制器行为仍有差异，只用于快速交互验证）。

---

### 6. 切换到 Android 平台

1) File → Build Settings...
2) 选择 `Android` → 点击 `Switch Platform`（首次切换会较慢）。
3) 在 Scenes In Build 中确保勾选：`Assets/Scenes/SampleScene.unity`。

---

### 7. Player Settings 关键配置（Android）

在 Build Settings 窗口点击 `Player Settings...`，按需检查以下关键项：

- Other Settings：
  - Scripting Backend: `IL2CPP`
  - Api Compatibility Level: `.NET Standard 2.1`（默认即可）
  - Target Architectures: 勾选 `ARM64`（仅 ARM64）
  - Minimum API Level: `Android 10.0 (API Level 29)` 或更高（PICO XR 通常要求 29+）
  - Target API Level: `Automatic` 或设置为近年的 API（例如 33）
  - Graphics APIs: 建议优先 `Vulkan`（如遇兼容问题可退回 `OpenGLES3`）
  - Multithreaded Rendering: 勾选
  - Color Space: Linear（推荐，若项目已使用 Gamma，请保持一致）
  - Package Name: 按需设置（例如 `com.yourcompany.vrgame`）
  - Version / Bundle Version Code: 按需递增

- XR Plugin Management：
  - Project Settings → XR Plugin Management：
    - Android 选项卡中勾选 `PICO XR`（若看不到该项，PICO XR 包尚未正确导入）

- Audio：
  - 若使用 PICO Spatializer，请在 Audio → Spatializer Plugin 中选择对应的 PICO 插件（工程包含 `Pico.Spatializer` 相关工程文件）。

- Publishing Settings：
  - Keystore 与签名：调试阶段可用默认 Debug 签名；发布请配置正式 Keystore。

---

### 8. 连接 PICO 设备与开发者模式

1) 在 PICO 头显中开启开发者模式与 USB 调试。
   - PICO 手机端或头显设置内启用开发者选项；打开 USB 调试。
2) 用 USB 数据线连接头显与电脑。
3) 首次连接时，头显内会弹出 RSA 授权对话框，选择允许。
4) 在 PC 上确保 `adb devices` 能看到设备（命令行需在 Platform-Tools 目录或将其加入 PATH）。

---

### 9. 构建与安装运行

- 方式 A：Unity 一键构建并安装
  1) File → Build Settings... → 选择 Android。
  2) 勾选需要的场景（至少 `SampleScene`）。
  3) 选择 `Build And Run`。Unity 将打包 APK 并通过 ADB 安装到头显，随后自动运行。

- 方式 B：手动安装 APK
  1) `Build` 生成 APK 到某个目录（例如 `Builds/Android/app-arm64.apk`）。
  2) 命令行安装：
     ```bash
     adb install -r path\to\app-arm64.apk
     ```
  3) 戴上头显，从应用列表中启动。

---

### 10. 常见问题与排查

- **找不到 PICO XR 包 / 编译时报 com.unity.xr.picoxr 相关错误**
  - 原因：`manifest.json` 中引用了开发者本地绝对路径，导致你本机无法找到。
  - 解决：按第 3 节的方式 A 或 B 重新导入，并确保 Package Manager 中能看到 `PICO XR`。

- **Android SDK/NDK/JDK 丢失或版本不匹配**
  - 在 Unity Hub 的该 Unity 版本上勾选 Android Build Support 全家桶，避免手动配置路径。

- **构建后黑屏/崩溃**
  - 尝试将 Graphics API 从 Vulkan 切换至 OpenGLES3。
  - 确认 ARM64 与 IL2CPP 已启用、最小 API Level ≥ 29。
  - 通过 `adb logcat` 采集日志定位原因。

- **应用未出现在头显启动器里**
  - 确认安装成功（`adb install` 返回 Success），或在头显的“未知来源/开发者应用”列表中查找。

- **编辑器中交互与设备不一致**
  - XR Device Simulator 仅用于快速验证逻辑，不代表真实追踪/控制器行为；请以真机为准。

---

### 11. 目录结构（节选）

- `Assets/Scenes/SampleScene.unity`: 示例主场景
- `Assets/Samples/XR Interaction Toolkit/2.6.3`: XRI 示例与设备模拟器资源
- `Assets/XR/Settings/PXR_Settings.asset`: PICO XR 设置资源
- `Packages/manifest.json`: 包依赖（含 PICO XR 依赖项）
- `ProjectSettings/ProjectVersion.txt`: Unity 版本锁定为 2021.3.44f1c1

---

### 12. 版本与兼容性建议

- 建议保持 Unity 版本与本项目一致（2021.3.44f1c1）。升级 LTS 可能需要更新 PICO XR 包与相关设置。
- 若更换 PICO XR SDK 版本，请阅读该版本的变更说明（渲染、权限、手势/手部追踪、空间音频等可能有差异）。

---

### 13. 许可与鸣谢

- 本项目包含 Unity 官方 XR Interaction Toolkit 的示例资源（遵循其原始许可）。
- PICO XR Unity Integration SDK 版权归 PICO 所有，请遵循其使用与分发条款。

---

### 14. 快速清单（TL;DR）

1) 用 Unity Hub 安装 `2021.3.44f1c1` + Android Build Support（SDK/NDK/OpenJDK）。
2) 打开项目；通过 Package Manager 从磁盘导入 PICO XR SDK 3.0.5（修复 manifest 本地路径）。
3) Project Settings → XR Plugin Management（Android）勾选 `PICO XR`。
4) Player Settings：IL2CPP、ARM64、Min API ≥ 29、Vulkan 或 OpenGLES3。
5) 连接头显，开启开发者模式与 USB 调试，`adb devices` 确认连接。
6) Build And Run（或 `adb install -r` 安装 APK）。

---

### 15. 设备按键与交互映射（PICO 控制器）

说明：以下为基于 XR Interaction Toolkit 的常见默认交互，实际以项目内输入配置与 UI 提示为准。

- 右手扳机（Trigger）: 激活/选择（Select/Activate）
- 右手握把（Grip）: 抓取/释放（Grab/Release）
- 右手摇杆（Thumbstick）:
  - 上/下：前进/后退（平移移动）
  - 左/右：平移或转向（依项目配置，可能为 Snap Turn）
- A / B（或 X / Y）: 传送/二级动作（常用于 Teleport/Secondary）
- 菜单键（Menu）: 打开/关闭游戏内菜单（若实现）
- 系统键（System）: 打开系统菜单（不可被应用拦截）

提示：若需要自定义按键，请在 Unity 中检查：
- Project Settings → Input System / XR Interaction Toolkit 输入动作资产
- 场景中的 `Action Based` 交互组件（如 `Action Based Controller`）的绑定

---

### 16. 录屏与截屏

- 方式 A：头显内置录屏（最简单）
  1) 戴上头显 → 打开快捷菜单。
  2) 选择录屏/截屏 → 开始录制 → 完成后在相册/文件中查看。
  3) 注意：高分辨率录屏会影响性能，建议在性能敏感场景降低分辨率或帧率。

- 方式 B：ADB 命令录屏（无 UI 干扰）
  1) 保证 `adb devices` 能识别设备。
  2) 命令行开始录制：
     ```bash
     adb shell screenrecord /sdcard/vrgame_record.mp4 --bit-rate 8000000 --time-limit 180
     ```
  3) 停止后拉取到本地：
     ```bash
     adb pull /sdcard/vrgame_record.mp4 .
     ```

- 方式 C：scrcpy 投屏录制（需要安装 scrcpy）
  1) 安装 scrcpy（参考其 GitHub 主页）。
  2) 启动并录制到文件：
     ```bash
     scrcpy --record vrgame_record.mp4 --max-fps 60 --bit-rate 8M
     ```
  3) 可配合 `--window-title`、`--rotation` 等参数优化显示。

- 方式 D：Unity Editor 内录制（用于编辑器演示）
  1) Package Manager 安装 `Unity Recorder`。
  2) Window → General → Recorder → Recorder Window。
  3) 新建 Recording，选择 MP4，设定分辨率/帧率 → Start Recording。



