---
name: tools-sync
description: Install or update the plugins, skills and MCP servers this repo declares in `.agents/plugins.json` and `.agents/mcp.json`, in the way your own agent supports. Use during repo setup, after template-apply changed those files, or when asked to install, update or check the repo's agent tools, plugins, skills or MCP servers.
---

[manifests]|neutral, not any agent's format
|plugins.json:`plugins[]` with `name`, `type`, `repo`, `ref`, `paths`, optional `install`/`update` (command lists keyed by agent), optional `requires` (`mcp:<name>`)
|  type plugin:a plugin from a marketplace: use `install[<your agent>]`
|  type skills:plain skill folders: copy `paths` from `repo` at `ref`
|mcp.json:`servers.<name>` with `command`, `args`, optional `install` and `update` (shell commands the user runs), and notes (`requires`, `docs`); stdio servers only

[rules]
|scope:configure only yourself; for any other agent, print the steps and stop
|plan first:show what will be installed and where; wait for confirmation; ask the scope for MCP servers: user/local (default: nothing committed, the repo stays agent-neutral) or a project file the user will commit
|existing entry:never overwrite one with the same name that differs from the manifest: show both and ask
|slash commands:`/plugin ...` can't be run by you: hand them to the user verbatim, or use your agent's non-interactive CLI equivalent if it has one
|git:don't commit; no secrets in any file
|sources:locations and commands below come from third-party sources and each tool's README, not agent vendors' docs; a command or path that fails or looks different in your version: check your agent's current docs or ask the user, never guess

[steps]
|1.agent:identify yours (Claude Code, Codex, Cursor, Gemini CLI, Copilot/VS Code, OpenCode, other); if unsure, ask
|2.manifests:read both and validate they parse; a missing file skips that part
|3.present:check what is already there with your agent's list command if it has one (such as `claude mcp list`, `codex plugin list`), else the config files below
|4.prerequisites:check each server's `requires` (".NET 10 SDK": `dotnet --list-sdks` shows a 10.x) and report missing ones, installing no SDK; then check the server's `command` is on `PATH` (`command -v` or `Get-Command`); if not and `install` is set, show the user the exact command to run and wait, never running it yourself
|5.plan:one line per item: install, already present, update, skipped (reason)
|6.plugins (type plugin):run or hand over `install[<your agent>]`; no entry for your agent: copy `paths` as in step 7 and say it is a plain skill copy, not a plugin
|7.skills (type skills, or plugin fallback):shallow-clone `repo` at `ref` into a temp dir outside the repo; copy each folder named by `paths` (`*`: every folder under it) into your agent's skills dir, the folder name equal to the `name` in its `SKILL.md`; skip folders that already match, ask on differences; prefer the user dir unless the user wants skills committed
|  Claude Code:project `.claude/skills/`, user `~/.claude/skills/`
|  Codex:project `.agents/skills/`, user `~/.agents/skills/`
|  Gemini CLI:project `.gemini/skills/` (also reads `.agents/skills/`), user `~/.gemini/skills/`
|  Cursor:project `.cursor/skills/` (also reads the Claude, Codex and `.agents` dirs), user `~/.cursor/skills/`
|  Copilot:project `.github/skills/`, user `~/.copilot/skills/`
|  OpenCode:project `.opencode/skills/`, user `~/.config/opencode/skills/`
|8.mcp servers:prefer your agent's own command (Claude Code: `claude mcp add <name> -- <command> <args...>`; check `codex mcp add` and `gemini mcp add` exist before using them), else write the server into its config file; keep `args` exactly as in the manifest (for Roslynk a missing `stdio` makes the client hang); register a server only after its `command` resolves on `PATH`
|  Claude Code:`.mcp.json`, `mcpServers.<name>: {command, args}`
|  Cursor:`.cursor/mcp.json`, `mcpServers.<name>: {command, args}`
|  VS Code / Copilot:`.vscode/mcp.json`, `servers.<name>: {command, args}`
|  Codex:`.codex/config.toml` (trusted projects), `[mcp_servers.<name>]` with `command`, `args`
|  Gemini CLI:`.gemini/settings.json`, `mcpServers.<name>: {command, args}`
|9.update (user asked to update):run `update[<your agent>]` for plugins; for copied skills re-clone and compare as in step 7; for MCP servers have the user run the server's `update` command, as in step 4
|10.verify:use the list command or re-read the config; say what needs a restart or a trust prompt in your agent; list installed, already present, handed to the user, skipped
