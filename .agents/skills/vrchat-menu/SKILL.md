---
name: vrchat-menu
description: Use for VRChat Expressions Menu design and debugging. Trace outfit toggles, FX Animator, face tracking and synced parameters. 用于表情菜单、轮盘分页与图标、换装联动、表情锁、面捕、OSC、百分比圆盘、256 位同步预算与存档迁移。表情メニューと同期設定。
license: MITNC-1.0
---

# VRChat 表情菜单与轮盘

[Weave](https://github.com/TheSatchel/Weave#安装技能包) · [English](https://github.com/TheSatchel/Weave/blob/main/docs/en.md) · [日本語](https://github.com/TheSatchel/Weave/blob/main/docs/ja.md)

先确定要改的版本、实际场景和用户希望保留的入口。按[轮盘实例与排障](references/menu.md)处理具体问题。没有工程时可以画菜单树、推演状态和估算预算，明确哪些值属于示例。

## 从一个按钮追到实际结果

1. 找到场景中启用的角色根和 Avatar Descriptor。查实例覆盖、Prefab、Expressions 下的 Menu 与 Parameters、Playable Layers 下的 FX。按 GUID 和 `.meta` 辨别同名文件。有插件生成或合并时分开记录编辑版和生成结果。
2. 从根沿实际引用走到目标。记下每个入口的完整层级、槽位、名称、图标、类型、值、主参数、子参数、方向标签和子菜单。单个菜单最多 8 项。遇到共用页保留全部入口，避免递归绕回。改图标时尤其注意同名控件和不同参数的同值控件。
3. 查同名参数在菜单、Expression Parameters、Animator、Parameter Driver、过渡和混合树中的读写。沿动画相对路径定位最终的对象、材质或形态键。看其他层、手势、追踪和 OSC 会不会随后覆盖。角色共用菜单而 FX 不同时，按场景分别追。
4. 分开记录本地命令、长期选择和需要他人看到的结果。逐个列出类型、默认值、Saved、Synced、Bits、Representation 和插值。按实际同步项累计位宽，分开给出单个参数的空值、全局剩余位和 SDK 最终统计。把同步改本地、降低精度、改默认值或删功能都属行为变化，先说明影响。
5. 只改指定的入口和对应联动。保留旧稿与恢复路径。按实际授权说明静态引用、模拟器、Unity 播放、本机客户端或远端观察分别覆盖了什么，未发生的运行不写成结果。

## 设计时优先回答

- 玩家常用的是哪个动作？入口以用途命名，同一类选项放在一起。首页紧张时先收纳低频微调。保留老入口时共用同一子菜单。
- 选择另一款、只脱一件、隐藏整组、恢复随套装和恢复初始搭配各改哪些值？两种顺序到达同一穿法时，应留下哪些独立选择？
- 按钮自动复位后什么要保留？进入和退出子菜单时是否有临时锁？圆盘关闭时轴值和打开标记分别怎么变？
- 菜单、手势、面捕和语音同时输入时谁控制哪个部位？一路退出或断流后，谁接管？没有明确优先级时保留原行为，说明可选方案。
- 用什么证据说明功能生效？交接时至少给出改前和改后的操作路径、触及的状态与对象、代价、未确定项。公开示例只使用虚构名称和数字。
