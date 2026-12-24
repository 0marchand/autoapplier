# Commands
- Build: dotnet build
- Test: dotnet test
- Browser for the helper tests, once per machine after a build:
  `powershell -File tests/AutoApplier.Server.Tests/bin/Debug/net11.0/playwright.ps1 install chromium`

# Git workflow
- One story per PR. Branch from main, named after the story's issue number:
  `<n>-<short-slug>`. The PR body has a line `Closes #<n>`. A required CI check rejects
  a PR without both.
- Never commit directly to main.
- Commit messages: imperative mood, reference the story (#61).
- Each story has a "Spec changes" section (or "None"); its PR updates
  `docs/spec.md` to match.
- The spec is a strong guide, not a contract. When the work shows a better design,
  propose it with the reason; if approved, the PR changes the spec to match, and the
  story's Spec changes section too. Never keep a weaker design because the spec says so.
- Before proposing a different design or package, read `docs/decisions.md`. It explains
  why past choices were made; it isn't instructions. If it disagrees with the spec, the
  spec wins.
- When you add a decision, read the whole file and mark each row it makes outdated, at the
  start of the row: `**Replaced <date> by <new decision>.**` Never delete or rewrite the
  old row.
- Before opening a PR that changes code, once tests pass: check that each "Done when" has
  a test that a plausible bug would fail, and that nothing is outside Scope. Then run
  `/code-review medium` once. Fix real problems, rerun the tests, and list what was
  found, fixed and rejected in the PR body.
- Open PRs with `gh pr create`; the body includes the test command's result.
- The project moves a story to In Progress when its PR opens, and to Done when its PR
  merges. Don't move it by hand.

# Planning
- Start each story with `/next`.
- Planning lives in GitHub issues and project 1 of 0marchand (setup:
  `docs/github-project.md`). A stage is a milestone, a build step an epic, and a story one
  PR; order is the position in the project. Process stories have the type Process and no
  order.
- The plan-work skill sets up stages, adds raw notes to stories, fleshes them out and
  adds new ones. Issues up to #37 and `AA-<n>` keys (Jira) are history.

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
- I read every line. Keep diffs small and limited to the story.
- Stay within the story: no abstractions, config or files it doesn't need.
  If you think something is missing, say so in one line and carry on without it.
- Choose tools on their merits. When the best option is a package, recommend it
  over writing the code by hand; then ask before adding it, naming the package,
  what it replaces and why. Asking is an approval step, not a cost.
- When you choose between approaches, or use a .NET idiom, say which and
  why in one or two lines.
- Done means: each behaviour in the story's "Done when" has a test, and
  `dotnet test` passes. Show me the command and its output.
- I prefer following best practices. If, for any reason, we stray from a best practice, surface it clearly.