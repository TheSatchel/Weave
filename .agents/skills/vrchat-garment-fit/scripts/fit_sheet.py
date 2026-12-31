"""按给定次序拼接同机位 PNG，保留完整画幅。依赖 ImageMagick 7。"""

import argparse
import csv
import subprocess
from pathlib import Path


def board_items(path):
    with path.open(encoding="utf-8-sig", newline="") as stream:
        for row in csv.DictReader(stream, delimiter="\t"):
            yield path.parent / row["file"], row["label"]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    source = parser.add_mutually_exclusive_group(required=True)
    source.add_argument("--board", type=Path, help="含 file、label 两列的 TSV，图片路径相对该表所在目录")
    source.add_argument("--item", nargs=2, action="append", metavar=("PNG", "标签"),
                        help="每张图写一次，按参数顺序排列")
    parser.add_argument("--cols", type=int, default=4, help="每行图片数")
    parser.add_argument("--width", type=int, default=480, help="每张图片的显示宽度，单位为像素")
    parser.add_argument("--font", default="/System/Library/Fonts/Hiragino Sans GB.ttc")
    parser.add_argument("--output", required=True, type=Path, help="新的 PNG 文件路径")
    args = parser.parse_args()

    try:
        items = list(board_items(args.board)) if args.board else args.item
        if not items:
            parser.error("拼图表没有图片记录")
        command = ["magick", "montage"]
        for filename, label in items:
            path = Path(filename).expanduser().resolve(strict=True)
            text = label.replace("%", "%%")
            if text.startswith("@"):
                text = "\\" + text
            command.extend(["(", "-label", text, f"png:{path}", ")"])
        command.extend([
            "-font", args.font, "-pointsize", str(max(14, round(args.width / 22))),
            "-fill", "#273648", "-background", "#F7F9FB", "-gravity", "center",
            "-tile", f"{args.cols}x", "-geometry", f"{args.width}x+5+8", "png:-",
        ])
        image = subprocess.run(command, stdout=subprocess.PIPE, check=True).stdout
        args.output.parent.mkdir(parents=True, exist_ok=True)
        with args.output.open("xb") as output:
            output.write(image)
    except FileExistsError:
        parser.error(f"已有同名文件，请为新稿指定独立路径 {args.output}")
    except (OSError, KeyError, csv.Error, subprocess.CalledProcessError) as exc:
        parser.error(f"拼图失败，{exc}")


if __name__ == "__main__":
    main()
