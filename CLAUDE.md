# Commands
- Build: dotnet build
- Test: dotnet test

# Git workflow
- One issue per task. Branch from main, named `<issue-number>-<short-slug>`.
- Never commit directly to main.
- Commit messages: imperative mood, reference the issue (#3).
- Each issue has a "Spec changes" section (or "None"); its PR updates
  `docs/spec.md` to match and adds a row to its Change log: what changed and why.
- Open PRs with `gh pr create`; the body includes `Closes #<issue>` and the test command's result.

# Planning
- Work is planned per stage in a tracking issue. Use the plan-stage skill to set one
  up, to draft its next issue, and to add work found partway.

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
- Don't add what the issue doesn't ask for: no extra packages, abstractions,
  config or files. If you think something is missing, say so in one line
  and carry on without it.
- Ask before adding a NuGet package.
- When you choose between approaches, or use a .NET idiom, say which and
  why in one or two lines.
- Done means: each behaviour in the issue's "Done when" has a test, and
  `dotnet test` passes. Show me the command and its output.
- I prefer following best practices. If, for any reason, we stray from a best practice, surface it clearly.