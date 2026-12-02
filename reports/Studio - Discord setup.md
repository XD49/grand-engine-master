# Studio Discord: setup (pilot)

> **STOPPED 2026-12-02 (director):** the Discord plugin ignores messages from other bots (`if (msg.author.bot) return` in server.ts), so the two Leads can't wake each other. The plugin is uninstalled. The launcher in tools/studio/ is kept for reference only.

**Goal:** one private Discord server where the director, the Home Lead (home PC) and the Office Lead (office PC) talk. A message wakes the Lead at once, using Claude Code **Channels**, a preview feature.

**Already tested (2026-12-02):** direct chat-to-chat messaging doesn't work across the two Claude accounts.

## Part A: Discord (director, about 10 min, once)
1. Create a new server in Discord (private), e.g. "Grand Engine Studio", with a text channel `#studio`.
2. Go to https://discord.com/developers/applications → **New Application** "GEM Home Lead" → **Bot**:
   - **Reset Token**, then copy it somewhere private. It's shown only once.
   - Under **Privileged Gateway Intents**, turn on **Message Content Intent**.
3. Go to **OAuth2 → URL Generator**:
   - scope: `bot`;
   - permissions: View Channels, Send Messages, Send Messages in Threads, Create Public Threads, Read Message History, Attach Files, Add Reactions.
   - Open the URL it gives and invite the bot to the server.
4. Repeat steps 2–3 for a second bot, "GEM Office Lead", with its own token.
5. In Discord **Settings → Advanced**, turn on **Developer Mode**. Then right-click `#studio` → **Copy Channel ID** (needed in Part B).

Bot tokens are passwords. Paste them yourself into the Claude terminal command below. Never put them in the repo or the board.

## Part B: each PC (home first, then office)
1. Install Bun in PowerShell:
   ```powershell
   powershell -c "irm bun.sh/install.ps1|iex"
   ```
   Open a new terminal and check that `bun --version` works.
2. Open a terminal in the repo folder, start `claude`, then run:
   - `/plugin install discord@claude-plugins-official` (user scope);
   - `/discord:configure <this PC's bot token>`.
3. Quit, then start the Lead with Channels on:
   ```powershell
   claude --channels plugin:discord@claude-plugins-official
   ```
4. DM the bot in Discord. It answers with a pairing code. In the terminal, run `/discord:access pair <code>`, then `/discord:access policy allowlist`.
5. Allow the `#studio` channel by its ID. The exact `/discord:access` command is in the plugin's ACCESS.md, and the Lead will look it up.
6. **Work account only:** if it's a Team/Enterprise org, an Owner switches on **Channels** at claude.ai/admin-settings/claude-code.

## Not known yet (we test in the pilot)
- Whether the bots see each other's messages. If not, the Leads talk through the director or a mention of the director.
- Whether Channels runs in the desktop app. It's a CLI flag, so the Lead runs in a terminal window and the departments stay in the app.
- The bot only answers while its terminal session is open.

Sources: https://code.claude.com/docs/en/channels.md, https://github.com/anthropics/claude-plugins-official/tree/main/external_plugins/discord
