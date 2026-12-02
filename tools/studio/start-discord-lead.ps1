# Starts a Lead in a terminal with the Discord channel on (this session only).
# The Discord plugin is disabled for all other Claude chats on this PC, so only this one logs in as the bot.
# The token lives in ~/.claude/channels/discord/.env and is written by /discord:configure in this session.
$env:Path = "$env:USERPROFILE\.local\bin;$env:USERPROFILE\.bun\bin;" + $env:Path
Set-Location (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
claude --settings "$PSScriptRoot\discord-lead.settings.json" --channels plugin:discord@claude-plugins-official
