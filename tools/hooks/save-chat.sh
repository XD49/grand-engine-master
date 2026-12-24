# Backs up the chat before it is compacted. Keeps ONE copy per chat: the newest.
# (Until 24 Dec 2026 it kept every copy; 1,323 copies of 95 chats filled drive C: with 293 GB.)
f=$(cat | tr -d '\n' | sed -n 's/.*"transcript_path" *: *"\([^"]*\)".*/\1/p' | sed 's/\\/\//g')
d="D:/Game Dev/Dopamine Factory/chat-log"
mkdir -p "$d"
b=$(basename "$f")
[ -n "$b" ] && [ -f "$f" ] || exit 0
new="$d/$(date +%Y%m%d-%H%M)-$b"
# Copy first; remove the older copies of this chat only when the new copy is whole.
if cp "$f" "$new" && [ "$(wc -c < "$f")" -le "$(wc -c < "$new")" ]; then
  for old in "$d"/[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]-[0-9][0-9][0-9][0-9]-"$b"; do
    [ "$old" != "$new" ] && [ -f "$old" ] && rm -f "$old"
  done
fi
exit 0
