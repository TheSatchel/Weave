# Weave

**VRChat 改模与角色制作技能包 · VRChat Avatar Skills for Codex**

简体中文 · [English quickstart](docs/en.md) · [日本語ガイド](docs/ja.md) · [skills.sh](https://www.skills.sh/thesatchel/weave) · [下载技能包 ZIP](https://github.com/TheSatchel/Weave/releases/latest/download/Weave-Codex-Skills.zip)

Weave 提供四个可独立安装的 Agent Skills。用 Codex 接手已有的 VRChat Avatar，在 Blender 里制作衣服，在 Unity 里排查穿模，接上换装轮盘、表情菜单和面捕。手工制作也可以直接跟着教程做。

[安装技能包](#安装技能包) · [安装 Blender、Unity 和 SDK](docs/install.md) · [寻找素体](docs/base-models.md) · [第一件能穿脱的外套](docs/workflow.md) · [换装与穿模排障](#换装与穿模排障)

> **建议使用 6.3 Astra Ultra。** 在项目作者的制作测试中，平均每制作一个角色约消耗 **Pro500 每周额度的 5%–15%**。这是经验估算，实际用量会随制作范围、素材准备情况和返修轮数变化。

## 安装技能包

**手动安装**　下载 [Weave-Codex-Skills.zip](https://github.com/TheSatchel/Weave/releases/latest/download/Weave-Codex-Skills.zip)，解压后把需要的 `vrchat-*` 文件夹放进项目的 `.agents/skills/`，例如 `.agents/skills/vrchat-menu/SKILL.md`。已有同名技能时先保留自己的修改。手动安装无需 npm。

v0.1.1 的技能 ZIP 内每个技能都有 `LICENSE`。许可提及的 [NOTICE.md](https://github.com/TheSatchel/Weave/blob/v0.1.1/NOTICE.md) 在完整源码根目录。单独安装不会带入仓库的 `.gitignore`。使用取帧示例前，请在仓库外的私有目录操作，把命令中的技能目录换成实际安装路径，避免把 `local/` 下的模型和输出提交到宿主项目。

### 使用 Skills CLI

准备 [Git](https://git-scm.com/downloads) 和带 npm、npx 的 [Node.js](https://nodejs.org/)。[Skills CLI 1.13.1](https://registry.npmjs.org/skills/1.13.1) 需要 Node.js 22.20.0 或更高版本。在使用 Codex 的项目根目录打开终端，运行以下命令安装默认分支的四个技能。

```sh
npx skills add TheSatchel/Weave --skill "*" -a codex
```

要与 v0.1.1 的技能 ZIP 保持一致，改用 `npx skills@1.13.1 add TheSatchel/Weave@v0.1.1 --skill "*" -a codex`。

在 [skills.sh](https://www.skills.sh/thesatchel/weave) 查看四个技能，或运行 `npx skills add TheSatchel/Weave --list` 浏览清单。只需要一个技能时，用下表对应的 [Skills CLI 命令](https://github.com/vercel-labs/skills/blob/main/docs/commands.md)。

| 想解决的问题 | 单项安装命令 |
| --- | --- |
| [VRChat 改模、素体与角色版本](.agents/skills/vrchat-avatar/SKILL.md) | `npx skills add TheSatchel/Weave --skill vrchat-avatar -a codex` |
| [Blender 衣服制作、叠穿和换装](.agents/skills/vrchat-wardrobe/SKILL.md) | `npx skills add TheSatchel/Weave --skill vrchat-wardrobe -a codex` |
| [Unity 服装贴合与穿模排查](.agents/skills/vrchat-garment-fit/SKILL.md) | `npx skills add TheSatchel/Weave --skill vrchat-garment-fit -a codex` |
| [表情菜单、FX 和参数同步](.agents/skills/vrchat-menu/SKILL.md) | `npx skills add TheSatchel/Weave --skill vrchat-menu -a codex` |

### 下载完整工作流

想把指南、示例和工具一起留在本机，可以从[版本发布页](https://github.com/TheSatchel/Weave/releases)选择固定版本，也可以[下载主分支 ZIP](https://github.com/TheSatchel/Weave/archive/refs/heads/main.zip)并解压，或用 Git 克隆。

```sh
git clone https://github.com/TheSatchel/Weave.git
cd Weave
```

用 [Codex](https://developers.openai.com/codex/quickstart/) 打开包含本页和 `.agents/` 的目录。按 [Codex Skills 说明](https://developers.openai.com/codex/skills/)使用项目技能，在对话中输入 `$` 选择。完整仓库已包含四个技能，无需再执行安装命令。Unity Hub 打开的则是你自己的 Unity 工程。

## 第一次做 VRChat 角色

1. **先在 Unity 里看到一个角色。** 按[安装指南](docs/install.md)装好 Unity Hub、VRChat 支持的编辑器和 Avatars SDK。在 Avatar 工程打开 `VRChat SDK → Samples → Avatar Dynamics Robot Avatar`。这一步不用买模型。要改网格、权重或衣片时，再安装 Blender。
2. **选适合自己的素体。** [素体寻找指南](docs/base-models.md)提供 BOOTH、Jinxxy 和 VRoid Studio 入口、中日英搜索词及询问作者的模板。先弄清商品是否含本体、衣服下面的网格是否完整，以及允许怎样改造和使用。
3. **做一个可以撤回的改动。** 跟着[第一件能穿脱的外套](docs/workflow.md)，从 Prefab 或已绑定的 FBX 开始。让袖子跟着手臂走，从菜单穿上外套，脱下时恢复内搭和体表。最后在本机预览。

## 给 Codex 的改模提示词

打开要处理的项目，说明目标场景、素材和改动范围。在对话里输入 `$` 选择技能，或直接使用下面的请求。

- **接手工程**　`$vrchat-avatar` 只读查看当前场景。找出角色实际使用的 Prefab、身体网格、菜单和 FX，告诉我从哪一稿继续。
- **制作衣服**　`$vrchat-wardrobe` 按我的参考设计外套。保留内搭，说明抬臂时肩袖应该在哪里留量。
- **定位穿模**　`$vrchat-garment-fit` 对照已有的截面和正侧面图，判断袖口那条线来自描边、翻面还是穿插。
- **调整轮盘**　`$vrchat-menu` 追一下为什么换鞋会把袜子也换掉。保留原有入口，算清需要的同步位，先不改工程。

四个技能可以按需组合。自动取帧需要自己的已绑定 Prefab、可用的 Unity 编辑器和[额外绘图工具](.agents/skills/vrchat-garment-fit/references/figures.md)。已有 PNG 或 TSV 可以跳过取帧。技能包不含角色模板，也不会自动把角色上传到 VRChat。

## 换装与穿模排障

### 为什么只有抬手时袖子会穿模？

先看袖子是否跟手臂一起动。袖子留在原地时，先查衣物骨架和合骨设置。袖子跟着动、只在屈肘中段露出皮肤时，比较肘部的体表和衣物权重，再用[同姿势截面和遮挡图](.agents/skills/vrchat-garment-fit/references/figures.md)看两层在哪儿相交。红色区域只能说明该角度下的遮挡关系。

### 为什么换鞋会把袜子也换掉？

先查选鞋命令是否同时写了袜款，再看动画有没有切换鞋袜共用的父物体。把“只脱鞋”“隐藏鞋袜”“随套装”分别列清，保留用户单独选过的袜子。[换装轮盘实例](.agents/skills/vrchat-menu/references/menu.md#算一次跨页的位宽)给出跨页状态表和排查顺序。

### 表情菜单亮了，为什么衣服没显示？

从当前角色的 Avatar Descriptor 沿菜单、Expression Parameters、FX 过渡和动画片段追到目标对象。简单开关先核对参数名和动画路径。若有 Parameter Driver 转换命令，继续跟到它写入的最终参数。使用 Modular Avatar 时，另看插件合并的控制器。参见[外套开关的录制和接入](docs/workflow.md#3-用同一个开关控制外套和遮挡)。

### VRChat 表情菜单占满 8 格，等于同步参数用完了吗？

两者分别计算。单页 8 格用完可以分子页，256 位同步预算则按实际同步的参数位宽计算。同一参数在两页出现只算一份，但必须能表示两页使用的所有值。参见[轮盘与同步预算](.agents/skills/vrchat-menu/references/menu.md#预算不够时先找谁在写)。

## 素材放在哪里

推荐把个人素材放在仓库外。完整仓库也预留了由 Git 忽略的 `local/` 路径。使用者自己按需建立下面的目录。

```text
local/
├─ Originals/    原始下载包、版本与使用条款
├─ Source/       Blender 工作稿和候选网格
├─ Unity/        自己的 Assets、Packages 和 ProjectSettings
└─ Preview/      按稿次保留的截图、截面、取景配置和日志
```

单独安装技能不会改写现有项目的素材管理规则。Git 忽略规则也不控制在线助手的数据访问。请按素材许可决定能提供哪些文件，公开反馈时仅附脱敏的步骤和必要文字。

## VRChat avatar modding with Codex

The [English quickstart](docs/en.md) includes installation, four copyable prompts, and examples for Blender outfit fitting, clothing clipping in Unity and VRChat Expressions Menu toggles. Start with the free SDK sample or use your own licensed avatar.

## VRChat アバター改変と着せ替え

[日本語ガイド](docs/ja.md)では、Codex スキルの導入から、Blender での衣装制作、Unity での貫通対策、表情メニューの設定まで、日本語の依頼例とともに紹介します。

## 许可

源码与文档按 [MIT + NO CLAUDE 1.0](LICENSE) 公开，包含特定主体与用途限制。参阅[素材与第三方说明](NOTICE.md)及[协作约定](AGENTS.md)。
