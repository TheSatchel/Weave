# Weave

**VRChat 角色制作技能包 · VRChat Avatar Skills for Codex**

从一份可编辑的素体出发，在 Blender 里做衣服，到 Unity 里接上换装轮盘、表情和面捕。Weave 提供四个可以单独使用的 Agent Skills、中文入门教程和本地服装贴合工具。只想手工制作也可以直接读教程。

[安装技能包](#安装技能包) · [安装环境](docs/install.md) · [寻找素体](docs/base-models.md) · [做第一件外套](docs/workflow.md) · [轮盘与同步](.agents/skills/vrchat-menu/references/menu.md) · [服装截面图](.agents/skills/vrchat-garment-fit/references/figures.md)

> **建议使用 6.3 Astra Ultra。** 在项目作者的制作测试中，平均每制作一个角色约消耗 **Pro500 每周额度的 5%–15%**。这是经验估算，实际用量会随制作范围、素材准备情况和返修轮数变化。

## 第一次做角色

1. **先在 Unity 里看到一个角色。** 按[安装指南](docs/install.md)装好 Unity Hub、VRChat 支持的编辑器和 Avatars SDK。在 Avatar 工程打开 `VRChat SDK → Samples → Avatar Dynamics Robot Avatar`。这一步不用买模型。要改网格、权重或衣片时，再安装 Blender。
2. **选适合自己的素体。** [素体寻找指南](docs/base-models.md)提供 BOOTH、Jinxxy 和 VRoid Studio 入口、中日英搜索词及询问作者的模板。先弄清商品是否含本体、衣服下面的网格是否完整，以及允许怎样改造和使用。
3. **做一个可以撤回的改动。** 跟着[第一件能穿脱的外套](docs/workflow.md)，从 Prefab 或已绑定的 FBX 开始。让袖子跟着手臂走，从菜单穿上外套，脱下时恢复内搭和体表。最后在本机预览。

## 安装技能包

### 在现有项目中安装

装有 [Node.js 和 npm](https://nodejs.org/) 时，在目标项目根目录打开终端。用 [Skills CLI](https://github.com/vercel-labs/skills/blob/main/docs/commands.md) 安装四个技能到当前项目。

```sh
npx skills add TheSatchel/Weave --skill "*" -a codex
```

只想先看清单，或只需要轮盘技能，可以分别使用下面两条命令。

```sh
npx skills add TheSatchel/Weave --list
npx skills add TheSatchel/Weave --skill vrchat-menu -a codex
```

### 下载完整工作流

想把指南、示例和工具一起留在本机，可以从[版本发布页](https://github.com/TheSatchel/Weave/releases)选择固定版本，也可以[下载主分支 ZIP](https://github.com/TheSatchel/Weave/archive/refs/heads/main.zip)并解压，或用 Git 克隆。

```sh
git clone https://github.com/TheSatchel/Weave.git
cd Weave
```

用 [Codex](https://developers.openai.com/codex/quickstart/) 打开包含本页和 `.agents/` 的目录。按 [Codex Skills 说明](https://developers.openai.com/codex/skills/)使用项目技能，在对话中输入 `$` 选择。完整仓库已包含四个技能，无需再执行安装命令。Unity Hub 打开的则是你自己的 Unity 工程。

## 选一个技能开始

| 技能 | 什么时候用 | 可以直接发给 Codex 的请求 |
| --- | --- | --- |
| [`$vrchat-avatar`](.agents/skills/vrchat-avatar/SKILL.md) | 接手已有角色、确定版本、修改体型、管理性能和追踪 | 用 $vrchat-avatar 只读查看我的工程。找出当前场景实际使用的 Prefab、身体网格、菜单和 FX，告诉我从哪一稿继续。 |
| [`$vrchat-wardrobe`](.agents/skills/vrchat-wardrobe/SKILL.md) | 制作衣服、鞋袜、材质和可独立穿脱的搭配 | 用 $vrchat-wardrobe 按我的参考设计外套。保留内搭，说明抬臂时肩袖应该在哪里留量。 |
| [`$vrchat-garment-fit`](.agents/skills/vrchat-garment-fit/SKILL.md) | 用同姿势截面与遮挡图定位穿模 | 用 $vrchat-garment-fit 对照已有的截面和正侧面图，帮我判断袖口那条线来自描边、翻面还是穿插。 |
| [`$vrchat-menu`](.agents/skills/vrchat-menu/SKILL.md) | 整理轮盘与图标、FX、表情锁和同步参数 | 用 $vrchat-menu 追一下为什么换鞋会把袜子也换掉。保留原有入口，算清需要的同步位，先不改工程。 |

四个技能可以按需组合。自动取帧需要你自己的已绑定 Prefab、可用的 Unity 编辑器和[额外绘图工具](.agents/skills/vrchat-garment-fit/references/figures.md)。已有 PNG 或 TSV 可以跳过取帧。技能包不含角色模板，也不会自动把角色上传到 VRChat。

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

## English

Weave is a collection of four **VRChat avatar creation skills for Codex**. Use them to plan Blender edits, fit outfits to a rigged character, investigate clothing clipping in Unity, and build VRChat Expressions Menus with FX Animator, face tracking and parameter sync. The step-by-step guides are in Chinese. Bring your own licensed assets. No avatars, base meshes, textures or third-party SDKs are bundled.

Run `npx skills add TheSatchel/Weave --list` to browse the skills. Choose [avatar setup](.agents/skills/vrchat-avatar/SKILL.md), [outfit design](.agents/skills/vrchat-wardrobe/SKILL.md), [garment fitting](.agents/skills/vrchat-garment-fit/SKILL.md) or [Expressions Menu design](.agents/skills/vrchat-menu/SKILL.md). See the [license](LICENSE) for use restrictions.

## 日本語

Weave は VRChat アバターの制作・改変に使える Codex 向けのスキル集です。Blender での衣装制作、Unity での着せ替え、衣装の貫通対策、表情メニューと同期パラメーターの設定を扱います。ガイド本文は中国語です。アバターや素体は同梱していません。

## 许可

源码与文档按 [MIT + NO CLAUDE 1.0](LICENSE) 公开，包含特定主体与用途限制。参阅[素材与第三方说明](NOTICE.md)及[协作约定](AGENTS.md)。
