"""将 Unity 导出的截面线段按同一原点和毫米比例排版，依赖 Pillow 9.1+。"""

import argparse
import csv
import math
from collections import defaultdict
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


LAYERS = {
    "body": ("体表", "#426683"),
    "garment": ("目标衣物", "#2C9969"),
    "outer": ("外层", "#C36914"),
}
AXES = {"X": ("Z", "Y"), "Y": ("X", "Z"), "Z": ("X", "Y")}
# 以双倍像素绘制细线，输出时缩回原尺寸。
COLS, CELL_W, CELL_H, HEADER = 3, 1000, 840, 112
PLOT_W, PLOT_H = 844, 654


def read_sections(args):
    segments = defaultdict(lambda: defaultdict(list))
    with args.tsv.open(encoding="utf-8-sig", newline="") as stream:
        for row in csv.DictReader(stream, delimiter="\t"):
            if row["pose"] != args.pose or row["axis"] != args.axis:
                continue
            if row["variant"] not in args.variant or row["surface"] not in args.surfaces:
                continue
            plane = float(row["plane_mm"])
            if plane not in args.planes:
                continue
            coords = [row[k] for k in ("a0_mm", "b0_mm", "a1_mm", "b1_mm")]
            if not all(coords):
                continue
            line = tuple(map(float, coords))
            if all(math.isfinite(n) for n in line):
                segments[row["variant"], plane][row["surface"]].append(line)
    return segments


def shared_view(segments, bounds):
    a, b = [], []
    for layers in segments.values():
        for lines in layers.values():
            for x0, y0, x1, y1 in lines:
                a.extend((x0, x1))
                b.extend((y0, y1))
    if bounds:
        a.extend([bounds[0], bounds[2]])
        b.extend([bounds[1], bounds[3]])
    if not a:
        return None
    scale = .94 * min(PLOT_W / max(1, max(a) - min(a)), PLOT_H / max(1, max(b) - min(b)))
    target = 166 / scale
    unit = 10 ** math.floor(math.log10(target))
    tick = next(n * unit for n in (1, 2, 5, 10) if n * unit >= target)
    return (min(a) + max(a)) / 2, (min(b) + max(b)) / 2, scale, tick


def draw_plot(draw, left, top, layers, view, font):
    mid_a, mid_b, scale, tick = view
    right, bottom = left + PLOT_W, top + PLOT_H
    x0 = left + PLOT_W / 2 - mid_a * scale
    y0 = top + PLOT_H / 2 + mid_b * scale
    spacing = tick * scale
    for i in range(math.ceil((left - x0) / spacing), math.floor((right - x0) / spacing) + 1):
        x = x0 + i * spacing
        draw.line((x, top, x, bottom), fill="#DFE6EC", width=2)
        draw.text((x, bottom + 30), f"{i * tick:g}", font=font, anchor="mm", fill="#526376")
    for j in range(math.ceil((y0 - bottom) / spacing), math.floor((y0 - top) / spacing) + 1):
        y = y0 - j * spacing
        draw.line((left, y, right, y), fill="#DFE6EC", width=2)
        draw.text((left - 10, y), f"{j * tick:g}", font=font, anchor="rm", fill="#526376")
    for surface, (_, color) in LAYERS.items():
        for a0, b0, a1, b1 in layers.get(surface, []):
            draw.line((x0 + scale * a0, y0 - scale * b0,
                       x0 + scale * a1, y0 - scale * b1), fill=color, width=4)


def layout(args, segments):
    title = ImageFont.truetype(args.font, 39)
    label = ImageFont.truetype(args.font, 33)
    small = ImageFont.truetype(args.font, 27)
    rows = math.ceil(len(args.planes) / COLS)
    block = HEADER + rows * CELL_H
    image = Image.new("RGB", (COLS * CELL_W, len(args.variant) * block), "#F0F4F7")
    draw = ImageDraw.Draw(image)
    view = shared_view(segments, args.bounds)
    a, b = AXES[args.axis]
    for index, variant in enumerate(args.variant):
        start = index * block
        text = f"{variant}    {args.pose}    横轴 {a}  ·  纵轴 {b}   (mm)"
        draw.text((35, start + 55), text, font=title, fill="#223347", anchor="lm")
        for slot, surface in enumerate(args.surfaces):
            name, color = LAYERS[surface]
            x, y = COLS * CELL_W - 840 + slot * 270, start + 55
            draw.line((x, y, x + 62, y), fill=color, width=7)
            draw.text((x + 78, y), name, font=label, fill=color, anchor="lm")
        for i, plane in enumerate(args.planes):
            left = i % COLS * CELL_W
            top = start + HEADER + i // COLS * CELL_H
            draw.rectangle((left + 7, top, left + CELL_W - 7, top + CELL_H - 14), fill="white")
            draw.text((left + 36, top + 49), f"{args.axis} = {plane:+g} mm",
                      font=label, fill="#223347", anchor="lm")
            layers = segments.get((variant, plane), {})
            missing = [LAYERS[key][0] for key in args.surfaces if not layers.get(key)]
            if missing:
                draw.text((left + CELL_W - 38, top + 49), "缺片  " + "、".join(missing),
                          font=small, fill="#96391E", anchor="rm")
            if layers and view:
                draw_plot(draw, left + 111, top + 98, layers, view, small)
    return image.resize((image.width // 2, image.height // 2), Image.Resampling.LANCZOS)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("tsv", type=Path, help="Unity 的 sections.tsv")
    parser.add_argument("--variant", required=True, action="append", help="稿次名，可重复传入以分组上下对照")
    parser.add_argument("--pose", required=True, help="姿势名")
    parser.add_argument("--axis", required=True, type=str.upper, choices=AXES)
    parser.add_argument("--planes", required=True, type=float, nargs="+", help="按显示顺序列出切面位置，单位 mm")
    parser.add_argument("--surfaces", nargs="+", choices=LAYERS, default=list(LAYERS))
    parser.add_argument("--bounds", type=float, nargs=4, metavar=("A0", "B0", "A1", "B1"),
                        help="统一视窗的毫米范围，顺序为横轴最小、纵轴最小、横轴最大、纵轴最大")
    parser.add_argument("--font", default="/System/Library/Fonts/Hiragino Sans GB.ttc")
    parser.add_argument("--output", type=Path, required=True, help="新的 PNG 文件路径")
    args = parser.parse_args()
    try:
        image = layout(args, read_sections(args))
        args.output.parent.mkdir(parents=True, exist_ok=True)
        with args.output.open("xb") as output:
            image.save(output, format="PNG")
    except FileExistsError:
        parser.error(f"已有同名文件，请为新稿指定独立路径 {args.output}")
    except (OSError, KeyError, ValueError, csv.Error) as exc:
        parser.error(f"绘制失败，{exc}")


if __name__ == "__main__":
    main()
