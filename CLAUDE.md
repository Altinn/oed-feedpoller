# CLAUDE.md

Guidance for Claude Code (claude.ai/code) in this repository.

## What this is

An Azure Functions app (.NET isolated worker, `src/oed-feedpoller`) whose only function is `DaProxy`. Despite the name, it no longer polls anything: oed-events polls the DA and Freg feeds itself, and the `FeedPoller`/`FregFeedPoller` timers were removed in Altinn/oed#1874.

`DaProxy` is an HTTP-triggered catch-all GET route (`{*any}`, function-level auth). The first path segment is the target host. It must match `OedSettings:DaProxyHostEndpointMatch`, which allows only the two DA feed hosts, anchored at both ends with escaped dots (`^(api\.domstol\.no|hendelsesliste\.test\.domstol\.no)$`, set in dd-infrastructure); an unanchored or unescaped pattern lets look-alike hosts through. The request is forwarded over `https` without the `code` query parameter, using the `DaHttpClient` Maskinporten client:
- the scopes are the `domstol:` ones from `MaskinportenSettings:Scope`;
- the audience is `MaskinportenSettings:DaResource`;
- an incoming `Authorization` header is passed on as is, and the Maskinporten token is used only when the request has none.

## Who calls it

oed-events. Its `DaEventFeedBaseUrl` points at this app:
- tt02: `oed-test-feedpoller-func`, on to `hendelsesliste.test.domstol.no`;
- prod: `oed-feedpoller-func`, on to `api.domstol.no`.

oed-events authenticates with the `x-functions-key` header (`DaEventFeedAccessCode`). The proxy exists because DA's feed is IP-restricted; Altinn/oed#1880 and #1947 look at calling DA directly and removing it.

## Keep
- The Maskinporten client in Samarbeidsportalen, and its `altinn:dd:internalevents` scope. Nothing in this repo requests that scope any more. Still, the client is the only one that has it, and manual calls to oed-events `/process`, `cursor` and `setCursor` need it.
- `AzureWebJobsStorage`: the Functions host needs it.
- `secrets.json`.

## Build, test, deploy
- `dotnet build oed-feedpoller.slnx` builds in both Debug and Release; check both after changing `Program.cs`. Locked-mode restore: regenerate `packages.lock.json` after any package change (`dotnet restore --force-evaluate`). NuGet audit fails the restore on high and critical advisories (`Directory.Build.props`).
- There are no unit tests. `tests/oed-feedpoller.QaTests` holds SonarGate and DependencyGate. They are skipped unless `QATESTS=1`, and run nightly in `qa.yaml`.
- Pushing to `main` builds and deploys to test right away. Prod follows after approval in the `production` environment (`CI-CD-Feedpoller-function.yaml`).

## Source control
- Write the commit subject as a plain imperative sentence, with no Conventional Commits type (`fix:`, `chore(deps):`). Start it with the oed issue the commit belongs to, written `Altinn/oed#<number>`, when it is obvious which issue that is: `Altinn/oed#1956 Store declaration PDFs in blob storage`. A commit made by squashing a branch carries the same tag.
- The issue is obvious when the branch name carries the number (`feature/1962-nuget-updates` gives `Altinn/oed#1962`), or when the user, the conversation or the PR names it. In every other case, ask which issue the commit belongs to, or whether there is one, before committing: a branch without a number (`main`), more than one candidate issue, or an issue guessed from the topic of the change.
