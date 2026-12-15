# Commands
- Build: dotnet build
- Test: dotnet test

# Git workflow
- One issue per task. Branch from main, named `<issue-number>-<short-slug>`.
- Never commit directly to main.
- Commit messages: imperative mood, reference the issue (#3).
- Each issue has a "Design doc changes" section (or "None"); its PR updates
  `docs/design.md` to match and adds a row to its Change log: what changed and why.
- Open PRs with `gh pr create`; the body includes `Closes #<issue>` and the test command's result.

# Planning
- Each stage has one tracking issue: an ordered checklist, worked top to
  bottom. Its lines start as plain text.
- A line becomes an issue only when it's next, with Context, Scope, Out of
  scope, Done when and Design doc changes; the line is then replaced with a link.
- New work found partway is a new line where it belongs. Issue numbers are
  IDs, not the order.
- No dependency links, labels or placeholder issues.

# Gotchas
- The MCP server talks over stdout. Nothing in the server may write to
  standard output; log to stderr or a file.

# Working with me
- I read every line. Keep diffs small and limited to the issue.
- Don't add what the issue doesn't ask for: no extra packages, abstractions,
  config or files. If you think something is missing, say so in one line
  and carry on without it.
- Ask before adding a NuGet package.
- When you choose between approaches, or use a .NET idiom, say which and
  why in one or two lines.
- Done means: each behaviour in the issue's "Done when" has a test, and
  `dotnet test` passes. Show me the command and its output.
- I prefer following best practices. If, for any reason, we stray from a best practice, surface it clearly.