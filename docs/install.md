# 安装 Blender、Unity 和 VRChat SDK

[安装 Weave 技能包](../README.md#安装技能包) · [English](en.md) · [日本語](ja.md)

第一次接触 VRChat 角色制作，建议先在 Unity 里打开 SDK 自带的示例，熟悉场景和角色组件。**不用先购买素体，也不用上传角色。** 想改网格、做衣服或刷权重时，再用 Blender。

> **使用 AI 协作时，建议使用 6.3 Astra Ultra。** 在项目作者的制作测试中，平均每制作一个角色约用掉 **Pro500 每周额度的 5%–15%**。这是一项经验估算，具体用量随制作范围和返修轮数变化。手工跟着教程做无需订阅。技能安装见[首页](../README.md)。

| 你要做什么 | 需要安装什么 |
| --- | --- |
| 雕刻、改模型、做衣服 | Blender |
| 导入现成的角色包、配置表情和菜单 | Unity Hub、指定版本的 Unity Editor、VRChat Avatars SDK。Windows 可用 Creator Companion 一起安装 |
| 做衣料截面图或叠穿遮挡图 | 另见[取帧与绘图工具](../.agents/skills/vrchat-garment-fit/references/figures.md)，按输入类型准备依赖 |

先在仓库外建一个私有工作目录，或用仓库根下的 `local/`。下文以 `local/Unity/` 为 Unity 工程根。保留一份原始下载包，把可编辑副本、工程和截图都留在私有目录。这个工作流仓库本身不能作为 Unity 工程打开。

## 1. 准备 Blender

1. 从 [Blender 官网](https://www.blender.org/download/) 下载匹配系统和处理器的正式版。需要长期维护时可选 LTS。手里的源件或插件注明了 Blender 版本，就先按作者说明选版。
2. Windows 运行安装程序，macOS 打开 DMG 后把 Blender 拖进「应用程序」，Linux 解压官方安装包后启动目录里的 `blender`。不同发行方式见[安装手册](https://docs.blender.org/manual/en/latest/getting_started/installing/)。
3. 第一次启动可保留默认键位。有 `.blend` 源文件就用 **File → Open** 打开，再用 **File → Save As** 另存工作稿。只有 `.fbx` 时，新建空场景，通过 **File → Import → FBX** 导入，另存为 `.blend`。保留原骨架、单位和绑定姿势，先别改骨名或应用缩放。

拿到 `.unitypackage` 时走第 4 节的 Unity 导入流程。只改现成角色的材质或菜单，可以跳过 Blender。

## 2. 安装 Unity Hub 和编辑器

**新工程**先看 [VRChat 当前支持的 Unity 版本](https://creators.vrchat.com/sdk/upgrade/current-unity-version/)。本指南以 [Unity 2022.3.22f1](https://unity.com/releases/editor/whats-new/2022.3.22f1) 为例。若官方页面更新，优先按该页选版，精确到末尾的 `f1` 等修订号。Hub 推荐的最新版可能与 SDK 不兼容。

**已有工程**先用文本编辑器打开 `ProjectSettings/ProjectVersion.txt`，读取 `m_EditorVersion`。复原旧稿先用原版本。若需要迁移到 VRChat 支持的版本，先备份，再按[项目迁移指南](https://vcc.docs.vrchat.com/vpm/migrating/)处理副本。

1. **Windows 10/11 64 位**下载并安装 [VRChat Creator Companion（VCC）](https://vrchat.com/download/vcc)。启动后按[设置向导](https://vcc.docs.vrchat.com/guides/getting-started/)安装缺少的 Unity Hub 和 Unity Editor。已有对应版本时可以复用。
2. **macOS、Linux 或手动安装**从 [Unity Hub 官网](https://unity.com/download) 下载安装。可参考 [Windows 与 macOS 安装说明](https://docs.unity.com/en-us/hub/install-hub-win-mac)或 [Linux 安装说明](https://docs.unity.com/en-us/hub/install-hub-linux)。
3. 用 Unity ID 登录 Hub，在 **Licenses** 查看授权。符合 Unity Personal 条件且未自动激活时，选 **Add license → Get a free personal license**，阅读并接受相应条款。其他授权按 [Unity 激活说明](https://support.unity.com/hc/en-us/articles/211438683-How-do-I-activate-my-license)处理。
4. 在 **Installs** 找到目标版本。若尚未安装，打开 **Install Editor → Archive**，搜索完整版本号，或从上面的版本页点 **Install** 唤起 Hub。挑选下表所需模块。已用 Hub 装好编辑器的，可在该版本旁点 **Manage → Add modules** 补装。

| 运行 VRChat 的设备 | Unity 模块和目标平台 |
| --- | --- |
| Windows 电脑、通过电脑串流或有线连接的 PCVR 头显 | 选 **Windows**。Windows 编辑器通常已能选择此目标。macOS 或 Linux 编辑器要面向 Windows 时，安装对应版本的 **Windows Build Support (Mono)**，见[组件列表](https://unity.com/releases/editor/whats-new/2022.3.22f1) |
| Quest 一体机直接运行、Android 手机 | 安装 **Android Build Support**，展开并勾选 **Android SDK & NDK Tools** 和 **OpenJDK**，见 [Unity Android 环境设置](https://docs.unity3d.com/cn/2022.3/Manual/android-sdksetup.html)。目标选 **Android** |

## 3. 建立或打开角色工程

以下三条路线选一条。Unity 工程根是能同时看到 `Assets/`、`Packages/`、`ProjectSettings/` 的那一级目录。

### Windows 新建工程

1. 在 VCC 选 **Projects → Create New Project**，选 **Avatar** 模板。模板带有 VRChat Base 和 Avatars SDK。
2. 项目名填 `Unity`，位置选准备好的 `local/`，核对最终路径为 `local/Unity/`。若这个目录已有工程，改走下方的已有工程路线。
3. 点 **Create Project → Open Project**。初次导入可能需要一段时间。等 Unity 编译结束，再看顶部的 **VRChat SDK** 菜单。详见[官方建项说明](https://creators.vrchat.com/sdk/)。

### macOS 或 Linux 新建工程

[VCC 图形界面](https://vcc.docs.vrchat.com/)面向 Windows。其他系统可以用[官方 Avatar 工程模板](https://github.com/vrchat-community/template-avatar)起步。

1. 在模板页点 **Code → Download ZIP**，解压到私有目录。把含上述三个目录的那一层命名为 `Unity`，避免多套一层 ZIP 目录。
2. 打开 Unity Hub，在 **Projects** 中用 **Add / Open** 选择 `local/Unity/`。按[模板说明](https://vcc.docs.vrchat.com/guides/using-project-template-repos/)允许下载所需的 VRChat 包，等依赖恢复完成。
3. 如需命令行管理依赖，参考 [VPM CLI](https://vcc.docs.vrchat.com/vpm/cli/) 的平台说明。macOS 仅支持部分功能，Linux 可能需要手动设置 Hub 和编辑器路径。遇到只能在 Windows 使用的插件或需要 PC 客户端实测时，保留工程副本转到 Windows 继续。

### 已有完整工程

在 VCC 的 **Create New Project** 旁展开菜单，选 **Add Existing Project**，或用 Hub 添加工程根。保留 `.meta` 文件和 `Packages/` 里的清单。若看到升级提示，先核对第 2 节的版本，避免把唯一的原工程直接升级。VCC 管理的工程通过 **Manage Project** 管理 SDK，避免再导入一套旧 SDK，详见 [SDK 更新说明](https://creators.vrchat.com/sdk/updating-the-sdk/)。

## 4. 从官方示例过渡到自己的角色

1. **先熟悉示例。** 在新工程点 **VRChat SDK → Samples → Avatar Dynamics Robot Avatar**。在 Hierarchy 中选角色根，观察 Inspector 里的 **VRC Avatar Descriptor**。从 **VRChat SDK → Show Control Panel** 打开 SDK 面板。示例来自本机 SDK，操作见[首个角色指南](https://creators.vrchat.com/avatars/creating-your-first-avatar/)。
2. **按模型说明安装依赖。** 先阅读[素体寻找与选择](base-models.md)，确定素材版本、平台和依赖。保存并关闭 Unity。Windows 用户在插件作者的页面将所需仓库添加到 VCC，再到 **Projects → Manage Project**，点所需包旁的 **+**，如有 **Apply** 则确认。macOS 和 Linux 用户按插件作者提供的跨平台说明或 [VPM CLI](https://vcc.docs.vrchat.com/vpm/cli/) 安装。只装当前素材需要的包。
3. **导入角色。** 重新打开 Unity。通过 **Assets → Import Package → Custom Package** 选择自己的 `.unitypackage`，核对[导入列表](https://docs.unity3d.com/cn/2022.3/Manual/AssetPackagesImport.html)后点 **Import**。打开作者提供的 `.unity` 场景，或新建场景并把指定 `.prefab` 拖入 Hierarchy。自己的场景另存到 `Assets/` 下，避免混用示例角色和待修改角色。只有 FBX 时按[制作流程](workflow.md)继续绑定和配置。
4. **确认目标平台。** 在 SDK 面板的 **Builder → Platform** 查看选择。Quest 独立版按[官方切换步骤](https://creators.vrchat.com/platforms/android/setting-up-unity-for-creating-quest-content/)选择 Android。切换会触发资源重新导入。Android 角色材质须符合[移动端着色器限制](https://creators.vrchat.com/platforms/android/quest-content-limitations/)，单独保留 PC 材质。

| 素材说明或需求 | 可选工具 |
| --- | --- |
| PC 材质指定 lilToon | [lilToon 的 VPM 仓库](https://lilxyzw.github.io/vpm-repos/) |
| 服装或附件依赖某一套组件 | 按作者指定选择 [Modular Avatar](https://modular-avatar.nadena.dev/docs/intro) 或 [VRCFury](https://vrcfury.com/download/)。有两种依赖时分别安装 |
| 在 Unity 查看表情与菜单 | 在 VCC 项目包列表添加 [Gesture Manager](https://github.com/BlackStartx/VRC-Gesture-Manager)，回到 Unity 后从 **Tools → Gesture Manager Emulator** 打开 |

到这里就可以开始编辑。Unity ID 用于 Unity 的登录与授权。以后要上传时，另需满足 [VRChat 账号和信任等级要求](https://creators.vrchat.com/avatars/creating-your-first-avatar/)。

## 遇到问题时

| 现象 | 先看哪里 |
| --- | --- |
| VCC 找不到 Unity | 在 Hub 的 **Installs** 核对完整版本号，再用 VCC **Settings** 的文件夹按钮指定该版本编辑器 |
| 编译结束仍没有 VRChat SDK 菜单 | 打开 **Window → General → Console** 看第一条红色错误。确认工程用的是 Avatar 模板，包列表中有 `com.vrchat.avatars` 和 `com.vrchat.base` |
| 角色全粉或部分材质变粉 | 选中材质查看 Shader，按作者说明补装依赖，确认目标平台支持该着色器。新建 VRChat 工程用内置渲染管线，避开 URP 和 HDRP |
| 有 Missing Script 或菜单缺项 | 先查看作者列出的包和版本，再确认打开了指定场景或 Prefab。保留原组件，待依赖恢复后再处理 |
| Android 选项是灰色 | 回到 Hub，在这个工程实际使用的编辑器版本下补齐 Android 模块及两个子项，再重开工程 |

[返回首页](../README.md) · [寻找素体](base-models.md) · [开始制作](workflow.md)
