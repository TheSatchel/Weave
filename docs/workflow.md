# VRChat 换装教程，从 Blender 外套到 Unity 表情菜单

[Weave 使用指南](../README.md) · [English](en.md) · [日本語](ja.md)

先把角色放进 Unity，在本机看一次原样。再加一件外套，让它随手臂活动、能从菜单穿脱，脱下后恢复内搭和身体。只想体验现成角色时，做完第 1 步就可以跳到第 4 步。

开始前按[安装指南](install.md)准备 Avatars 工程，按[素体选择指南](base-models.md)取得允许相应用途的素材。下文以仓库根目录下的 `local/Unity/` 为工程根，`Assets/` 均相对它。原始下载包放在 `local/Originals/`，可编辑源件放在 `local/Source/`，也可将整个工作区放在仓库外。

## 1. 留一份原样，建立工作场景

**已经有 VRChat Prefab**。按作者说明先安装依赖和着色器，再用 `Assets → Import Package → Custom Package…` 导入可信的 `.unitypackage`。在 Project 窗口找作者指定的 `.prefab`，右键选 `Create → Prefab Variant`，将变体放到自己的 `Assets/Work/`。如果作者把配置留在示例场景的实例上，先打开该场景，用 `File → Save As` 保存副本，保留实例覆盖。

