---
name: next
description: Begin the next story. Lists the open process stories and the stage's next story,
  recommends one, and agrees on the story and its first action. Use at the start of a
  session, or when the user asks what's next or for the next task.
---

# Next story

Starts in a fresh session, when the user asks what's next. Ends when a story is chosen,
together with its first action. The work on the story is outside this skill.

## Gather the choices
Read them from Jira, not from memory (the connector's quirks are in plan-work):
- Every open process story. They have no order:
  `project = AA AND component = Process AND statusCategory != Done`
- The stage's next story: the first open story by rank in the first unreleased release.
  Only that one is a choice:
  `project = AA AND fixVersion = earliestUnreleasedVersion(AA) AND type = Story AND statusCategory != Done ORDER BY Rank ASC`

For each, note whether it's fleshed out: its description has Context, Scope, Out of
scope, Done when and Spec changes. Anything less, raw notes included, isn't.

If the stage search finds nothing while a release is still unreleased, the stage is done.
Say so, and ask the user to release it: Space settings → Versions → the release → Release.
The next search then looks in the next stage.

## Recommend
Show the choices and recommend the one that makes most sense next, with the reason in a
line or two. The user may pick another.

## Agree on the first action
The choice comes with its first action:
- Not fleshed out: flesh it out (plan-work, "Flesh out a story"), starting from its notes.
- Fleshed out: read it, and say whether it holds or what could be better.
- Ready: start building.

## Then
Stay on the chosen story until it's done. Change course only when the user explicitly
asks; then decide together.
