# CI checks: what runs and how to satisfy it

A repository calls the library from `.github/workflows/ci.yml` (the example is in the README).

| Check (status context) | What it does | How to make it green |
|---|---|---|
| `ci / afuhsd-ci` | Finds the `.slnx`/`.sln` (or single `.csproj`), runs `dotnet build -c Release`, then `dotnet test`. Runs `pytest` when Python tests exist, and `ruff check` when ruff is configured | A real failing test is the point. If there are **no tests at all** it fails; add one real test (experiments may set `allow-no-tests`) |
| ↳ `dotnet-test-filter` input | Passes its value to `dotnet test --filter` on the auto path (e.g. `Category!=Live` to leave out tests that need a live database). The zero-test guard still runs, so a filter that leaves no tests fails with "dotnet test discovered zero tests" | Set it in the caller's `with:` block instead of writing a whole `test-command`. A custom `test-command` bypasses the zero-test guard entirely: it runs as given and a run that finds no tests stays green |
| ↳ SQL pin-database guards | Every tracked `.sql` needs `USE [Db]` and an **exact** `DB_NAME() <>` guard. It flags `LIKE` guards and `RAISERROR(... DB_NAME())`, which doesn't compile, so that guard never fires | Starts in `warn`. Pin the script, then set `sql-guards: fail`. Use `sql-guard-paths` to limit it to manual-run scripts |
| ↳ Applied migrations are immutable | On PRs, fails if a numbered `.sql` or EF migration that exists on the base branch is edited, renamed or deleted | Add a new migration. If history must change, add the commit trailer `Migration-History-Override: <reason>` and say why in the PR |
| `security / security-scan` | zizmor (high severity) on workflows; gitleaks over the **full history** | A gitleaks hit on old history means the secret is still in git. **Rotate first, then purge**; a purge alone isn't a fix. A genuine false positive that cannot be removed from history goes in `.gitleaksignore` by fingerprint, with a comment saying what it is and who approved it |

## Choices made (and why)

- **GitHub-hosted runners only.** Pull-request code never runs on an organization's own machines.
- **`@main` in the example.** Pin to a commit SHA if your organization requires it for workflows from outside it.
- **Warnings-as-errors and SQL guards start as opt-in / warn.** Each repository turns them on once it is clean,
  the way a branch ruleset moves from Evaluate to Active.
- **Dependency review is off by default.** On private repositories it needs GitHub code security licensing; turn
  it on with the `dependency-review` input where it is available.
