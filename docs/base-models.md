# VRChat 素体怎么选，怎么买到可编辑的模型

[Weave 使用指南](../README.md) · [English](en.md) · [日本語](ja.md)

想先熟悉 Unity，可以直接用 SDK 自带的示例。想改体型、做衣服或自由换装，先找**带骨架、蒙皮和完整身体网格，且作者允许你修改的模型**。成品角色也可能包含这样的素体，关键看下载包里有什么。

## 从哪里开始

| 想做的事 | 入口 | 第一步 |
| --- | --- | --- |
| 免费熟悉 VRChat 工程 | [VRChat 官方入门](https://creators.vrchat.com/avatars/creating-your-first-avatar/#try-vrchats-example-avatar) | 按[安装指南](install.md)建好 Avatars 项目，打开 `VRChat SDK → Samples → Avatar Dynamics Robot Avatar`。在 Hierarchy 选角色根，看看 Avatar Descriptor 和模型如何关联。 |
| 找现成角色或共用素体 | [BOOTH 的 VRChat 角色分类](https://booth.pm/en/browse/3D%20Characters?tags%5B%5D=VRChat) | 先看角色本体，再按本体名找配套衣服。可加 `無料` 找免费版，留意试用版和付费完整版的差异。 |
| 按体型、平台和预算筛选 | [Jinxxy 的 Avatars 分类](https://jinxxy.com/market/avatars) | 在 Social VR Platforms 选 VRChat 或 VRChat: Quest，再选 Avatar Types 和价格。也可从[免费区](https://jinxxy.com/market/browse?max_price=0)进入，注意区分角色与配件。 |
| 自己捏人或从头建模 | [VRoid Studio](https://vroid.com/en/studio) 或 [Blender](https://www.blender.org/download/) | 捏人可从 VRoid 开始，保留可编辑工程。导出的 VRM 需要[兼容的转换工具](https://github.com/esperecyan/VRMConverterForVRChat)才能按这套 Unity 流程接入。特殊体型可在 Blender 自建网格、骨架和权重。 |

## 怎样搜到本体

在站内先搜一组短词，结果太少时去掉格式或功能限制。日语站点优先用日文，中文关键词也适合找介绍和试穿视频。下载时回到作者店铺。

| 目标 | 中文 | 日文 | 英文 |
| --- | --- | --- | --- |
| 找可改的身体 | `VRChat 素体 带骨骼` | `VRChat 素体 FBX` | `VRChat rigged base` |
| 找带源件的整模 | `VRChat 原创模型 源文件` | `オリジナル3Dモデル 素体あり` | `VRChat avatar blend file` |
| 找兽形 | `VRChat 兽人 素体` | `ケモノ アバター 素体` | `VRChat furry base` |
| 找试穿和配套衣物 | `角色名 试穿 换装` | `角色名 試着`、`角色名 対応衣装` | `avatar name demo`、`avatar name outfit` |

把“角色名”换成商品标题里的原名。看到 `○○対応`，先找 `内容物` 或 `同梱物`。例如标题写支持十种角色，内容只有衣服 Prefab，且标着 `アバター本体は付属しません`，买到的只有衣服。可顺着 `対応アバター` 下的链接找到本体，再核对作者主页、版本和更新记录。

作者提供试穿世界或 Demo 时，可在镜子前转身、抬臂、下蹲，观察肩肘、腰胯和衣摆。试穿能帮助判断动作与外观，源文件内容和编辑权限仍要看商品说明。

## 买之前问清这四件事

1. **能改到哪一步？** 只改颜色，找材质和贴图。要重做衣服，优先找带绑定的 `.blend` 或 `.fbx`，确认衣服下面保留了身体网格，遮挡能恢复。只列 `.unitypackage` 时，问清里面是否有可编辑网格。只有身体的开发包还可能缺头部、表情和 Unity 预制体。
2. **能穿想要的衣服吗？** 比对本体与衣服支持的具体版本、体型滑块和脚型。两者都标了 Humanoid，只说明采用人形骨架映射，肩宽、骨骼路径、绑定姿势和形态键仍可能不同。需要重做绑定时先读 [VRChat 骨架要求](https://creators.vrchat.com/avatars/rig-requirements/)。
3. **能在目标设备上用吗？** Quest 串流电脑看 PC 版，头显独立运行要看 Android 版，核对是否另有优化预制体、支持哪些材质和功能。对照[移动端优化指南](https://creators.vrchat.com/platforms/android/quest-content-optimization/)，把必装的着色器、插件和另售的配件算进预算。
4. **能按计划使用吗？** 打开商品页的 `利用規約` 或 `Terms`。分别查个人修改、VRChat 私用上传、允许其他玩家使用的公开上传、委托他人修改、商用与署名、原件或改件再分发。委托时还要看双方是否都要购买、能交接哪些文件。使用 [VN3 模板](https://www.vn3.org/)的作品也有各自选项。VRoid 的预设、示例和外购素材请分别看[使用指南](https://vroid.com/en/studio/guidelines)和作者条款。

准备用本仓库的[贴合取景工具](../.agents/skills/vrchat-garment-fit/references/figures.md)时，还需要能分别选中身体和衣服的蒙皮渲染器（`SkinnedMeshRenderer`）。仅靠材质槽区分的合并网格，无法直接填写两条独立路径。

商品页没写全时，可以直接问作者。按实际需要删减下面这段。

> 您好，我想在 Blender 里制作可换装的衣服，完成后仅在 VRChat 私用。这个版本是否提供带骨架和权重的 FBX 或 Blender 文件？衣服遮住的身体网格是否完整？如果委托他人协助修改，双方需要分别购买吗？允许交接哪些文件？

> Blenderで着せ替え用の衣装を作り、VRChatで個人利用したいと考えています。この商品にボーンとウェイトが設定済みのFBXまたはBlendファイルは含まれますか？衣装で隠れている部分も含め、素体のメッシュはすべて残っていますか？改変を依頼する場合、依頼者と作業者の双方が購入する必要はありますか？受け渡し可能なファイルも教えていただけると幸いです。

## 下载后怎样放

1. 从作者提供的下载入口取原包，连同说明、对应版本的许可和商品链接保存在仓库外，或本仓库的 `local/Originals/<商品代号>/<版本>/`。保留原包，换版另存。订单、下载凭证和带令牌的链接只留在个人账户里。
2. 在私有副本里工作。Unity 项目可放在 `local/Unity/`，按作者说明先装依赖，再导入角色包，打开指定场景或 Prefab。Blender 源件另存到 `local/Source/`。只拿到 FBX 时，需要自行配置材质、骨架映射和 Avatar Descriptor。
3. 记下本次使用的模型版本、场景、Prefab、身体网格和骨架。回到[制作流程](workflow.md)开始第一处改动。公开交流时只提供必要的操作步骤和作者公开页面，保留原包、工程、截图、网格数据和日志在本地。
