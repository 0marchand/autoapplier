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
Read them from GitHub, not from memory:
- Every open process story. They have no order:
  ```
  gh issue list --type Process --limit 100 --json number,title,body
  ```
- The stage's next story: the first open story, by position, in the earliest open
  milestone. Only that one is a choice:
  ```
  gh api 'repos/0marchand/autoapplier/milestones?state=open&per_page=100' --jq 'min_by(.number) | {number, title}'
  gh project item-list 1 --owner 0marchand --limit 200 --format json --query 'is:open type:Story milestone:"<title>"' --jq '.items[0].content | {number, title, body}'
  ```

For each, note whether it's fleshed out: its description has Context, Scope, Out of
scope, Done when and Spec changes. Anything less, raw notes included, isn't.

If the milestone is open but has no open story, ask the user whether the stage is done. On
a yes, close it, then search again, in the next stage:
```
gh api -X PATCH repos/0marchand/autoapplier/milestones/<number> -f state=closed
```

If no milestone is open, the next stage isn't set up yet: say so (plan-work, "Set up a
stage").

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
