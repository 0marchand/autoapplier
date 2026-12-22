---
name: plan-work
description: Plan work in Jira: a release per stage, an epic per build step, a story per PR,
  and process stories. Use to set up a stage, to add raw notes to a story, to flesh one
  out, or to add work found partway. To choose the next story, use /next.
---

# Plan work

Planning lives in Jira: site `0marchand.atlassian.net`, space `AA`.
- A stage is a release (fix version), such as "Stage 1: ingest".
- Each step in the spec's Build order is an epic, in its stage's release.
- A story is one PR. A stage story has its step's epic as parent and its stage's release
  as fix version. A spike is a story whose summary starts with "Spike:".
- Process stories (CLAUDE.md, the skills, the workflow) have the component "Process",
  and no epic, release or order.

A story exists from the start, as a summary. Its description grows at any time: raw
notes, then fleshed out.

## Rules
- In a stage, the backlog rank is the order. Keys are IDs, not the order.
- No dependency links, labels or sub-tasks.
- Don't move a status: Jira's rules move a story to In Progress when its branch is
  created and to Done when its PR merges, and an epic to Done when its last story is.
- Don't copy the split into the spec. The Build order stays at step level and links to
  the stage's release.
- Create or change nothing in Jira until the user approves it.

## The connector
Atlassian's MCP server, acting as the service account (`docs/jira-account.md`):
- Pass `cloudId: "0marchand.atlassian.net"` on every call: the server refuses a Jira
  call without it.
- `createJiraIssue` keeps `parent`, and fix versions passed in `fields`
  (`[{ "name": "Fix versions", "value": [{ "name": ... }] }]`). Components at create
  are untested: read the story back, and set any that are missing with `editJiraIssue`.
- Rank with `editJiraIssue`'s `rankBeforeIssue` or `rankAfterIssue`.

## The user's steps
The service account can't create releases or components: least privilege, by choice.
When one is needed, stop and ask the user, with the clicks:
- A release: Space settings → Versions → Create release, named "Stage <n>: <name>".
- A component: Space settings → Components → Create.

Marking a release released is the user's decision, when the stage's last story is done.
`/next` prompts it.

## Set up a stage
1. Read the spec's Build order and the done work (the stories, and the GitHub issues
   before them), so done work isn't planned again. If there's no Build order, stop and
   say so: the spec isn't finished.
2. Split the remaining steps into stories. Each one is a vertical slice with one testable
   behaviour, and fits in one PR and one session. Move a piece to the first story whose
   behaviour needs it, even if the Build order lists it earlier.
3. Check each story against INVEST. For any that's too big, name the pattern that splits
   it: happy path first, workflow steps, simple rule first, or a spike.
4. Mark each story's spec gaps.
5. Show the split. Once it's approved, ask the user to create the stage's release. Then
   create an epic per step, its description linking to that step in the Build order, and
   its stories, in rank order, with their gaps in the description.
6. Flesh out the first story, as below.

## Raw notes
A decision, finding or detail for a story that's far out is proposed as it comes; once
approved, it goes into the story's description under "Notes", so it's there to consider
when the story is fleshed out. Context that lives only in the user's head or in Claude's
is lost otherwise.

## Flesh out a story
1. Read its notes and gaps. Ask about the gaps until none of them block it.
2. Draft the description:
   - Context: why, with links to the spec section.
   - Scope.
   - Out of scope.
   - Done when: behaviours, one test each. Say which ones are checked by hand.
   - Spec changes: what the PR changes in the spec, or "None".

   Fold the notes in; keep any that still matter under "Notes".
3. Give a fresh subagent the draft (settled decisions and their reasons included), the
   spec, `docs/decisions.md`, the code and the stage's later stories. Ask only for
   problems that can really happen: wrong assumptions, missing cases, conflicts, too big
   for one PR. One round. Fix the clear ones and bring decisions to the user. Skip it for
   wording-only stories.
4. Show the draft with what was found, changed and rejected, in a few lines. If approved,
   write it into the story.

## Work found partway
Add it as a new story: in a stage, at its place in the rank; a process story, anywhere.
If the conversation holds context worth keeping, add it as notes or flesh the story out
now, so the context lands in Jira rather than in memory. Either way it waits: the story
in progress is finished first.
