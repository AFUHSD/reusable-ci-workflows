# Security policy

## Reporting a vulnerability

Please report security issues **privately** through GitHub's private vulnerability reporting: open the
repository's **Security** tab and choose **Report a vulnerability**. Do not open a public issue, pull request or
discussion for a security problem.

Include what you found, how to reproduce it, and the impact you expect. We will acknowledge the report, keep you
updated while we investigate, and credit you in the fix unless you ask us not to.

## Scope

The two reusable workflows and their self-test. Typical issues: a way for pull-request content to reach a
command line unquoted, a step that could run on a self-hosted runner, a third-party action that is not pinned to
a commit, or a scan that passes when it should fail.

## If the security scan finds a real secret

Rotate it first, then remove it from history. Removing it alone is not a fix.
