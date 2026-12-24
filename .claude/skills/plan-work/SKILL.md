---
name: plan-work
description: Plan work on GitHub, with a milestone per stage, an epic per build step, a story
  per PR, and process stories. Use to set up a stage, to add raw notes to a story, to flesh one
  out, or to add work found partway. To choose the next story, use /next.
---

# Plan work

Planning lives in GitHub issues and project 1 of 0marchand (setup:
`docs/github-project.md`).
- A stage is a milestone, such as "Stage 1: ingest".
- Each step in the spec's Build order is an issue of type Epic, not in the milestone.
- A story is one PR. A stage story is an issue of type Story, a sub-issue of its step's
  epic, in its stage's milestone. A spike is a story whose title starts with "Spike:".
- Process stories (CLAUDE.md, the skills, the workflow) are issues of type Process, with
  no epic, milestone or order.

A story exists from the start, as a title. Its description grows at any time: raw
notes, then fleshed out.

## Rules
- In a stage, the position in the project is the order. Issue numbers aren't.
- No dependency links or labels, and no sub-issues under a story.
- Don't move a status: a story moves to In Progress when its PR opens and to Done when its
  PR merges, and an epic closes with its last story.
- Don't copy the split into the spec. The Build order stays at step level and links to
  the stage's milestone.
- Create or change no issue, milestone or project item until the user approves it.
- The repo is public, and so is every issue: nothing private goes in one.

## Commands
Create a milestone, an epic, a stage story and a process story:
```
gh api repos/0marchand/autoapplier/milestones -f title='<stage>'
gh issue create --type Epic --title '<step>' --body-file <file>
gh issue create --type Story --parent <epic number> --milestone '<stage>' --title '<story>' --body-file <file>
gh issue create --type Process --title '<story>' --body-file <file>
```

Then add each one to the project. It prints the item's id, which a move needs:
```
gh project item-add 1 --owner 0marchand --url <issue URL> --format json --jq .id
```

Change a description:
```
gh issue edit <number> --body-file <file>
```

List a stage's open stories in order, with their item ids. Without `--limit`, the list
stops at 30 items:
```
gh project item-list 1 --owner 0marchand --limit 200 --format json --query 'is:open type:Story milestone:"<stage>"' --jq '.items[] | "\(.id) #\(.content.number) \(.title)"'
```

Move a story after another one. To move it to the top, leave out `-f a=`:
```
gh api graphql -f query='mutation($p:ID!,$i:ID!,$a:ID){updateProjectV2ItemPosition(input:{projectId:$p,itemId:$i,afterId:$a}){clientMutationId}}' -f p=PVT_kwHOBsYffc4Bw0iB -f i=<item id> -f a=<id of the item to follow>
```

## Set up a stage
1. Read the spec's Build order and the done work (the closed issues and the merged PRs),
   so done work isn't planned again. If there's no Build order, stop and say so: the spec
   isn't finished.
2. Split the remaining steps into stories. Each one is a vertical slice with one testable
   behaviour, and fits in one PR and one session. Move a piece to the first story whose
   behaviour needs it, even if the Build order lists it earlier.
3. Check each story against INVEST. For any that's too big, name the pattern that splits
   it: happy path first, workflow steps, simple rule first, or a spike.
4. Mark each story's spec gaps.
5. Show the split. Once it's approved, create the stage's milestone, an epic per step, its
   description linking to that step in the Build order, and its stories, in order, with
   their gaps in the description. List them to check the order.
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
Add it as a new story: in a stage, at its place in the order; a process story, anywhere.
If the conversation holds context worth keeping, add it as notes or flesh the story out
now, so the context lands in the issue rather than in memory. Either way it waits: the
story in progress is finished first.
