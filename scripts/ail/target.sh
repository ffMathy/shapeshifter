#!/usr/bin/env bash
# Sends one command to the text editor beside Shapeshifter on a bridge desktop (scripts/ail/start-app.sh), with its
# arguments base64-encoded as it expects, and prints its answer. Usage: target.sh <command> [argument…]
set -euo pipefail
state="${AIL_STATE:?}"
# A closed editor reads nothing, and writing to its pipe would wait for ever.
s=$(ps -o stat= -p "$(cat "$state/target.pid" 2>/dev/null)" 2>/dev/null) && [[ -n "$s" && "$s" != Z* ]] \
  || { echo "the text editor is closed: start Shapeshifter again to open it" >&2; exit 1; }
line="$1"; shift
for a in "$@"; do line="$line $(printf '%s' "$a" | base64 -w0)"; done
before=$(wc -l <"$state/target.out")
printf '%s\n' "$line" >"$state/target.in"
for _ in $(seq 100); do
  [[ $(wc -l <"$state/target.out") -gt $before ]] && { tail -n 1 "$state/target.out"; exit 0; }
  sleep 0.1
done
echo "the text editor did not answer" >&2; exit 1
