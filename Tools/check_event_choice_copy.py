"""Check player-facing order text in the campaign Yarn catalogue."""

import re
from pathlib import Path


def main():
    root = Path(__file__).resolve().parents[1] / "Assets/Yarn/Test"
    errors = []
    count = 0
    for path in sorted(root.rglob("*.yarn")):
        for number, line in enumerate(path.read_text(encoding="utf-8-sig").splitlines(), 1):
            if not line.lstrip().startswith("->"):
                continue
            count += 1
            order = re.split(r" <<|<<|\s+#| \| | //", line.split("->", 1)[1], maxsplit=1)[0]
            order = re.sub(r"\{[^{}]*\}", "", order)
            if re.search(r"\d|\\\[|\bno cost\b", order, re.I):
                errors.append(f"{path.name}:{number}: move the mechanical preview below the order")
            for field in ("cost", "reward", "terms", "odds"):
                if len(re.findall(r"\s#" + field + ":", line)) > 1:
                    errors.append(f"{path.name}:{number}: duplicate {field} field")
    if errors:
        raise SystemExit("\n".join(errors))
    print(f"Checked {count} campaign choices.")


if __name__ == "__main__":
    main()
