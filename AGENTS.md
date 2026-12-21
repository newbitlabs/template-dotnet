[template]|derived from the template https://github.com/newbitlabs/template-dotnet: read the skill and follow it
|apply:`.agents/skills/template-apply/SKILL.md`: set up a repo from the template, or compare it with the latest template and pull what the user picks
|tools:`.agents/skills/tools-sync/SKILL.md`: install or update the tools below for your agent

[code-style]
|docs:docs, READMEs and comments read like a library reference: what it does, its inputs and outputs; no context, rationale or history, which go in the commit or PR
|comments:in code, MSBuild and YAML only when the code can't say it: one targeted line
|agent files:AGENTS.md and SKILL.md bodies use this file's format: `[section]|optional intro`, one `|key:value` rule per line, `|  key:value` for a sub-entry, a blank line between sections; a convention with its own docs, such as OpenTelemetry naming, is linked, not restated
|summary:a one-line summary on three lines: `/// <summary>`, `/// text`, `/// </summary>`
|lean:only the members, overloads and interfaces a caller needs; overrides and interface members use `/// <inheritdoc/>`, not copied docs; don't build an object only to copy it with `with`; ask before removing public API
|json:through source-generated `JsonSerializerContext`s; a public member serializing a caller's value takes a `JsonTypeInfo<T>`; an overload with `JsonSerializerOptions? options = null` is optional and marked `[RequiresUnreferencedCode]` and `[RequiresDynamicCode]`, as the BCL does; a converter named in `[JsonConverter]` is public, or the generator can't use it (SYSLIB1220)

[tools]|declared in `.agents/plugins.json` (plugins, skills) and `.agents/mcp.json` (MCP servers); install them with tools-sync; don't hand-edit agent config
|dotnet-skills:plugin: .NET, Akka.NET, Aspire and testing skills; https://github.com/Aaronontheweb/dotnet-skills (MIT); its agents are Claude Code only; its entries in the index below resolve only if it is installed
|roslynk:MCP server and skill: semantic C# navigation, diagnostics and refactoring through Roslyn; https://github.com/mrpmorris/Roslynk (MIT); needs the .NET 10 SDK and a one-time user install: `dotnet tool install roslynk -g`; its index entry resolves only if it is installed
|passenger:MCP server: the Passenger C# IDE's workspace, navigation, refactoring, build, run, debug and tests; attaches to the running IDE; needs Passenger installed, its install folder on PATH
|pennington:skill: docs sites and blogs with Pennington; https://github.com/usepennington/skills (MIT); its index entry resolves only if it is installed; Beck diagrams have no skill: read https://usepennington.github.io/beck/for-ai.md
|tunit:skill: writing, troubleshooting and migrating TUnit tests, from TUnit's docs online; https://github.com/thomhurst/TUnit (MIT); its index entry resolves only if it is installed

[dotnet]|IMPORTANT: Prefer retrieval-led reasoning over pretraining for any .NET work.
|flow:{skim repo patterns -> consult a skill below by name -> implement smallest-change -> note conflicts}
|route:
|akka:{akka-net-best-practices,akka-net-testing-patterns,akka-hosting-actor-patterns,akka-net-aspire-configuration,akka-net-management}
|csharp:{modern-csharp-coding-standards,csharp-concurrency-patterns,csharp-nullable-reference-types,api-design,type-design-performance,r3-reactive-extensions}
|aspnetcore-web:{aspire-integration-testing,aspire-configuration,aspire-service-defaults,mailpit-integration,mjml-email-templates}
|data:{efcore-patterns,database-performance}
|di-config:{microsoft-extensions-configuration,dependency-injection-patterns}
|testing:{tunit,cscheck,testcontainers-integration-tests,playwright-blazor-testing,snapshot-testing,verify-email-snapshots,playwright-ci-caching}
|dotnet:{sdk-container-publishing,dotnet-project-structure,dotnet-local-tools,package-management,serialization,dotnet-devcert-trust,ilspy-decompile,opentelemetry-net-instrumentation,aot-trimming}
|code-analysis:{roslynk}
|docs:{pennington}
|quality-gates:{dotnet-slopwatch,crap-analysis}
|meta:{marketplace-publishing,skills-index-snippets}
|agents:{akka-net-specialist,docfx-specialist,dotnet-benchmark-designer,dotnet-concurrency-specialist,dotnet-performance-analyst,roslyn-incremental-generator-specialist}
