---
name: template-apply
description: Apply the template this repo derives from. First run sets up the repo, filling placeholders and versions; later runs compare the repo with the latest template (build props, workflows, cake script, editorconfig, gitattributes, skills) and pull what the user picks, without overwriting local decisions. Use when asked to set up, initialize or bootstrap a repo from the template, fill template placeholders, or sync, update or merge from the template. Not for installing agent tools (use tools-sync).
---

[template-apply]|template `https://github.com/newbitlabs/template-dotnet.git`, branch `main`; nothing is tracked in the repo: every run compares the repo as it is (ours) with the latest template (theirs)
|mode:init when `RepositoryName` in `Directory.Build.props` is empty (a repo just created from the template), otherwise update; a step marked (init) runs only in init

[rules]
|touch:only template files (step 4), plus in init the files of steps 2 and 9; a file only in this repo is not a template file
|ask:before writing; never guess names, descriptions, licenses or the year
|versions:never from memory: query a live source (step 8) and show the user what was found
|local differences:never overwrite one without the user's decision
|markers:never leave conflict markers in a file the user did not choose to resolve that way
|git:don't commit; work on the current branch's working tree; in update suggest a branch such as `chore/template-apply`
|binaries:don't invent binary files (icons, logos)

[steps]
|1.preconditions:inside a git repo; determine the mode
|2.values (init):ask the user, offering the defaults in brackets, then fill `Directory.Build.props` (values only; keep structure and comments): `RepositoryName`, `RepositoryDescription`, `RepositoryTags`, `Year`, plus `Authors`, `OrganizationUrl`, `RepositoryLicense` if changed
|  name:[current folder name]
|  description, tags:semicolon separated
|  authors, organization URL:[current values in `Directory.Build.props`]
|  license expression:[current value]
|  copyright year:[current year]
|3.fetch:clone the template to a temp dir outside the repo, adding no remote to the user's repo: `git clone --filter=blob:none --no-checkout https://github.com/newbitlabs/template-dotnet.git <tmp>`, then THEIRS sha for the report `git -C <tmp> rev-parse origin/main`
|  clean:`git status --porcelain` shows no changes to the files of step 4; otherwise ask the user to commit or stash
|4.template files:
|  current:`git -C <tmp> ls-tree -r --name-only <THEIRS>`
|  removed:paths deleted anywhere in the template's history and not current: `git -C <tmp> log --format= --name-only --diff-filter=D <THEIRS>`, minus the current list; only those that exist here matter
|5.classify:ours id `git hash-object --path=<file> -- <file>` (normalizes line endings: CRLF copies compare correctly); theirs id `git -C <tmp> rev-parse --verify -q <THEIRS>:<file>`
|  ours id equals theirs:nothing
|  current, missing here:ask: add it, or skip (missing may be a local opt-out)
|  current, different here:review (step 6)
|  removed upstream, present here:ask: delete, or keep (it may be local now)
|6.review:diff ours against theirs, normalized: `git hash-object -w --path=<file> -- <file>` for ours, `git -C <tmp> show <THEIRS>:<file> | git hash-object -w --stdin` for theirs, then `git diff <ours id> <theirs id>`; write the result with the file's existing line endings
|  placeholder or version only:theirs has an empty value where ours has one (`RepositoryName`, `Version=""`, `global.json` versions, an empty `uses:` ref): keep ours; step 8 resolves empty values, Renovate owns versions
|  anything else:show the hunk; the user picks per file: take theirs, keep ours, or pick hunks; unanswered: keep ours, list as unresolved
|7.legacy tracking:`.agents/template.json` exists: an older template tracked a base commit there; offer to delete it
|8.empty versions (both modes):every `Version=""` in `Directory.Packages.props` files, empty `sdk.version` and `msbuild-sdks.*` in `global.json`
|  NuGet package, MSBuild SDK:`GET https://api.nuget.org/v3-flatcontainer/<lowercase-id>/index.json`, the highest version without a `-` suffix
|  .NET SDK:default the highest stable from `dotnet --list-sdks`; also show the latest stable from `https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json` (`latest-sdk` of the newest supported channel); ask which to pin; the pinned SDK must be installed locally
|  GitHub action:every `uses: <owner>/<repo>[/<path>]@` empty in the template's `.github/workflows/*`, re-resolved every run, also when ours pins a ref; `git ls-remote --tags https://github.com/<owner>/<repo>`: the highest `vX.Y.Z` tag without a `-` suffix, written `@<commit sha> # <tag>` (the `^{}` line's sha for an annotated tag); no such tag: `@<sha>` of `git ls-remote <url> HEAD`
|  confirm:show a table (item, version, source) and get confirmation before writing
|9.referenced files (init):NewBitLabs.Sdk packs `README.md` and `Icon.png` from the repo root when they exist
|  README.md missing:create a stub with the repository name as title and the description
|  Icon.png missing:tell the user packages have no icon until one is added; never fabricate it
|  LICENSE:offer one matching the license and year; skip if declined
|10.workflows:if this run created or changed `.github/workflows/*` (always in init), list what they need from the user without setting it: secrets (such as `NUGET_USER`, `RENOVATE_TOKEN`), a nuget.org trusted publishing policy for `publish.yaml`, and any `uses:` pointing at another organization's repo or action
|11.verify:run `dotnet cake.cs --target=build` and report the result; never hide failures
|12.clean up:remove the temp dir; report the THEIRS sha, the values chosen (init), the versions written, and files in lists: added, updated, deleted, kept (ours), skipped (missing or removed upstream), unresolved; say so if this run changed `.agents/skills/template-apply`; suggest `git add` and a commit, without running them unasked
|13.agent tools:in init, or if this run changed `.agents/plugins.json` or `.agents/mcp.json`, offer to run `.agents/skills/tools-sync/SKILL.md`; skip if declined
