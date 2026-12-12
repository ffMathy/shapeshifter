#!/usr/bin/env bash
# The desktop tool "Copy, paste in the terminal and copy again": a person copying between two apps by hand. The text
# editor copies the first text, the terminal (XTerm, opened if needed) gets a quick Ctrl+V, and the editor then copies
# the second, all within a few seconds: one action of an agent can take longer than the 30 s the habit is counted in.
set -uo pipefail
term() { xdotool search --onlyvisible --name '^Terminal$' 2>/dev/null | head -1; }
if [ -z "$(term)" ]; then
  (xterm -T Terminal -xrm 'XTerm*allowTitleOps: false' -geometry 60x12+700+40 -e sh </dev/null >/dev/null 2>&1 &)
  for _ in $(seq 50); do [ -n "$(term)" ] && break; sleep 0.1; done
fi
t=$(term); [ -n "$t" ] || { echo "the terminal did not open" >&2; exit 1; }
scripts/ail/target.sh focus >/dev/null && scripts/ail/target.sh copy-text "$1" >/dev/null || { echo "the text editor did not copy" >&2; exit 1; }
sleep 0.5
xdotool windowactivate --sync "$t" && sleep 0.3 && xdotool key ctrl+v
sleep 0.8
scripts/ail/target.sh focus >/dev/null && scripts/ail/target.sh copy-text "$2" >/dev/null || { echo "the text editor did not copy the second text" >&2; exit 1; }
echo "the text editor copied \"$1\", a quick Ctrl+V pasted it in the terminal, and the text editor then copied \"$2\""
