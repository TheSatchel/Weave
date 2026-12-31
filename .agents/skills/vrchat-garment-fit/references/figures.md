# VRChat 服装穿模排查，用 Unity 画截面与遮挡图

[服装贴合技能](../SKILL.md) · [安装 Weave](https://github.com/TheSatchel/Weave#安装技能包)

已有图片时直接拼图，已有线段表时直接绘图。只有需要新的姿势、切面或机位才打开 Unity。下面的命令从 **Weave 仓库根目录** 执行。若单独安装技能，把 `.agents/skills/vrchat-garment-fit` 换成实际技能目录，并在仓库外保存私人资料。

| 手上的输入 | 入口 | 需要安装 |
| --- | --- | --- |
| PNG 或 `board.tsv` | [fit_sheet.py](../scripts/fit_sheet.py) 排版 | Python、ImageMagick 7、中文字体 |
| `sections.tsv` | [sections.py](../scripts/sections.py) 绘制切面 | Python、Pillow、中文字体 |
| 已绑定的角色 Prefab | [capture.py](../scripts/capture.py) 取帧并调用以上两个工具 | 以上全部、对应版本的 Unity 和可用图形设备 |

## 1. 准备工具

装 [Python 3](https://www.python.org/downloads/)（建议 3.12 或 3.13）和 [ImageMagick 7](https://imagemagick.org/download/)。Windows 安装时把 `magick` 加入 PATH，再打开 PowerShell。macOS 使用 Homebrew 时可运行 `brew install imagemagick`。Linux 发行版若只提供旧版，可从官网下载 7 系列。用虚拟环境安装 [Pillow](https://pillow.readthedocs.io/en/stable/installation/basic-installation.html)。

**Windows PowerShell**

```powershell
py -3 -m venv .venv
.\.venv\Scripts\python.exe -m pip install "Pillow>=9.1"
New-Item -ItemType Directory -Force local
Copy-Item .agents/skills/vrchat-garment-fit/references/profile.example.json local/fit-shirt.json -Confirm
```

**macOS 或 Linux**

```sh
python3 -m venv .venv
.venv/bin/python -m pip install 'Pillow>=9.1'
mkdir -p local
cp -i .agents/skills/vrchat-garment-fit/references/profile.example.json local/fit-shirt.json
```

已有工作配置就保留它，另开新文件。示例使用常见的系统字体路径。如果文字显示为方框，用 `--font` 指向本机支持中文的字体文件。Unity 版本见工程的 `ProjectSettings/ProjectVersion.txt`。安装见[环境指南](https://github.com/TheSatchel/Weave/blob/main/docs/install.md)。

## 2. 把示例改成自己的取景配置

[profile.example.json](profile.example.json) 展示如何拍一件上衣。所有路径和数字都是示例，不对应任何附带的模型。用 UTF-8 文本编辑器修改 `local/fit-shirt.json`。不要在 JSON 里写注释。

1. 在 Unity 的 Project 窗口选一个已绑定的角色 Prefab，复制从 `Assets/` 开始的路径作为 `prefab`。在 Prefab 模式中展开根物体，找到挂有 **SkinnedMeshRenderer** 的身体和上衣。假设层级是 `Avatar → Wardrobe → Shirt`，就把 `garment` 写成 `Wardrobe/Shirt`，不包含根名。用同样方法填 `body`。
2. 想看叠穿，把 `outer` 改为外套渲染器路径，否则保留空字符串。每层需要一个独立的蒙皮渲染器。只有材质槽不同的合并网格不能直接分层。工具按指定路径取网格，默认隐藏的对象也会参与。
3. 在身体渲染器的 BlendShapes 中找出会收起本部位的键，按真实名字填 `masks`。例如 `["HideTorso"]` 只在完整体表图里把该键置零。没有时留 `[]`。有叠穿内收键时，`tuckShape` 填上衣上的键名，单穿用 0，叠穿用 100。留空则沿用当前形态。
4. 以角色根局部原点为基准，按 1 Unity 单位对应 1 米换算为毫米。可在工作副本根下临时放空物体，把它移到目标部位，以其本地 Position 乘 1000 得到 `centerMm`。示例以高度 1200 mm 为中心，水平取景宽 `widthMm` 为 700 mm。`width` 和 `height` 是输出像素。`minMm`、`maxMm` 分别限定三维切面裁窗的下界与上界。
5. `sections` 先填最能暴露问题的轴和一组有符号的 `planesMm`。示例沿 Y 从下到上切六次，另存六个 X 截面。每个平面都要穿过目标和裁窗。自动绘图使用第一组的前六个值。若更改了切面高度，后续重画命令也要改。
6. 首次用空的 `joints` 保持原姿势。需要动作时在 `poses` 数组内再放一项，并把 `views` 中某个 `pose` 改成新姿势名。下面是假设骨路径的例子。按实际层级、左右方向与活动范围修改。

```json
{
  "name": "抬臂",
  "joints": [
    {"path": "Rig/Spine/Shoulder/UpperArm", "euler": {"x": 0, "y": 0, "z": 25}}
  ]
}
```

每个姿势从原局部旋转开始，按列出的顺序应用绕角色根轴的增量，角度单位为度。多关节从父到子写。`views` 中每一项是一列，`yaw`、`pitch` 为水平方向和俯仰角。两者为零从根的 +Z 一侧看向目标。`motionView` 以固定机位拍所有姿势。骨骼姿势与相机方向分开改。

## 3. 在临时工程取帧

先保存工作副本。仅使用可信工程，Unity 导入时可以执行其中的编辑器代码。脚本复制 `Assets/`、`Packages/`、`ProjectSettings/`，在临时工程的 `Assets/__FitTools/` 放入取帧代码。该目录应留给工具。软链接可能仍然指向原件，外部本地包的相对路径在临时目录也可能失效。提前准备好可独立打开的副本和足够的磁盘空间。脚本不会自动替你合骨或应用场景覆盖。

**Windows PowerShell** 示例选用 Hub 的默认安装位置。根据实际编辑器版本和字体修改。

```powershell
.\.venv\Scripts\python.exe .agents/skills/vrchat-garment-fit/scripts/capture.py --project local/Unity --profile local/fit-shirt.json --out local/Preview/shirt-v01 --unity "C:\Program Files\Unity\Hub\Editor\2022.3.22f1\Editor\Unity.exe" --font "C:\Windows\Fonts\msyh.ttc"
```

**macOS** 默认按工程版本在 Hub 安装目录查找编辑器。非默认路径用 `--unity` 指向应用包内的 `Contents/MacOS/Unity`。

```sh
.venv/bin/python .agents/skills/vrchat-garment-fit/scripts/capture.py \
  --project local/Unity --profile local/fit-shirt.json \
  --out local/Preview/shirt-v01 --font '/System/Library/Fonts/Hiragino Sans GB.ttc'
```

**Linux** 同样使用上一条命令，改用本机字体并加 `--unity` 指向实际的 `Editor/Unity`。需要图形上下文，保留图形设备。取帧工具针对 Unity 内置渲染管线。

- 每次为 `--out` 选尚不存在的新目录。省略 `--candidate` 时只拍原版。加 `--candidate local/Source/Shirt-v02.asset` 时再拍一组贴合稿。候选必须是可独立加载的 Mesh 资产，与目标有相同的骨序、绑定姿势和材质槽顺序。数量相同无法证明顺序相同。
- `--plot-pose` 可指定已定义的姿势。默认使用最后一列的姿势。每个姿势可用 `plotPlanesMm` 从第一轴已有的切面中挑选不同位置。
- [Unity 入口](../scripts/Unity/Editor/FitCapture.cs) 直接读取 Prefab 保存的状态。插件运行后才生成的衣服、Animator 过渡、PhysBone 惯性和客户端同步需要单独观察。
- 整个输出目录留在私有工作区。里面有 `Unity.log`、配置、网格信息、截面坐标和图片。传了候选还会保留 `Candidate.asset`。如果只在排版阶段中断，已有数据可以直接重画。

## 4. 读图与重画

### 截面图

蓝线代表体表，绿线代表目标衣物，橙线代表外层。每格共用相同的毫米比例。`截面-完整体表.png` 只解除指定的遮挡，`截面-默认遮挡.png` 保留 Prefab 的数值。有外层时还会输出 `截面-叠穿.png`。两稿会在同一张截面图里上下对照。

| 固定轴 | 图面横轴 / 纵轴 | 用途 |
| --- | --- | --- |
| X | Z / Y | 从中线到体侧，比较胸前、背部和侧缝 |
| Y | X / Z | 同一高度看衣摆、腰口和裤管 |
| Z | X / Y | 从前到后看袖窿、肩线和左右接片 |

[截面实现](../scripts/Unity/Editor/FitSpace.cs) 使用 [BakeMesh](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SkinnedMeshRenderer.BakeMesh.html) 冻结网格，转到根局部坐标，导出三角形与切面的交段。共面三角形跳过，开口不会自动连线。缺片时先看 `meshes.tsv`、姿势名、平面和裁窗。非均匀缩放或镜像层级需用已知长度复核，切勿重复乘根缩放。

### 遮挡图

打开 `原版/遮挡对照.png`。每列保持相同姿势和机位，从上到下读。选了候选时另看 `贴合稿/` 下的同一格。

| 行 | 这行回答什么 |
| --- | --- |
| 原材质 | 在灰色体表上，衣料、纹理和描边看起来怎样 |
| 完整体表 | 解除指定遮挡后，哪些体表从这个角度在衣料之前或与它等深 |
| 默认遮挡 | 保留 Prefab 遮挡后，哪些红区还在 |
| 叠穿 | 只有配置外层才出现。内搭在哪些区域位于外套之前或与它等深 |

[相机](../scripts/Unity/Editor/FitCamera.cs)和[深度着色器](../scripts/Unity/FitDepth.shader)用外壳深度与模板显示红区。红色面积不能换算为穿透毫米数。遇到开口、透明裁切或双面衣料，结合相邻截面、斜侧机位、衣物单独图和原材质叠穿图判断。

### 从已有结果继续

以下在 macOS 或 Linux 的仓库根目录执行。Windows 可用 PowerShell 将 Python 路径换成 `.\.venv\Scripts\python.exe`，给两条命令都加上本机的 `--font`。下面示例使用配置原有的 X 平面，未填写外层。

```sh
.venv/bin/python .agents/skills/vrchat-garment-fit/scripts/sections.py local/Preview/shirt-v01/sections.tsv --variant 原版 --pose 原姿势 --axis X --planes -150 -90 -30 30 90 150 --surfaces body garment --output local/Preview/shirt-v01/纵切.png
.venv/bin/python .agents/skills/vrchat-garment-fit/scripts/fit_sheet.py --board local/Preview/shirt-v01/原版/board.tsv --cols 4 --width 480 --output local/Preview/shirt-v01/四列.png
```

Linux 也需要显式加 `--font`。重画默认遮挡时用 `--pose 原姿势-默认`，叠穿用 `--pose 原姿势-叠穿` 并把 `outer` 加入 `--surfaces`。比较双稿时追加 `--variant 贴合稿`。只有零散 PNG 时，把 `--board` 及其文件名换成多组 `--item 文件.png 标签`。新图不要覆盖旧稿。

[回到贴合工序](../SKILL.md)
