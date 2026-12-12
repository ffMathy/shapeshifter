#!/usr/bin/env bash
# The desktop tool "Copy text and point at the notification": the text editor copies the text, and the pointer moves
# onto the Copied notification as soon as it shows, as a hand reaching for it does. It says whether the notification
# was still there 0.5 s later. The notification shows for about 1.5 s, too short to find it on the screen first.
set -uo pipefail
# Out of the notification's way first: one that appears under the pointer goes away at once.
xdotool mousemove 0 0
before=$(xdotool search --onlyvisible --name '^Shapeshifter$' 2>/dev/null | sort)
scripts/ail/target.sh copy-text "$1" >/dev/null || { echo "the text editor did not copy" >&2; exit 1; }
for _ in $(seq 40); do
  now=$(xdotool search --onlyvisible --name '^Shapeshifter$' 2>/dev/null | sort)
  new=$(comm -13 <(echo "$before") <(echo "$now") | head -1)
  [ -n "$new" ] && break
  sleep 0.05
done
[ -n "${new:-}" ] || { echo "copied; no notification showed within 2 s"; exit 0; }
# xwininfo, not xdotool: xdotool's position was off. The window can show before it has its size and place, 30 pixels
# off under load, so it is read until two reads 0.1 s apart agree.
centre() { xwininfo -id "$new" 2>/dev/null | awk '/Absolute upper-left X/{x=$4} /Absolute upper-left Y/{y=$4} /Width:/{w=$2} /Height:/{h=$2} END{print x + int(w / 2), y + int(h / 2)}'; }
prev=$(centre)
for _ in $(seq 10); do sleep 0.1; now=$(centre); [ "$now" = "$prev" ] && break; prev=$now; done
read -r x y <<<"$now"
xdotool mousemove --sync "$x" "$y"
echo "copied; a notification showed at the bottom centre, and the pointer is on it (screen pixel $x,$y)"
sleep 0.5
if xdotool search --onlyvisible --name '^Shapeshifter$' 2>/dev/null | grep -qx "$new"; then echo "0.5 s later the notification is still there"; else echo "0.5 s later the notification is gone"; fi
