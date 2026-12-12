"""Export one row per completed campaign from one or more balance JSONL files."""
import csv
import datetime
import json
import sys
from collections import Counter
from pathlib import Path


def campaigns(path):
    with path.open(encoding="utf-8-sig") as src:
        for line in src:
            row = json.loads(line)
            if row["type"] == "run":
                case = {k: row[k] for k in ("run", "seed", "focus", "route", "difficulty", "policy")}
                case["strategy"]=row.get("strategy","")
                state, actions = {}, Counter()
                first_empty = first_hunger = None
                off_schedule = 0
                continue
            if row["type"] in ("turn", "terminal-state"):
                for item in row["changes"]:
                    state[item["field"]] = item["value"] or "0"
                actions.update(a[1] for a in row["actions"])
                for _, kind, detail in row["actions"]:
                    if kind == "order" and detail == "rest":
                        actions["rest_orders"] += 1
                    if kind == "action":
                        actions["major_" + detail.split(" / ", 1)[0]] += 1
                for item in row["changes"]:
                    key = item["field"]
                    if key.startswith("iWbw37C") and key.endswith("_Done") and item["value"] == "1":
                        day_index = datetime.date.fromisoformat(row["date"]).toordinal() - 1
                        if day_index != int(state[key[:-4] + "Due"]):
                            off_schedule += 1
                if row["siege"]:
                    if first_hunger is None and int(state.get("iHungerDays", 0)) > 0:
                        first_hunger = row["siegeDay"]
                    day = row["siegeDay"]
                    if day in (0, 30) and row["type"] == "turn":
                        for key in ("iMoney", "iProvisions", "fPeopleRep"):
                            case[f"{key}_{day}"] = state.get(key, "0")
                    if first_empty is None and int(state.get("iProvisions", 0)) == 0:
                        first_empty = day
            if row["type"] == "end":
                case.update({k: row.get(k) for k in ("ending_id", "status", "won", "siege_days", "cause", "elapsed", "cpu_seconds", "peak_bytes")})
                case.update(row["final_stats"])
                case.update(first_hunger=first_hunger, off_schedule=off_schedule,
                            first_zero_whole_food=first_empty, convoys=state.get("iWbw37ConvoyCount", 0),
                            arrivals=sum(int(v) for k,v in state.items() if k.startswith("iWbw37C") and k.endswith("_Done")))
                for key in ("preparation", "choice", "order", "rest", "action", "assault", "engineering", "extreme-casualty-ratio"):
                    case[key] = actions[key]
                for key in ("rest_orders", "purchase", "tax", "ration", "delegation",
                            "major_repair", "major_research", "major_relief", "major_fleet"):
                    case[key] = actions[key]
                yield case


if __name__ == "__main__":
    rows = [r for filename in sys.argv[1:] for r in campaigns(Path(filename))]
    if not rows:
        sys.exit("Supply balance-runs.jsonl files containing completed cases.")
    sys.stdout.reconfigure(encoding="utf-8")
    writer = csv.DictWriter(sys.stdout, lineterminator="\n", fieldnames=list(dict.fromkeys(k for r in rows for k in r)))
    writer.writeheader()
    writer.writerows(rows)