**只有已绑定的人形模型**。把 FBX 和贴图放进 `Assets/Work/`。选中 FBX，在 Inspector 的 `Rig` 中选 `Humanoid → Create From This Model → Apply`，打开 `Configure` 对照左右骨骼和姿势。按材质槽分配贴图与着色器。只有衣服或未绑定的网格还不能单独作为这个人形角色使用。参见 [Unity 人形导入设置](https://docs.unity3d.com/cn/2022.3/Manual/ConfiguringtheAvatar.html)。

1. 没有现成场景时，选 `File → New Scene`，把变体或已配置的模型拖进 Hierarchy，根位置设为 `(0, 0, 0)`，保存为 `Assets/Work/Avatar.unity`。场景里只启用当前要预览的角色。
2. 选中角色根对象，看 Animator 的 Avatar 是否指向正确的人形映射。已有 `VRC Avatar Descriptor` 时保留原配置。缺少时用 `Add Component` 添加，在侧面和正面把 `View Position` 小球放在双眼之间，按模型实际具备的口型键或下颌骨设置 `LipSync`。参见 [VRChat 首个角色指南](https://creators.vrchat.com/avatars/creating-your-first-avatar/)。
3. 保存场景。记下当前外观、身体遮挡值、菜单和 FX 引用。**[Prefab 变体](https://docs.unity3d.com/2022.3/Documentation/Manual/PrefabVariants.html)仍会引用原资产**。要改材质、菜单、参数或控制器时，先在 Project 窗口复制对应资源，改用副本。子菜单和动画片段也可能共享。不要把变体上的修改应用回原 Prefab。

## 2. 让外套跟着角色动

已有独立外套并能随角色活动时，直接到第 3 步。新做外套可以从下面两条路中选一条。

| 手上有什么 | 操作 |
| --- | --- |
| 为同版素体制作的衣物 Prefab | 按作者说明将衣物放在角色根下。若使用 Modular Avatar 且尚未配置合骨，右键衣物根，选 `[ModularAvatar] Setup Outfit`，在 Play Mode 观察袖子是否跟随手臂。已带配置的衣物先看现有组件。[官方穿衣示例](https://modular-avatar.nadena.dev/docs/tutorials/clothing) |
| Blender 源件或自己做的衣片 | 把源件另存为 `local/Source/Coat-v01.blend`。在同一绑定姿势下保留完整素体和内搭，把外套做成单独对象。沿肩、腋下和肘部留量，让衣物的 Armature 修改器指向对应骨架，按骨名分配顶点组，修整袖口和弯肘处权重。先抬臂再复位，观察内搭是否露出。 |

从 Blender 交到 Unity 时，选中外套和配套骨架，走 `File → Export → FBX`，启用 `Selected Objects`，沿用素体的单位与轴向。只导衣物时排除参照身体、相机和灯光，无需动作时关闭 `Bake Animation`。有形态键时留意 `Apply Modifiers` 对导出的影响。[Blender FBX 选项](https://docs.blender.org/api/4.5/bpy.ops.export_scene.html)

把新 FBX 放在 `Assets/Work/Coat-v01.fbx`。若单独导出了衣物骨架，按上表合骨或沿用工程原有的绑定方式。仅把衣服拖到角色根下，衣服仍可能跟着自己的骨架。抬臂时袖子留在原地，先查骨骼引用。只有弯到一半才穿插，再看[版型与权重](../.agents/skills/vrchat-wardrobe/SKILL.md)和[截面与遮挡](../.agents/skills/vrchat-garment-fit/SKILL.md)。

贴合工具直接读取 Prefab。如果衣服只存在于场景实例中，或合骨只在插件生成后生效，先在工作副本中取得已经绑定且包含目标衣物的 Prefab。不要把改动应用回作者原件。

## 3. 用同一个开关控制外套和遮挡

下面用原生 FX 做一个**默认脱下**的开关。若衣物插件已经生成同一开关，沿用它的配置，避免两个控制器同时改同一属性。

| 菜单状态 | 参数 `Clothing/Coat` | 外套对象 Active | 身体的外套专用遮挡键 |
| --- | --- | --- | --- |
| 脱下 | `false` | 关 | 恢复原值，例为 0 |
| 穿上 | `true` | 开 | 只收进衣物盖住的区域，例为 100 |

这两个数是例子。没有专用遮挡键时只切外套，保留身体。若内搭也用同一个键，先按内搭与外套的四种组合确定遮挡值，再由同一层统一控制。脱外套时内搭仍需要的遮挡要继续生效。

1. **录两个片段**。用相同层级的临时角色副本录制，清空副本根 Animator 的 Controller 槽，保留 Avatar。选中副本根，打开 `Window → Animation → Animation`，用 `Create` 和 `Create New Clip` 分别建 `CoatOff.anim` 与 `CoatOn.anim`。用 `Add Property` 给两个片段都添加外套对象的 `Is Active`，有专用遮挡键时再加对应的 Blend Shape。在第 0 帧填入表中的值。退出录制并移除临时副本。保留片段，Unity 自动生成的临时控制器不用接到正式角色。[Unity 动画片段](https://docs.unity3d.com/2022.3/Documentation/Manual/animeditor-CreatingANewAnimationClip.html)
2. **接入 FX**。在工作角色的 Descriptor 里找到 `Playable Layers → FX`。有自定义控制器就接入其副本，没有时可从 SDK 默认 FX 示例复制一份。双击该控制器，添加同名 Bool 参数 `Clothing/Coat`，默认关闭。新建权重为 1 的层，将两个片段拖入，设 `CoatOff` 为默认状态。建立双向过渡，去程条件为 `true`，回程为 `false`。两条过渡都关闭 `Has Exit Time`，即时切换用时设为 0，沿用工程的 Write Defaults 设置。[VRChat 动画层](https://creators.vrchat.com/avatars/playable-layers/)
3. **接入轮盘**。在 Descriptor 的 `Expressions` 中指定菜单和参数副本。缺少时用 `Assets → Create → VRChat → Avatars` 下的 `Expressions Menu` 与 `Expression Parameters` 创建。参数表添加同名 Bool，默认关闭。若要其他人看见穿脱，勾选 `Synced`，需有 1 位同步余量。要记住上次穿法再勾选 `Saved`。在有空位的菜单点 `Add Control`，名称填“外套”，类型选 `Toggle`，参数选 `Clothing/Coat`。[菜单与参数](https://creators.vrchat.com/avatars/expression-menu-and-controls/)

需要一键换装、随套装或单件覆盖时，接着读[轮盘实例与排障](../.agents/skills/vrchat-menu/references/menu.md)。它沿用外套这个例子，说明如何记录三种选择、只同步一个穿脱结果。

## 4. 本机预览与留稿

在 Unity 保存场景，打开 `VRChat SDK → Show Control Panel`，登录后进入 `Builder`。选对角色和目标平台，先看错误提示与性能评级。使用 Windows 客户端时选 **Build & Test**，完成后进 VRChat 的 `Avatars → SDK Test Avatars`，选中并应用。Android 和 Quest 另见[设备连接与本地构建](https://creators.vrchat.com/platforms/android/build-test-mobile/)。

在镜前打开表情轮盘，穿上、抬臂、放下、脱下，再切一次原来的搭配。菜单亮了但外套不动，沿“菜单参数 → FX 条件 → 片段内的对象路径”查。脱下后身体缺了一块，回看关闭片段和其他层对遮挡键的写入。

**本机测试只对自己可见**，多人同步需要另行观察。[Build & Publish](https://creators.vrchat.com/avatars/creating-your-first-avatar/) 会上传到 VRChat，即使选择 Private 也会上传。只在本机预览就停在 Build & Test。

把同机位的原样、穿上和脱下画面归到 `local/Preview/v01/`。在私有工作区一起保存 Blender 源件、Unity 的 `Assets/`（含 `.meta`）、`Packages/`、`ProjectSettings/`，记下场景入口、实际用的素体与工具版本、平台和未解决的问题。下一稿从明确选定的版本继续，详见[角色制作与接续](../.agents/skills/vrchat-avatar/SKILL.md)。
