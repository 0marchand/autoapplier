# Claude's GitHub account

Claude's sessions in this repo act as `0marchand-bot`, a machine account owned by
0marchand. GitHub's terms allow one free machine account next to a personal account;
its owner is responsible for what it does. Your own terminal stays on your account.

Do this once per machine.

## 1. Token
Once, on GitHub, as the bot: Settings → Developer settings → Personal access tokens →
Tokens (classic). Scopes:
- `repo`: push, pull requests, issues.
- `read:org`: `gh auth login` refuses a token without it.
- `workflow`: pushes that touch `.github/workflows/` are rejected without it.
- `project`: planning lives in a GitHub project (`docs/github-project.md`).

Classic, not fine-grained: a fine-grained token can't write to a repository owned by
another user, where its account is only a collaborator, or reach a project owned by a
user. The accepted gap: a classic
token can also write to any public repository.

## 2. A gh config for the bot only
Copy the token, then log the bot in to its own `gh` config folder. Your own `gh`
config is not touched. The token goes to the system keyring, not to the folder; on a
machine without a keyring, `gh` warns and stores it in the folder's `hosts.yml` in plain text.

```sh
# Linux: reads the token from the clipboard (xclip), so it never shows on screen.
xclip -o -selection clipboard | GH_CONFIG_DIR=~/.config/gh-bot gh auth login --with-token
```

```powershell
# Windows PowerShell
$env:GH_CONFIG_DIR = "$env:APPDATA\gh-bot"; Get-Clipboard | gh auth login --with-token; Remove-Item Env:GH_CONFIG_DIR
```

Check with `GH_CONFIG_DIR=<folder> gh api user --jq .login`: it prints `0marchand-bot`.

Never run `gh auth logout` for the bot: it deletes the token from the keyring.

## 3. Claude Code settings
`.claude/settings.local.json` (git-ignored) gives Claude's sessions, and only them,
these environment variables:

```json
{
  "env": {
    "GH_CONFIG_DIR": "<the folder from step 2>",
    "GIT_AUTHOR_NAME": "0marchand-bot",
    "GIT_AUTHOR_EMAIL": "370096989+0marchand-bot@users.noreply.github.com",
    "GIT_COMMITTER_NAME": "0marchand-bot",
    "GIT_COMMITTER_EMAIL": "370096989+0marchand-bot@users.noreply.github.com",
    "GIT_CONFIG_COUNT": "3",
    "GIT_CONFIG_KEY_0": "url.https://github.com/.insteadOf",
    "GIT_CONFIG_VALUE_0": "git@github.com:",
    "GIT_CONFIG_KEY_1": "credential.https://github.com.helper",
    "GIT_CONFIG_VALUE_1": "",
    "GIT_CONFIG_KEY_2": "credential.https://github.com.helper",
    "GIT_CONFIG_VALUE_2": "!gh auth git-credential"
  }
}
```

- `GH_CONFIG_DIR`: `gh` acts as the bot.
- `GIT_AUTHOR_*`, `GIT_COMMITTER_*`: commits are the bot's. The email is its GitHub
  noreply address (370096989 is its user id).
- `GIT_CONFIG_*`: git config for Claude's processes only. Push over HTTPS instead of
  your SSH key, drop the other credential helpers (the empty value), and get the
  bot's token from `gh`.

Start a new session, then check: `gh api user --jq .login` prints `0marchand-bot`.

## 4. Repository
- The bot is a collaborator on the repo, and has the Write role on project 1.
- The `main` ruleset (Primary) requires 1 approval, so a bot's PR merges only once
  0marchand approves it. It also dismisses stale approvals and requires resolved
  conversations.

## Token expiry
The token was created on 16 December 2026 with a 90-day expiry. To renew it, create
a new one (step 1) and repeat step 2.
