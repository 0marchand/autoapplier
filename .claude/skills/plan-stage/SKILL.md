---
name: plan-stage
description: Plan work with GitHub tracking issues, one per stage from a spec's Build order
  and one for process (#22). Use to set up a stage's tracking issue, to flesh out an item,
  or to add work found partway. To choose the next task, use /next.
---

# Plan a stage

A stage is planned in one tracking issue: an ordered checklist, worked top to bottom.
Process work (CLAUDE.md, the skills, the workflow) has its own tracking issue, #22: a
list with no order.

An item is a plain line until it's fleshed out; then it becomes an issue, and its line a
link. Any item, process or stage step, can be fleshed out at any time.

## Rules
- In a stage, the checklist is the order. Issue numbers are IDs, not the order.
- No dependency links, labels or placeholder issues: an issue exists only once it's
  fleshed out.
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
6. Flesh out the first step, as below.

## Flesh out an item
1. Ask about its gaps until none of them block it.
2. Draft the body:
   - Context: why, with links to the spec section and the tracking issue.
   - Scope.
   - Out of scope.
   - Done when: behaviours, one test each. Say which ones are checked by hand.
   - Spec changes: what the PR changes in the spec, or "None".
3. Show it. If approved, create it and replace its line with a link.

## Work found partway
Add it as a new line: in a stage, at its place in the order; in #22, anywhere. If the
conversation holds context worth keeping, flesh it out now, so the context lands in Git
rather than in memory. Either way it waits: the task in progress is finished first.
