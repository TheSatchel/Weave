"""在独立的临时 Unity 工程中取帧、导出截面，再用两种固定版式出图。"""
import argparse
import json
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
FONT = "/System/Library/Fonts/Hiragino Sans GB.ttc"


def stage_project(project, stage, candidate):
    for name in ("Assets", "Packages", "ProjectSettings"):
        source = project / name
        if sys.platform == "darwin":
            # 同一 APFS 卷上用写时复制，跨卷时退回普通副本。
            result = subprocess.run(["cp", "-cR", str(source), str(stage)])
            if result.returncode == 0:
                continue
            if (stage / name).exists():
                shutil.rmtree(stage / name)
        shutil.copytree(source, stage / name, symlinks=True)
    tools = stage / "Assets" / "__FitTools"
    shutil.copytree(HERE / "Unity", tools)
    if candidate:
        shutil.copy2(candidate, tools / "Candidate.asset")


def make_plates(output, cfg, variants, args):
    for name in variants:
        folder = output / name
        for source, dest, columns in (("board.tsv", "遮挡对照.png", len(cfg["views"])),
                                      ("motion.tsv", "姿势序列.png", 4)):
            if source == "motion.tsv" and not cfg.get("motionView"):
                continue
            subprocess.run([sys.executable, str(HERE / "fit_sheet.py"), "--board", str(folder / source),
                            "--cols", str(columns), "--font", args.font, "--output", str(folder / dest)],
                           check=True)
    pose = args.plot_pose or cfg["views"][-1]["pose"]
    plane_set = cfg["sections"][0]
    axis = plane_set["axis"]
    pose_cfg = next(p for p in cfg["poses"] if p["name"] == pose)
    values = pose_cfg.get("plotPlanesMm", plane_set["planesMm"][:6])
    planes = [str(mm) for mm in values]
    a, b = {"X": "zy", "Y": "xz", "Z": "xy"}[axis]
    bounds = [str(cfg[key][coord]) for key in ("minMm", "maxMm") for coord in (a, b)]
    command = [sys.executable, str(HERE / "sections.py"), str(output / "sections.tsv"),
               "--axis", axis, "--planes", *planes, "--bounds", *bounds, "--font", args.font]
    if not cfg.get("outer"):
        command.extend(["--surfaces", "body", "garment"])
    for name in variants:
        command.extend(["--variant", name])
    states = [("", "完整体表"), ("-默认", "默认遮挡")]
    if cfg.get("outer"):
        states.append(("-叠穿", "叠穿"))
    for suffix, label in states:
        subprocess.run([*command, "--pose", pose + suffix,
                        "--output", str(output / f"截面-{label}.png")], check=True)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--project", required=True, type=Path, help="含 Assets 的项目根目录")
    p.add_argument("--profile", required=True, type=Path, help="路径、姿势和机位 JSON")
    p.add_argument("--out", required=True, type=Path, help="独立、尚不存在的稿次目录")
    p.add_argument("--unity", type=Path, help="Unity 可执行文件，默认按工程版本查找 macOS Hub 目录")
    p.add_argument("--font", default=FONT, help="可显示中文的字体文件")
    p.add_argument("--plot-pose", help="主截面图姿势，默认取末列姿势")
    p.add_argument("--candidate", type=Path, help="同骨序和材质槽的独立 Mesh .asset")
    args = p.parse_args()
    project = args.project.expanduser().resolve()
    output = args.out.expanduser().resolve()
    candidate = args.candidate.expanduser().resolve() if args.candidate else None
    profile = args.profile.expanduser().resolve()
    cfg = json.loads(profile.read_text(encoding="utf-8-sig"))
    if not cfg.get("poses") or not cfg.get("views") or not cfg.get("sections"):
        p.error("请在配置中列出姿势、机位和截面。")
    if args.plot_pose and args.plot_pose not in {pose["name"] for pose in cfg["poses"]}:
        p.error("--plot-pose 应匹配配置中的姿势名。")
    if any(project / part in (output, *output.parents)
           for part in ("Assets", "Packages", "ProjectSettings", "Library", "Temp")):
        p.error("请将稿次目录放在 Preview 下或工程外。")
    if args.unity:
        unity = args.unity.expanduser().resolve()
    else:
        version = (project / "ProjectSettings/ProjectVersion.txt").read_text()
        editor = next(s.split()[-1] for s in version.splitlines() if s.startswith("m_EditorVersion:"))
        unity = Path("/Applications/Unity/Hub/Editor") / editor / "Unity.app/Contents/MacOS/Unity"
    if not unity.is_file():
        p.error("找不到工程指定的 Unity，请用 --unity 传入对应版本的可执行文件。")
    mode = "candidate" if candidate else "original"
    variants = ["原版"] if mode == "original" else ["原版", "贴合稿"]
    try:
        output.mkdir(parents=True)
    except FileExistsError:
        p.error(f"稿次目录已存在，请另取新名字 {output}")
    shutil.copyfile(profile, output / "profile.json")
    if candidate:
        shutil.copyfile(candidate, output / "Candidate.asset")
        candidate = output / "Candidate.asset"
    log = output / "Unity.log"
    with tempfile.TemporaryDirectory(prefix="GarmentFit-") as tmp:
        stage = Path(tmp)
        stage_project(project, stage, candidate)
        command = [str(unity), "-batchmode", "-quit", "-projectPath", str(stage),
                   "-executeMethod", "GarmentFit.FitCapture.Run", "-logFile", str(log),
                   "-fitConfig", str(output / "profile.json"), "-fitMode", mode, "-fitOut", str(output)]
        result = subprocess.run(command, cwd=stage)
        if result.returncode:
            raise SystemExit(f"Unity 取帧中断，已写出的文件保留在稿次目录。详情见 {log}")
    make_plates(output, cfg, variants, args)
    print(output)


if __name__ == "__main__":
    main()
