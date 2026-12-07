---
name: template-apply
description: Apply the template this repo derives from. First run sets up the repo, filling placeholders and versions; later runs compare the repo with the latest template (build props, workflows, cake script, editorconfig, gitattributes, skills) and pull what the user picks, without overwriting local decisions. Use when asked to set up, initialize or bootstrap a repo from the template, fill template placeholders, or sync, update or merge from the template. Not for installing agent tools (use tools-sync).
---

# Template apply

Template: `https://github.com/newbitlabs/template-dotnet.git`, branch `main`. Nothing is tracked in the repo: every run compares the repo as it is (ours) with the latest template (theirs).

Mode: **init** when `RepositoryName` in `Directory.Build.props` is empty (a repo just created from the template); otherwise **update**. Steps marked *init* run only in init mode.

## Rules

- Touch only template files (step 4), plus in init mode the files named in steps 2 and 9. Files that exist only in this repo are not template files.
- Ask before writing. Never guess names, descriptions, licenses or the year.
- Never take versions from memory. Query a live source (step 8) and show the user what was found.
- Never overwrite a local difference without the user's decision.
- Never leave conflict markers in a file the user did not choose to resolve that way.
- Do not commit. Work on the current branch's working tree; in update mode suggest a branch such as `chore/template-apply`.
- Do not invent binary files (icons, logos).

## Steps

1. **Preconditions.** Inside a git repo. Determine the mode.
2. *init* **Ask the user** (offer defaults in brackets), then fill `Directory.Build.props`: `RepositoryName`, `RepositoryDescription`, `RepositoryTags`, `Year`, plus `Authors`, `OrganizationUrl`, `RepositoryLicense` if changed. Edit values only; keep structure and comments.
   - Repository name [current folder name]
   - Description, tags (semicolon separated)
   - Authors, organization URL [current values in `Directory.Build.props`]
   - License expression [current value]
   - Copyright year [current year]
3. **Fetch the template to a temp dir outside the repo** (do not add a remote to the user's repo):
   ```
   git clone --filter=blob:none --no-checkout https://github.com/newbitlabs/template-dotnet.git <tmp>
   git -C <tmp> rev-parse origin/main        # THEIRS sha, for the report
   ```
   `git status --porcelain` must show no changes to the files of step 4; if it does, ask the user to commit or stash.
4. **List template files.**
   - Current: `git -C <tmp> ls-tree -r --name-only <THEIRS>`.
   - Removed: paths deleted anywhere in the template's history and not current: `git -C <tmp> log --format= --name-only --diff-filter=D <THEIRS>`, minus the current list. Only those that exist here matter.
5. **Classify each file.** Ours id: `git hash-object --path=<file> -- <file>` (applies line-ending normalization, so CRLF working copies compare correctly). Theirs id: `git -C <tmp> rev-parse --verify -q <THEIRS>:<file>`.

   | File | Action |
   |---|---|
   | ours id equals theirs | nothing |
   | current, missing here | **ask**: add it, or skip (missing may be a local opt-out) |
   | current, different here | **review** (step 6) |
   | removed upstream, present here | **ask**: delete, or keep (it may be local now) |

6. **Review.** Diff ours against theirs, normalized: `git hash-object -w --path=<file> -- <file>` for ours, `git -C <tmp> show <THEIRS>:<file> | git hash-object -w --stdin` for theirs, then `git diff <ours id> <theirs id>`. Per hunk:
   - Placeholder or version only: theirs has an empty value where ours has one (`RepositoryName`, `Version=""`, `global.json` versions, an empty `uses:` ref): keep ours. Step 8 resolves empty values; Renovate owns versions.
   - Anything else: show the hunk. The user picks per file: take theirs, keep ours, or pick hunks. Default if unanswered: keep ours and list it as unresolved.

   Write the result with the file's existing line endings.
7. **Legacy tracking.** If `.agents/template.json` exists, an older template tracked a base commit there: offer to delete it.
8. **Resolve empty versions** (both modes; the template keeps versions and action refs empty). Find every `Version=""` in `Directory.Packages.props` files and empty `sdk.version` / `msbuild-sdks.*` in `global.json`. For each:
   - NuGet package or MSBuild SDK: `GET https://api.nuget.org/v3-flatcontainer/<lowercase-id>/index.json`, take the highest version without a `-` suffix.
   - .NET SDK: highest stable from `dotnet --list-sdks` as the default; also show the latest stable from `https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json` (`latest-sdk` of the newest supported channel). Ask which to pin. The pinned SDK must be installed locally.
   - GitHub action: every `uses: <owner>/<repo>[/<path>]@` that is empty in the template's `.github/workflows/*`, also when ours already pins a ref: re-resolve on every run. `git ls-remote --tags https://github.com/<owner>/<repo>`: highest `vX.Y.Z` tag without a `-` suffix, written as `@<commit sha> # <tag>` (the `^{}` line's sha for annotated tags). No such tag: `@<sha>` of `git ls-remote <url> HEAD`.
   - Show a table (item, version, source) and get confirmation before writing.
9. *init* **Referenced files.** NewBitLabs.Sdk packs `README.md` and `Icon.png` from the repo root when they exist.
   - Missing `README.md`: create a stub with the repository name as title and the description.
   - Missing `Icon.png`: tell the user packages have no icon until one is added. Do not fabricate it.
   - Offer a `LICENSE` file matching the license and year. Skip if declined.
10. **Workflows.** If this run created or changed `.github/workflows/*` (always in init mode), list what they need from the user and do not set it: secrets (for example `NUGET_USER`, `RENOVATE_TOKEN`), a nuget.org trusted publishing policy for `publish.yaml`, and any `uses:` pointing at another organization's repo or action.
11. **Verify.** Run `dotnet cake.cs --target=build` and report the result. Do not hide failures.
12. **Clean up** the temp dir. Report: THEIRS sha, values chosen (init), versions written, and files in lists: added, updated, deleted, kept (ours), skipped (missing or removed upstream), unresolved. If this run changed `.agents/skills/template-apply`, say so. Suggest `git add` and a commit; do not run them without being asked.
13. **Agent tools.** In init mode, or if this run changed `.agents/plugins.json` or `.agents/mcp.json`, offer to run `.agents/skills/tools-sync/SKILL.md`. Skip if declined.
