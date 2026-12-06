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
- Grener: `feat/kort-beskrivelse`, `fix/...`, `docs/...`, `chore/...`.
- Commit-meldinger i imperativ på engelsk: `Add health endpoint`.
- Én endring per pull request. CI må være grønn før sammenslåing.

## Logging
- `ILogger` med strukturerte felt. Logg ID-er, statuskoder og varighet.
- Aldri oppgavetekst, tokens eller e-post.
