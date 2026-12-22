# Claude's Jira account

Planning lives in Jira, at `0marchand.atlassian.net`, space `AA`. Claude's sessions
read and write it as an Atlassian **service account**: Atlassian's account type for
integrations. Up to 5 are free per organization, and they use no Jira license.

The site is on the Free plan: 150 automation steps a month, and no anonymous access.
Making the space public needs the Standard plan. Nobody can delete a work item: the
plan doesn't allow granting that permission. So test the rules on real stories, not
throwaway ones.

Steps 1, 2, 4 and 5 are done once; step 3 once per machine.

## 1. Service account and API token
In admin.atlassian.com → Directory → Service accounts: create one, and give it access
to Jira. Then create an API token for it:
- App: Jira.
- Scopes: the Jira `agent-interface` scopes for read, search and write, plus `read:me`
  and `read:account`.

The token is shown only once, and its scopes can't change: other scopes mean a new
token.

## 2. Allow API tokens for the MCP server
In admin.atlassian.com → Rovo → Rovo MCP server → Authentication: allow API token
authentication. The setting covers `/v2/mcp` too; the page doesn't say so, but the
token works there.

## 3. Connect Claude Code
Run this in the repo folder, in your own terminal, so the token never passes through
Claude:

```powershell
claude mcp add --transport http --scope local atlassian https://mcp.atlassian.com/v2/mcp --header "Authorization: Bearer <the token>"
```

- If `claude` isn't on the PATH, install the CLI with its native installer:
  `irm https://claude.ai/install.ps1 | iex`.
- `--scope local` stores the token in `~/.claude.json`, under this project only; never
  in the repo.
- PowerShell keeps the command, token included, in its history. Remove it:
  ```powershell
  $h = (Get-PSReadLineOption).HistorySavePath; (Get-Content $h) | Where-Object { $_ -notmatch 'Bearer' } | Set-Content $h
  ```

Start a new session, then check: Claude reads `AA-1`. Claude passes the site,
`0marchand.atlassian.net`, to each call: the server refuses a Jira call without it.
The tools that look up your sites work, but passing the site saves a call.

## 4. GitHub link and status rules
- The **GitHub for Atlassian** app (by Atlassian) is installed on 0marchand, for this
  repo only.
- Three rules in Space settings → Automation, run as Automation for Jira (a service
  account can't run rules). Each is its steps, in order.

**Branch created → In Progress**
1. Branch created.
2. Transition work item to In Progress.

**PR merged → Done**
1. Pull request merged.
2. Re-fetch work item data.
3. Create variable: `branchName` = `{{pullRequest.sourceBranch}}`.
4. Compare two values: `{{branchName.match("(AA-[0-9]+)-.*")}}` equals `{{issue.key}}`.
5. Transition work item to Done.

Why each piece:
- The trigger runs once for every work item whose key appears anywhere in the PR:
  branch, title, description, commits, and the parent epic. Without step 4, a PR closes
  every story it mentions.
- `{{pullRequest.sourceBranch}}` prints as the branch name but isn't text: text
  functions on it return nothing. Step 3 makes it text.
- `.match()` must match the whole text, hence the trailing `.*`.

**Epic transition to Done**
1. Work item transitioned to Done. Allow rule trigger is on: another rule moves the
   story.
2. If issue type equals Story.
3. For: Parent.
4. If children all match the JQL `statusCategory = Done`.
5. Transition work item to Done.

A rule changes only once it's published: "Changes not enabled" in the rules list
means an unpublished draft. Each rule's audit log shows its runs; a Log action adds
values to it while debugging.

## 5. Repository
- CI's **Jira key** check fails a PR whose branch doesn't start with `AA-<n>-`. The
  `main` ruleset requires it.
- An autolink turns `AA-<n>` into a link to `https://0marchand.atlassian.net/browse/AA-<n>`.

## Token expiry
The token was created on 21 December 2026 and expires on 21 December 2027. To renew
it, create a new one (step 1), run `claude mcp remove atlassian -s local`, then
repeat step 3. Once the new one works, revoke the old one, so only one exists.
