# Commands
- Build: dotnet build
- Test: dotnet test
- Browser for the helper tests, once per machine after a build:
  `powershell -File tests/AutoApplier.Server.Tests/bin/Debug/net11.0/playwright.ps1 install chromium`

# Git workflow
- One issue per task. Branch from main, named `<issue-number>-<short-slug>`.
- Never commit directly to main.
- Commit messages: imperative mood, reference the issue (#3).
- Each issue has a "Spec changes" section (or "None"); its PR updates
  `docs/spec.md` to match and adds a row to its Change log: what changed and why.
- The spec is a strong guide, not a contract. When the work shows a better design,
  propose it with the reason; if approved, the PR changes the spec to match, and the
  issue's Spec changes section too. Never keep a weaker design because the spec says so.
- Open PRs with `gh pr create`; the body includes `Closes #<issue>` and the test command's result.

# Planning
- Start each task with `/next`.
- Work is tracked in GitHub issues: one tracker per stage (ordered steps) and #22 for
  process (no order). The plan-stage skill sets them up, fleshes out items and adds new ones.

# Review
- I review PRs in VS Code (GitHub Pull Requests extension) with single line comments,
  and tell you in chat when new ones are up.
- Read them with `gh api repos/<owner>/<repo>/pulls/<n>/comments` and reply in each thread.
- You work as `0marchand-bot` (setup: `docs/bot-account.md`); merging needs my approval.
- Each reply either explains (a concept new to me: no code change) or fixes (unclear
  code or a bug: change the code, add a test for a behaviour, name the commit).
- A fix you can't finish right away gets a reply at once ("fixing; blocked on X"),
  then another with the commit.
- I resolve threads; you don't.

# Gotchas
- The MCP server talks over stdout. Nothing in the server may write to
  standard output; log to stderr or a file.
- The Claude desktop app runs a published copy of the server, never `bin`, so builds
  don't collide with it. A manual check is: quit the app, run
  `scripts/publish-desktop.ps1`, restart the app.

# Working with me
- I read every line. Keep diffs small and limited to the issue.
- Stay within the issue: no abstractions, config or files it doesn't need.
  If you think something is missing, say so in one line and carry on without it.
- Choose tools on their merits. When the best option is a package, recommend it
  over writing the code by hand; then ask before adding it, naming the package,
  what it replaces and why. Asking is an approval step, not a cost.
- When you choose between approaches, or use a .NET idiom, say which and
  why in one or two lines.
- Done means: each behaviour in the issue's "Done when" has a test, and
  `dotnet test` passes. Show me the command and its output.
- I prefer following best practices. If, for any reason, we stray from a best practice, surface it clearly.