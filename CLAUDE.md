AD Manager (ActiveDirectory.Portal): web AD users/groups; ASP.NET Core `src/backend`, React+Vite `src/frontend/ad-manager-ui`, IIS/Windows.
Test: `dotnet test src/backend/ADManager.sln`; UI (in its folder): `npm ci`, `npm run build`; Sentry reader offline: `bash tools/test-sentry-read.sh`.
Sentry (org `sr-l6`, project `ad-manager`, https://de.sentry.io): read only via `tools/sentry-read.sh` (`project`, `issues`, `events`, `event <id>`, `pii-check <id>`); script sends only HTTP GET; hosted Sentry MCP not used (per-user OAuth login).
`SENTRY_AUTH_TOKEN` env, from RT kit (`cloud_secrets`): reads only; never print, echo, commit.
Sentry events may hold directory personal data (names, DNs, e-mails, IPs): run `pii-check`, report only verdict + paths; never paste such values into RT, chat, commits, logs.
`tools/testdata/` fixtures: synthetic, keep so.
No admin/ops MCP console, no ops tools: changes go through code and `deploy/`.
Overview, commands -> `README.md`; Sentry -> README "Reading Sentry as AI (read-only)"; IIS deploy -> `docs/deployment/iis-deployment-runbook.md`
