"""Check an isolated PlayerPresentationAudit run and inventory presentation sources."""
from collections import Counter
import csv
from pathlib import Path
import re
import sys

root = Path(__file__).resolve().parents[1]
folder = Path(sys.argv[1])
if not (folder / "complete.txt").read_text().startswith("Presentation sweep finished"):
    raise SystemExit("Incomplete player run")
with (folder / "labels.tsv").open(encoding="utf-8-sig") as source:
    rows = list(csv.DictReader(source, delimiter="\t"))
counts = Counter(row["view"] for row in rows)
if not counts:
    raise SystemExit("No text captured")
issues = [row for row in rows if row["flag"]]
with (folder / "coverage.csv").open("w", newline="", encoding="utf-8-sig") as report:
    out = csv.writer(report)
    out.writerow(["View", "Text instances", "Flags", "Screenshot"])
    for view, count in sorted(counts.items()):
        shot = folder / (view + ".png")
        if not shot.is_file():
            raise SystemExit(f"Missing screenshot for {view}")
        out.writerow([view, count, sum(r["view"] == view for r in issues), shot.name])
with (folder / "inventory.csv").open("w", newline="", encoding="utf-8-sig") as report:
    out = csv.writer(report)
    out.writerow(["Candidate source", "Entry points or nodes (reachability unconfirmed)"])
    for path in sorted((root / "Assets").rglob("*")):
        if path.suffix not in {".cs", ".json", ".yarn", ".prefab", ".unity", ".txt"}:
            continue
        if any(s in path.parts for s in ("Editor", "Obsolete Yarns", "TextMesh Pro")):
            continue
        if re.search(r"(Checks|Capture|Probe|Tests)$", path.stem):
            continue
        text = path.read_text(encoding="utf-8-sig", errors="replace")
        if path.suffix == ".cs" and '"' not in text:
            continue
        entries = re.findall(r"^\s*title:\s*([^\n]+)" if path.suffix == ".yarn" else
                             r"\bpublic\s+(?:static\s+)?void\s+(\w+)\(", text, re.M)
        out.writerow([path.relative_to(root).as_posix(), " | ".join(entries)])
print(f"{len(counts)} views, {len(rows)} text instances, {len(issues)} flagged")
for row in issues:
    print(row["view"], row["flag"], row["text"][:100])
sys.exit(bool(issues))
