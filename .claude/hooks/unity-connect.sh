#!/usr/bin/env bash
# SessionStart: ensure Unity CLI + Pipeline package, report connected Editors to Claude.
cd "$CLAUDE_PROJECT_DIR" || exit 0
if ! command -v unity >/dev/null 2>&1; then
  echo "Unity CLI not found. Install it, then run: unity pipeline install --project-path ."
  exit 0
fi
grep -q '"com.unity.pipeline"' Packages/manifest.json || unity pipeline install --project-path . --non-interactive --no-banner --quiet >/dev/null 2>&1
echo "Unity CLI $(unity --version 2>/dev/null) is available. Use it (unity status / unity cmd / unity recompile / unity test) to drive the Editor."
echo "Connected Editors:"
unity status --no-banner --non-interactive 2>&1 | head -10
