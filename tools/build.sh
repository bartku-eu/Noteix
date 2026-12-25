#!/usr/bin/env bash
set -uo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CONFIGURATION="${1:-Release}"
PHASE="${2:-RC}"
BUILD_ID="$(python3 "$ROOT/tools/allocate_build_id.py" --phase "$PHASE")" || exit $?

LOG_DIR="/tmp/opencode/noteix-build-logs"
mkdir -p "$LOG_DIR"
LOG="$LOG_DIR/build-$BUILD_ID.log"
PUBLISH_LOG="$LOG_DIR/publish-$BUILD_ID.log"
MANIFEST="$LOG_DIR/build-$BUILD_ID.json"
ARTIFACTS="$ROOT/artifacts"
STAGE="/tmp/opencode/noteix-build-$BUILD_ID"
FINAL="$ARTIFACTS/build-$BUILD_ID"

rm -rf "$STAGE"
set +e
dotnet build "$ROOT/Noteix.slnx" -c "$CONFIGURATION" \
  "/p:BuildId=$BUILD_ID" "/p:Phase=$PHASE" 2>&1 | tee "$LOG"
RESULT="${PIPESTATUS[0]}"
set -e

PUBLISH_RESULT=1
if [ "$RESULT" -eq 0 ]; then
  set +e
  dotnet publish "$ROOT/src/Noteix.Desktop/Noteix.Desktop.csproj" \
    -c "$CONFIGURATION" -r win-x64 --self-contained false \
    -p:PublishTrimmed=false -p:DebugType=None -p:DebugSymbols=false \
    "/p:BuildId=$BUILD_ID" "/p:Phase=$PHASE" -o "$STAGE" 2>&1 | tee "$PUBLISH_LOG"
  PUBLISH_RESULT="${PIPESTATUS[0]}"
  set -e
  if [ "$PUBLISH_RESULT" -eq 0 ] && [ -f "$STAGE/Noteix.Desktop.exe" ]; then
    mkdir -p "$ARTIFACTS"
    rm -rf "$FINAL"
    mv "$STAGE" "$FINAL"
    python3 "$ROOT/tools/rotate_artifacts.py" --root "$ROOT" --keep 3 || \
      echo "Warning: could not rotate artifacts/ (see above)" >&2
  else
    PUBLISH_RESULT=1
    rm -rf "$STAGE"
  fi
else
  rm -rf "$STAGE"
fi

python3 - "$MANIFEST" "$BUILD_ID" "$PHASE" "$CONFIGURATION" "$RESULT" "$PUBLISH_RESULT" "$LOG" "$PUBLISH_LOG" <<'PY'
import datetime
import json
import pathlib
import sys

manifest_path, build_id, phase, configuration, result, publish_result, log, publish_log = sys.argv[1:]
ok = int(result) == 0 and int(publish_result) == 0
manifest = {
    "buildId": build_id,
    "phase": phase,
    "configuration": configuration,
    "runtime": "win-x64",
    "selfContained": False,
    "targetFramework": "net10.0",
    "result": "succeeded" if ok else "failed",
    "exitCode": int(result),
    "publishExitCode": int(publish_result),
    "buildLog": log,
    "publishLog": publish_log if pathlib.Path(publish_log).exists() else None,
    "completedAtUtc": datetime.datetime.now(datetime.timezone.utc).isoformat(),
}
with open(manifest_path, "w", encoding="utf-8") as handle:
    json.dump(manifest, handle, indent=2)
    handle.write("\n")
PY

if [ "$RESULT" -eq 0 ] && [ "$PUBLISH_RESULT" -eq 0 ]; then
  echo "Build complete: $FINAL"
  echo "Build ID: $BUILD_ID ($PHASE, $CONFIGURATION); log: $LOG; manifest: $MANIFEST"
  exit 0
fi
echo "Build failed: $BUILD_ID; log: $LOG; manifest: $MANIFEST" >&2
exit 1
