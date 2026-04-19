#!/usr/bin/env bash
set -euo pipefail

BASE_URL="${1:-http://localhost:8080}"
RESPONSE_FILE="$(mktemp)"
trap 'rm -f "$RESPONSE_FILE"' EXIT

curl --fail --silent --show-error \
  "${BASE_URL}/api/v1/users?pageNumber=1&pageSize=10" \
  > "$RESPONSE_FILE"

python3 - "$RESPONSE_FILE" <<'PY'
import json
import pathlib
import sys

payload = json.loads(pathlib.Path(sys.argv[1]).read_text())
required = ["pageNumber", "pageSize", "totalCount", "users"]
missing = [key for key in required if key not in payload]
if missing:
    raise SystemExit(f"Missing fields: {', '.join(missing)}")

print(json.dumps({key: payload[key] for key in required}, indent=2))
PY
