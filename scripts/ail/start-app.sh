#!/usr/bin/env bash
# Starts Shapeshifter on one of the AIL desktop bridge's desktops (scripts/ail/desktop-bridge.ts), with an empty home in
# $AIL_STATE, and beside it the text editor of the end-to-end tests (tests/Shapeshifter.EndToEnd.TargetApp): another
# app to paste into and copy from, which takes the bridge's "Copy …" tools as commands on $AIL_STATE/target.in.
# The bridge sets DISPLAY, DBUS_SESSION_BUS_ADDRESS, AIL_STATE and AIL_OPENED, and builds both first (desktop.json).
set -euo pipefail
cd "$(dirname "$0")/../.."
export PATH="$HOME/.dotnet:$PATH" DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
state="${AIL_STATE:?}"
mkdir -p "$state/home" "$state/files"
# The text editor outlives a restart of Shapeshifter (the tool "Start Shapeshifter again"), in a session of its own: what it
# copied stays on the clipboard, as on a desktop where only Shapeshifter is restarted. The bridge stops it for a new session.
# A closed editor's process can linger as a zombie, which kill -0 still finds: it counts as gone.
running() { local s; s=$(ps -o stat= -p "$1" 2>/dev/null) && [[ -n "$s" && "$s" != Z* ]]; }
if ! { [[ -f "$state/target.pid" ]] && running "$(cat "$state/target.pid")"; }; then
  rm -f "$state/target.in" && mkfifo "$state/target.in"
  # Opened read and write, the pipe never reaches its end between two commands. Started from a subshell that ends at
  # once, so the editor is not Shapeshifter's child (exec below), which would leave it a zombie once closed.
  (setsid dotnet tests/Shapeshifter.EndToEnd.TargetApp/bin/Release/net11.0/Shapeshifter.EndToEnd.TargetApp.dll \
    <>"$state/target.in" >"$state/target.out" 2>"$state/target.log" &
  echo $! >"$state/target.pid")
fi
# The desktop tool "Start Shapeshifter again" writes the look, theme, language and store setting of the next start here.
export SHAPESHIFTER_LOOK=linux
[[ -f "$state/app.env" ]] && set -a && . "$state/app.env" && set +a
SHAPESHIFTER_HOME="$state/home" SHAPESHIFTER_NO_UPDATE=1 SHAPESHIFTER_NO_INSTALL=1 \
  exec dotnet src/Shapeshifter.Desktop/bin/Release/net11.0/Shapeshifter.dll --no-install >"$state/shapeshifter.log" 2>&1
