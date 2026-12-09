# reusable-ci-workflows

Two reusable GitHub Actions workflows for school-district repositories: a **build-and-test gate** for .NET and
Python, and a **security scan** (gitleaks over the full history, zizmor over the workflows). Published by the Agua
Fria Union High School District's Innovation office for any district that wants them. They run on GitHub-hosted
runners only, need no secrets, and contain no district configuration.

They are a port of Peninsula School District's reusable workflows (`psd401/.github`, MIT), adapted for .NET and
SQL Server shops. See [Credit](#credit).

## What the checks do

| Check | What it does |
|---|---|
| `ci / afuhsd-ci` | Finds the `.slnx`/`.sln` (or a single `.csproj`), builds in Release (optionally with warnings as errors) and runs `dotnet test`. Runs `pytest` when Python tests exist and `ruff check` when ruff is configured. **Fails a repository with no tests** (a repo may opt out with `allow-no-tests`). Checks manual-run SQL scripts are pinned to their database, and on a pull request fails when an already-merged numbered SQL script or EF migration is edited or deleted. |
| `security / security-scan` | zizmor (high severity) on the repository's workflows, and gitleaks over the **full git history**. A repository can ignore a specific finding by fingerprint in `.gitleaksignore`, with a comment saying why. |

The job names keep their original `afuhsd-` prefix on purpose: branch rulesets require those exact status names.
Details and how to satisfy each check: [`docs/ci-checks.md`](docs/ci-checks.md).

## Use it (first 10 minutes)

Add `.github/workflows/ci.yml` to your repository:

```yaml
name: CI

on:
  pull_request:
  push:
    branches: [main]
  workflow_dispatch:

permissions:
  contents: read

jobs:
  ci:
    uses: AFUHSD/reusable-ci-workflows/.github/workflows/reusable-afuhsd-ci.yml@main
    with:
      warnings-as-errors: true
  security:
    uses: AFUHSD/reusable-ci-workflows/.github/workflows/reusable-security-scan.yml@main
```

Open a pull request. Both checks appear on it. Then, in your branch ruleset, require `ci / afuhsd-ci` and
`security / security-scan`.

Pin to a commit SHA instead of `@main` if your organization requires it for workflows from outside the
organization.

### Inputs (CI workflow)

| Input | Default | Use |
|---|---|---|
| `os` | `ubuntu` | `windows` only when tests need Windows APIs |
| `working-directory` | `.` | A repository whose project is in a subfolder |
| `dotnet-version` | .NET 10 and 8 | SDKs to install, one per line |
| `python-version` | `3.11` | |
| `build-command`, `test-command`, `lint-command` | `auto` | Override detection. A custom `test-command` bypasses the zero-test guard |
| `dotnet-test-filter` | empty | Passed to `dotnet test --filter`, e.g. `Category!=Live` |
| `warnings-as-errors` | `false` | Turn on once the build is clean |
| `allow-no-tests` | `false` | For experiments only |
| `sql-guards` | `warn` | `fail` once every manual-run script is pinned |
| `sql-guard-paths`, `migration-paths` | see the workflow | Which scripts the SQL checks read |

One optional secret, `AFSERVER_READ_TOKEN`, lets the Python path install a private Python library over git; leave
it unset if you have none.

## This repository

- `.github/workflows/reusable-afuhsd-ci.yml`, `.github/workflows/reusable-security-scan.yml`: the library.
- `.github/workflows/self-test.yml`: runs both against `tests/sample-dotnet` on every pull request. A change to the
  library merges only with it green.
- `docs/ci-checks.md`: what each check does and how to make it green.

Report security issues privately: see [SECURITY.md](SECURITY.md).

## Credit

Ported from [Peninsula School District](https://github.com/psd401)'s reusable workflows (`psd401/.github`), MIT
licensed; their notice is in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Thank you.

## License

MIT. See [LICENSE](LICENSE).
