# Decisions

The choices behind the [spec](spec.md). Each one was made on 29 or 30 November 2026 unless dated, with the reason it was made. A replaced decision stays, marked at the start of its row.

| Decision | Why |
| --- | --- |
| Claude in Chrome drives LinkedIn, not Selenium | Browsing already works; a WebDriver browser exposes automation flags |
| Store the job ID, not a URL | The output filter blocks URLs with query strings; `currentJobId` reopens any job |
| The agent relays text by reading chunks and retyping | LinkedIn blocks the direct path; Spike A came back byte-identical |
| No subagents in stage 1 | Each subagent cost about 70,000 tokens to start, measured |
| Restart, don't recover | Runs are cheap; recovery adds complexity for little value |
| The agent owns the loop, the server owns the state; no `next_job` | `next_job` only served restart-safety, which was dropped |
| No "next action" hints in server responses | Keeps the flow visible in SKILL.md, not spread across responses |
| The agent clicks; scripts don't | A script's click is marked untrusted, which a site can detect (inference) |
| Install the helper once per run | Clicking a card doesn't reload the page |
| Store chunks exactly as received | The model copies, it never transforms |
| Keep raw text raw; clean it in parsing | Raw fields are never modified after capture |
| No Apply clicks in stage 1 | Clicking Apply changes your LinkedIn job tracker |
| Read hostnames with `tabs_context_mcp` | The `javascript_tool` filter blocks them |
| The app launches the MCP server; one process | Simplest setup; you're at the computer during runs |
| Two stages, each its own session | The system splits there: unattended, then with you; stage 1's context never reaches stage 2 |
| One `closed` flag per job; `register_cards` skips any job already stored | One rule replaces the ledger, statuses and badge |
| No Applied badge | An unreliable marker |
| Approvals aren't stored | Stage 2 decides and applies in one session; a failure costs only a second decision |
| Stage 2 reads back job IDs and titles before applying | Catches a misread choice before applying to the wrong job |
| No run, card or event tables | Proof of concept: failures go in the chat summary; logging is added if needed |
| Nothing in the server writes to standard output | Standard output carries the MCP protocol |
| Parsing by a background polling worker | Stage 1's tool calls don't wait on the LLM API; an outage doesn't stall the browser run |
| **Replaced 17 Dec 2026 by `parsed` as JSON text.** One `postings` table, parsed fields in JSONB | One row per job; the parser's output shape can change without migrations |
| A failed parse isn't retried automatically | Repeated failing calls would drain API credits |
| Prompt injection: accepted risk | A personal proof of concept; the model has its own defences; mitigation adds weight |
| **Replaced 17 Dec 2026 by SQLite.** (15 Dec 2026) PostgreSQL arrives with `register_cards`, not the server skeleton | `get_setup` doesn't need it; one new moving part per issue |
| (15 Dec 2026) The MCP server uses the official C# SDK, `ModelContextProtocol` | It runs on the generic host, and tool descriptions come from attributes |
| (15 Dec 2026) No helper version | Each run opens its own tab and installs the helper fresh; one server process serves one copy; the length and hash check catches altered text. Accepted gap: a stale helper that slices differently goes unnoticed |
| **Replaced 15 Dec 2026 by the start URL constant.** (15 Dec 2026) The start URL lives in `appsettings.json` | The search is configured, not coded |
| (15 Dec 2026) `helper.js` is an embedded resource | No file path at runtime; the helper ships with the server |
| **Replaced 15 Dec 2026 by the start URL constant.** (15 Dec 2026) The server's content root is its own folder (`AppContext.BaseDirectory`), untested | The app that launches the server picks the working directory, and `appsettings.json` must still be found. One line, so no test: a deliberate exception |
| **Replaced 22 Dec 2026 by each story listing its spec changes, with no Change log.** (15 Dec 2026) Each issue carries its design doc changes, logged in the Change log | Keeps this document in step with the code |
| (15 Dec 2026) The start URL is a constant in the code; this replaces the `appsettings.json` and content root rows | One value, run from source: a settings file added problems and no value. Revisit with a second setting or a second machine |
| (17 Dec 2026) SQLite replaces PostgreSQL | One user, one machine, one table: a file needs no database server, install, password or CI service |
| (17 Dec 2026) Dapper on `Microsoft.Data.Sqlite` | The SQL stays visible, and rows map onto records without hand-written reading code |
| (17 Dec 2026) The schema grows in numbered steps recorded in `PRAGMA user_version`, not a migration package | SQLite's own tool for this; a package would add a journal table for what is one integer |
| (17 Dec 2026) `parsed` is JSON text; this replaces the JSONB row | A `STRICT` SQLite table has no JSON type; SQLite's JSON functions read text |
| (17 Dec 2026) The database path follows the server's folder, not a fixed app-data path | Only the published copy can reach real data; the tests and `dotnet run` get a throwaway file. Strays from the usual fixed path, deliberately |
| (17 Dec 2026) The helper is tested with Playwright for .NET in xUnit, not jsdom, happy-dom or npm Playwright | Real `innerText` in Chrome's engine, which jsdom lacks; one language, one test command, no npm |
| (17 Dec 2026) Our own xUnit assembly fixture launches Chromium, not `Microsoft.Playwright.Xunit.v3` | That package isn't tested on our xUnit version or runner, and every test needs a custom context anyway. Revisit if Microsoft supports Microsoft.Testing.Platform, or we need other browsers |
| (17 Dec 2026) Snapshots are served at the start URL, with every other request aborted and page scripts off | Nothing reaches the network, LinkedIn's code doesn't run, and the helper still sees the real URL |
| (17 Dec 2026) Stylesheets are saved beside snapshots, not an MHTML capture and not a helper that selects elements | The only way tested that matches the live text and keeps the real URL: MHTML loads only from `file://`. LinkedIn's class names are hashed per build, so selecting by them would make the live helper more fragile. Fallback if stylesheets stop being enough: test the helper's text parsing on captured text alone |
| (17 Dec 2026) Snapshots are committed as captured, without hygiene; this replaces the Fixture hygiene rule | Your name in a public repo is acceptable to you, and a scrub step adds weight. Session values in the HTML are useless without the cookie, which never appears in the page's HTML |
| **Replaced 24 Dec 2026 by planning on GitHub.** (17 Dec 2026) Planning in Jira, not GitHub issues | Epics and stories fit how items are fleshed out, partly or fully, and Jira reads better as work experience. The closed GitHub issues stay as history |
| **Replaced 24 Dec 2026 by planning on GitHub.** (17 Dec 2026) Claude acts in Jira as an Atlassian service account, through Atlassian's MCP server | As on GitHub through its bot: a sanctioned bot account, free, using no license. Setup in `docs/jira-account.md` |
| **Replaced 24 Dec 2026 by GitHub's workflows and Actions.** (17 Dec 2026) Status changes are Jira automation rules, plus a required CI check for the Jira key they depend on, not instructions to Claude | A rule runs every time; an instruction can be forgotten |
| **Replaced 24 Dec 2026 by planning on GitHub.** (21 Dec 2026) In Jira, a stage is a release, a build step an epic, and a story one PR; process stories have the component "Process", not an epic | An epic stays the size of a deliverable and closes; a release groups a stage that ships as one thing. An epic that never closes, for process work, is a known anti-pattern. All on the Free plan |
| **Replaced 24 Dec 2026 by planning on GitHub.** (21 Dec 2026) Planning words follow Jira: "story" replaces item, issue and task; "tracker" and "plain line" are retired. Stage, spike, gap and "fleshed out" stay | One word for one thing, and "task" is also a Jira work type. "Stage" names a part of the product, and Jira has no word for the others |
| (21 Dec 2026) A story exists from the start; its description grows from raw notes to fleshed out | Decisions and findings for far-off work land in Jira, not in a memory or a chat that can be lost |
| **Replaced 24 Dec 2026 by GitHub's workflows and Actions.** (21 Dec 2026) An epic closes by a Jira rule when its last story is done; you create releases and components and mark a release released, Claude asks when one is needed | Closing an epic is a fact, so a rule does it. The service account keeps least privilege: managing releases and components needs a broader scope and direct API calls, for a step that happens about once per stage |
| (22 Dec 2026) Each story lists its spec changes and its PR makes them; no Change log | Keeps the spec in step with the code; git, the PR and the story already hold what changed and why |
| (22 Dec 2026) All six header fields are required; a missing or blank one is an error naming it, not a null | We don't know yet that LinkedIn always shows them. A wrong assumption should fail loudly, so we can look into it then |
| (22 Dec 2026) Until stage 1 is complete, a schema step may drop and recreate `postings` | It holds nothing worth keeping yet, and SQLite can't add a required column without a default. Ask first once the real database holds postings |
| (24 Dec 2026) Planning on GitHub, in issues and a project, not Jira. A stage is a milestone, a build step an issue of type Epic, a stage story a sub-issue of type Story, a process story an issue of type Process; order is the position in the project | One source of truth: stories sit with the code, branches and PRs, with no second account, token or connector. An issue has only one type, so it's exactly one of the three; epics stay out of the milestone, so its progress counts only stories. "Story", "epic", "stage" and "spike" stay; "issue" means any of GitHub's items. Jira's closed stories stay there as history |
| (24 Dec 2026) Status changes are the project's built-in workflows, an Action that closes an epic with its last story, and a required CI check for the story link they depend on. Claude creates milestones, and closes one once you say the stage is done | A mechanism runs every time; an instruction can be forgotten. In Progress comes when the PR opens, not when the branch is pushed: an Action for that needs a second classic token stored as a secret, for a status that is late by one session |
| (30 Dec 2026) Linux only: Windows support is dropped | It's the only development machine now, and CI already runs on Linux. A second platform cost PowerShell, a second set of commands and a line-ending rule |
| (30 Dec 2026) The tests install their own Chromium, through `Microsoft.Playwright.Program.Main`, not a separate command or the installed Chrome | Nothing to remember after a Playwright update, and no PowerShell, which Playwright's own script needs. Strays from the usual separate install step, deliberately: the first run, and the first after an update, needs the network. The installed Chrome updates itself, so results could change without a code change |
