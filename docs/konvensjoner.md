# Konvensjoner

## Språk
- Koden (navn, kommentarer i kode, commit-meldinger) skrives på engelsk. Forklarende kommentarer som er ment for læring, kan være på norsk.
- Alt brukeren ser i grensesnittet, er på norsk.

## Navn i C#
- `PascalCase` for klasser, metoder, egenskaper og offentlige felt: `TaskItem`, `CreateTask`.
- `camelCase` for lokale variabler og parametere: `taskId`.
- `_camelCase` for private felt: `_repository`.
- Grensesnitt starter med `I`: `ITaskRepository`.
- Én offentlig type per fil, og filnavnet er likt typenavnet.

## Prosjekter
- `Notis.Shared`: DTO-er og valideringsregler. Ingen avhengigheter til server eller nettleser.
- `Notis.Server`: API, innlogging og database. Endepunktene ligger under `/api`.
- `Notis.Client`: Blazor-komponenter. Snakker bare med serveren gjennom `/api`.

## Tid
- En frist som bare er en dato, er `DateOnly`. En frist med klokkeslett er `DateTimeOffset` i UTC.
- Alt vises i `Europe/Oslo`. Bruk aldri `DateTime.Now` i logikk. Hent tiden fra `TimeProvider`, så den kan styres i tester.

## API
- `401` når brukeren ikke er innlogget, `404` når ressursen ikke finnes eller ikke er brukerens, `412` når ETag ikke stemmer, `400` med feilbeskrivelse ved ugyldige data.
- Klienten lager ID-er (UUIDv7). Opprettelse med en ID som allerede finnes, gir samme resultat på nytt.

## Tester
- xUnit. Testene ligger i `tests/Notis.Tests`, i en mappe som speiler prosjektet de tester.
- Navn: `Hva_situasjon_forventet`, for eksempel `Create_with_empty_title_returns_400`.
- Hvert suksesskriterium i `docs/oversikt.md` skal ha minst én test.

## Git
- Grener: `<type>/kort-beskrivelse`, med de samme typene som i commit-meldingene, for eksempel `feat/quick-add` eller `docs/conventional-commits`.
- Én endring per pull request. CI må være grønn før sammenslåing.
- Vi bruker bare squash, så **tittelen på pull requesten blir commit-meldingen på `main`**. Tittelen må derfor følge reglene under.
- GitHub foreslår grennavnet som tittel (for eksempel `feat/task repository`). Rett tittelen når du lager pull requesten, og sjekk den en gang til før «Squash and merge».

### Commit-meldinger: Conventional Commits
Vi følger [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/).

```
<type>(valgfritt område): <beskrivelse>

docs: mark phase 2 setup steps as done
feat(api): add endpoint for creating tasks
fix(calendar): keep date-only deadlines on the right day
```

- Beskrivelsen er på engelsk, i imperativ, med liten forbokstav og uten punktum. Den skal passe i «If applied, this commit will ___». Hold den under ca. 50 tegn.
- Områder vi bruker: `client`, `server`, `shared`, `api`, `auth`, `ai`, `calendar`, `db`. Området kan utelates.
- En endring som bryter noe som fantes, markeres med `!` etter typen (`feat(api)!: ...`) og forklares med `BREAKING CHANGE:` nederst i meldingen.

| Type | Brukes når |
|---|---|
| `feat` | ny funksjon for brukeren |
| `fix` | feilretting |
| `docs` | bare dokumentasjon |
| `test` | nye eller endrede tester, uten endret oppførsel |
| `refactor` | koden endres uten at oppførselen endres |
| `ci` | GitHub Actions og bygg i skyen |
| `chore` | vedlikehold, for eksempel pakkeoppdateringer |

Første commit i repoet (`Set up solution skeleton, CI and project docs`) ble skrevet før denne regelen og følger den ikke. PR #9 (`feat/task repository`) fikk grennavnet som tittel ved en feil.

## Logging
- `ILogger` med strukturerte felt. Logg ID-er, statuskoder og varighet.
- Aldri oppgavetekst, tokens eller e-post.
