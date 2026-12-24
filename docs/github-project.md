# Planning on GitHub

Planning lives in this repo's issues and in
[project 1 of 0marchand](https://github.com/users/0marchand/projects/1). Claude's sessions
read and write both as `0marchand-bot` (`docs/bot-account.md`).

| Planning | GitHub |
| --- | --- |
| Stage | Milestone. The earliest open one has the lowest number |
| Build step | Issue of type Epic, not in the milestone |
| Stage story | Issue of type Story: a sub-issue of its epic, in the milestone |
| Process story | Issue of type Process: no epic, milestone or order |
| Order | The item's position in the project |
| Status | The project's Status field: Backlog, In Progress, Done |

The types Epic, Story and Process are created in 0marchand's account settings, under
Planning.

## The project
- 0marchand owns it, and it's linked to this repo only. The bot has the Write role.
- The views are yours: Claude queries the project, not a view. But dragging an item in a
  view with no sort changes its position, and so the order of the stories.

## What moves a story
- **In Progress:** the project's "Pull request linked to issue" workflow, when a PR whose
  body has `Closes #<n>` opens.
- **Done:** merging that PR closes the issue, then the "Item closed" workflow sets Done.
- **An epic closes** with its last open story: `.github/workflows/close-epic.yml`.

"Item added to project" sets Backlog. "Auto-add sub-issues to project" is on too.

Reopening an issue doesn't reset its Status: it stays Done until set back.

## The Story link check
`.github/workflows/story-link.yml` fails a PR unless its branch is `<n>-<short-slug>` and a
line of its body starts with `Closes #<n>`, with the same number. The `main` ruleset
requires it. Editing the body reruns it.

## History
Planning was in Jira from 17 to 24 December 2026. An autolink turns `AA-<n>` into a link to
its story there.
