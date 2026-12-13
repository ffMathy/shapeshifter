#!/usr/bin/env bash
# Plays a timed key sequence in one go, for what has to happen faster than one action a turn:
# "ctrl down, v down, wait 100, ctrl up, v up". Steps are separated by commas; "wait N" waits N ms
# (at most 5000); "<key> down", "<key> up" and "<key> tap" press keys as xdotool names them (ctrl, shift, v, Return).
set -euo pipefail
seq="${1:?give the steps, such as: ctrl down, v down, wait 100, ctrl up, v up}"
IFS=',' read -ra steps <<<"$seq"
done=()
held=()
# A key left down would stay down after the sequence, unknown to the desktop, and swallow what comes later: let go of
# every key pressed down and not let go, on the way out, even after a bad step.
release() { local k; for k in "${held[@]}"; do if [[ -n "$k" ]]; then xdotool keyup "$k"; fi; done; return 0; }
trap release EXIT
for raw in "${steps[@]}"; do
  s="$(echo "$raw" | xargs)"
  [[ -z "$s" ]] && continue
  read -r a b <<<"$s"
  if [[ "$a" == wait ]]; then
    ms="${b:-100}"; [[ "$ms" =~ ^[0-9]+$ ]] || { echo "\"$s\": wait takes milliseconds, such as wait 100"; exit 1; }
    (( ms > 5000 )) && ms=5000
    sleep "$(awk "BEGIN{print $ms/1000}")"
  else
    case "$b" in
      down) xdotool keydown "$a"; held+=("$a") ;;
      up) xdotool keyup "$a"; for i in "${!held[@]}"; do [[ "${held[$i]}" == "$a" ]] && held[$i]=""; done ;;
      tap|"") xdotool key "$a" ;;
      *) echo "\"$s\": a step is \"<key> down\", \"<key> up\", \"<key> tap\" or \"wait <ms>\""; exit 1 ;;
    esac
  fi
  done+=("$s")
done
echo "played: $(IFS=,; echo "${done[*]}" | sed 's/,/, /g')"
