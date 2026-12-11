#!/usr/bin/env bash
# The desktop tool "Copy text and point at the notification": the text editor copies the text, and the pointer moves
# onto the Copied notification as soon as it shows, as a hand reaching for it does. It says whether the notification
# was still there 0.5 s later. The notification shows for about 1.5 s, too short to find it on the screen first.
set -uo pipefail
before=$(xdotool search --onlyvisible --name '^Shapeshifter$' 2>/dev/null | sort)
scripts/ail/target.sh copy-text "$1" >/dev/null || { echo "the text editor did not copy" >&2; exit 1; }
for _ in $(seq 40); do
  now=$(xdotool search --onlyvisible --name '^Shapeshifter$' 2>/dev/null | sort)
  new=$(comm -13 <(echo "$before") <(echo "$now") | head -1)
  [ -n "$new" ] && break
  sleep 0.05
done
[ -n "${new:-}" ] || { echo "copied; no notification showed within 2 s"; exit 0; }
eval "$(xdotool getwindowgeometry --shell "$new")"
xdotool mousemove --sync $((X + WIDTH / 2)) $((Y + HEIGHT / 2))
echo "copied; the pointer is on the notification at $((X + WIDTH / 2)),$((Y + HEIGHT / 2))"
sleep 0.5
if xdotool search --onlyvisible --name '^Shapeshifter$' 2>/dev/null | grep -qx "$new"; then echo "0.5 s later the notification is still there"; else echo "0.5 s later the notification is gone"; fi
