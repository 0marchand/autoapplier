---
name: plan-stage
description: Plan work with GitHub tracking issues, one per stage from a spec's Build order
  and one for process (#22). Use to set up a stage's tracking issue, to pull the next
  issue ("pull next issue"), or to add work found partway.
---

# Plan a stage

A stage is planned in one tracking issue: an ordered checklist, worked top to bottom.
Its lines start as plain text and become issues only when they're next.

Process work (CLAUDE.md, the skills, the workflow) has its own tracking issue, #22,
worked the same way. Its next line is proposed first when pulling the next issue.

## Rules
- The checklist is the order. Issue numbers are IDs, not the order.
- No dependency links, labels or placeholder issues.
- Closing an issue ticks its line automatically; don't tick lines by hand.
- Don't copy the split into the spec. The Build order stays at step level and links
  to the tracking issue.
- Create nothing on GitHub until the user approves it.

## Set up a tracking issue
1. Read the spec's Build order and the closed issues, so done work isn't planned again.
   If there's no Build order, stop and say so: the spec isn't finished.
2. Split the remaining steps into issues. Each one is a vertical slice with one testable
   behaviour, and fits in one PR and one session. Move a piece to the first issue whose
   behaviour needs it, even if the Build order lists it earlier.
3. Check each issue against INVEST. For any that's too big, name the pattern that splits
   it: happy path first, workflow steps, simple rule first, or a spike.
4. Mark each line's spec gaps.
5. Show the split. Once it's approved, create the tracking issue: a link to the Build
   order, how to work the list, then the checklist grouped by step, as plain-text lines
   with the gaps in italics.
6. Draft the first issue, as in "Pull the next issue".

## Pull the next issue
Triggered by "pull next issue".
1. Find #22's first open line, then the current stage's first open line.
2. Propose the process line first. If the user passes on it, propose the stage line.
3. A line that's already an issue is proposed as is. For a plain-text line, ask about
   its gaps until none of them block it, then draft the body:
   - Context: why, with links to the spec section and the tracking issue.
   - Scope.
   - Out of scope.
   - Done when: behaviours, one test each. Say which ones are checked by hand.
   - Spec changes: what the PR changes in the spec, or "None".

   Show it. If approved, create it and replace its line with a link.
4. Work the chosen issue to the end, merged or closed, before the next pull.

## Work found partway
Add it as a new line where it belongs. It waits for a pull: the issue in progress is
finished first.
