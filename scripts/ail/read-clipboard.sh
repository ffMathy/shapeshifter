#!/usr/bin/env bash
# The desktop tool "Read the clipboard": what a person could find out by pasting the clipboard somewhere. Its formats,
# its text, the size of a picture on it, and, for copied files, each file's path, size and (for text) its contents.
targets=$(xclip -selection clipboard -o -t TARGETS 2>/dev/null | tr '\n' ' ')
echo "Formats: ${targets:-none}"
if grep -qw "text/uri-list" <<<"$targets"; then
  while IFS= read -r uri; do
    uri=${uri%$'\r'}
    [[ $uri == file://* ]] || continue
    path=$(python3 -I -c 'import sys, urllib.parse; print(urllib.parse.unquote(urllib.parse.urlparse(sys.argv[1]).path))' "$uri")
    if [ -d "$path" ]; then echo "File: $path (a folder)"; continue; fi
    [ -e "$path" ] || { echo "File: $path (missing)"; continue; }
    size=$(stat -c %s "$path")
    echo "File: $path ($(basename "$path"), $size bytes)"
    case $(file -b --mime-type "$path") in
      text/*|application/json) echo "  Contents: $(head -c 400 "$path")" ;;
      image/*) echo "  Picture: $(identify -format '%wx%h %m' "$path[0]" 2>/dev/null)" ;;
      application/zip) echo "  Zip holding: $(unzip -Z1 "$path" 2>/dev/null | head -20 | tr '\n' ' ')" ;;
    esac
  done < <(xclip -selection clipboard -o -t text/uri-list 2>/dev/null; echo)
fi
for t in image/png image/jpeg image/bmp; do
  if grep -qw "$t" <<<"$targets"; then
    echo "Picture ($t): $(xclip -selection clipboard -o -t "$t" 2>/dev/null | identify -format '%wx%h' - 2>/dev/null)"
    break
  fi
done
if grep -qwE "UTF8_STRING|text/plain|STRING" <<<"$targets"; then
  echo "Text: $(xclip -selection clipboard -o 2>/dev/null | head -c 400)"
fi
if grep -qw "text/html" <<<"$targets"; then
  echo "HTML: $(xclip -selection clipboard -o -t text/html 2>/dev/null | head -c 600)"
fi
for t in $targets; do
  case $t in TARGETS|MULTIPLE|TIMESTAMP|SAVE_TARGETS|UTF8_STRING|UTF16_STRING|STRING|TEXT|COMPOUND_TEXT|text/plain*|text/html|text/uri-list|image/*) continue ;; esac
  echo "$t: $(xclip -selection clipboard -o -t "$t" 2>/dev/null | head -c 300 | od -An -c | tr -s ' ' | head -c 600)"
done
