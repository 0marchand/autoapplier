---
name: plan-stage
description: Plan work with GitHub tracking issues, one per stage from a spec's Build order
  and one for process (#22). Use to set up a stage's tracking issue, to draft the next
  issue, or to add work found partway.
---

# Plan a stage

A stage is planned in one tracking issue: an ordered checklist, worked top to bottom.
Its lines start as plain text and become issues only when they're next.

Process work (CLAUDE.md, the skills, the workflow) has its own tracking issue, #22,
worked the same way. Its items go before a stage's next line.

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
6. Draft the first issue, as below.

## Draft the next issue
1. Take the first plain-text line in #22; if it has none, the stage's first plain-text
   line. Ask about its gaps until none of them block it.
2. Draft the body:
   - Context: why, with links to the spec section and the tracking issue.
   - Scope.
   - Out of scope.
   - Done when: behaviours, one test each. Say which ones are checked by hand.
   - Spec changes: what the PR changes in the spec, or "None".
3. Show it. Once it's approved, create it and replace its line with a link.

## Work found partway
Add it as a new line where it belongs. It becomes an issue when its turn comes.
