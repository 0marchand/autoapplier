---
name: next
description: Begin the next task. Lists the open process items and the stage's next step,
  recommends one, and agrees on the task and its first step. Use at the start of a session,
  or when the user asks what's next or for the next task.
---

# Next task

Starts in a fresh session, when the user asks for the next task. Ends when a task is
chosen, together with its first step. The work on the task is outside this skill.

## Gather the choices
Read them from GitHub, not from memory:
- Every open item in #22, the process tracker. They have no order.
- The current stage's next open step, in the tracking issue the spec's Build order links
  to. Steps are ordered, so only the first open one is a choice.

For each, note whether it's fleshed out: an issue with a full body, or a plain line.

## Recommend
Show the choices and recommend the one that makes most sense next, with the reason in a
line or two. The user may pick another.

## Agree on the first step
The choice comes with its first step:
- A plain line: flesh it out (plan-stage, "Flesh out an item").
- A fleshed-out issue: read it, and say whether it holds or what could be better.
- Ready: start building.

## Then
Stay on the chosen task until it's done. Change course only when the user explicitly
asks; then decide together.
