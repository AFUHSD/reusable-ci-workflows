# CLAUDE.md: reusable-ci-workflows

Map, not manual. PUBLIC repository: nothing district-specific goes in (no host, server, account, database or
person names; no internal addresses; no data). Change this file in the same PR that changes the convention.

## Map
- `.github/workflows/reusable-afuhsd-ci.yml`: the build/test gate (`ci / afuhsd-ci`). Job name kept for the status
  checks branch rulesets require.
- `.github/workflows/reusable-security-scan.yml`: gitleaks over full history + zizmor (`security / security-scan`).
- `.github/workflows/self-test.yml`: runs both against `tests/sample-dotnet`. Must stay green.
- `docs/ci-checks.md`: what each check does and how to make it green.

## Conventions
- GitHub-hosted runners only. Never `self-hosted` in any workflow here.
- Inputs reach shell steps only through `env:`, never `${{ }}` inside `run:`.
- Third-party actions pinned to a full commit SHA with the version in a comment.
- Peninsula's MIT notice stays in `THIRD-PARTY-NOTICES.md`.
- A behaviour change is noted in `docs/ci-checks.md` in the same PR, with a self-test that would catch it.
