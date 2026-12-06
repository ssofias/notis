# Notis – arkitektur (fase 1)

## Oversikt

```
Nettleser / mobil (PWA, Blazor WebAssembly)
        │  sikker informasjonskapsel (HttpOnly, SameSite), samme domene
        ▼
ASP.NET Core-app i Azure Container Apps (Consumption, skalerer til null, maks 1 replika)
  ├─ leverer Blazor-filene
  ├─ /api/...  – eierskap sjekkes på hver forespørsel
  ├─ Google-innlogging (OIDC) og tillatelsesliste, demoinnlogging
  └─ KI-tolkning ──► Claude-API-et (Haiku 5.5) med tidsgrense, kvote og reserveløsning
        │
        ▼
Azure Cosmos DB (gratisnivå, én container partisjonert på /userId)

GitHub: PR → Actions (bygg, tester) → hovedgren → bygg bilde → GHCR → rull ut til Container Apps
```

## Prosjekter i løsningen
- `Notis.Client`: Blazor WebAssembly (grensesnittet).
- `Notis.Server`: ASP.NET Core (API, innlogging, leverer klienten).
- `Notis.Shared`: DTO-er og valideringsregler som klient og server deler.
- `Notis.Tests`: xUnit-tester.
- `Notis.Evals`: testsettet for KI-tolkningen (kommer senere).

## 1.1 Data og hvor de ligger
Alt lagres i én Cosmos-container med partisjonsnøkkel `/userId` og et `type`-felt:

| type | Innhold |
|---|---|
| `list` | id, userId, room (`Work`/`Leisure`), name, createdAt |
| `task` | id, userId, room, listId, title, description, deadline, durationMinutes, subtasks[], completedAt, deletedAt, createdAt, updatedAt |
| `settings` | userId, lastRoom |
| `aiUsage` | userId, time, count (TTL: utløper automatisk) |

- **Underoppgaver** ligger inne i oppgavedokumentet, siden de aldri leses uten oppgaven.
- **ID-er** er UUIDv7 og lages av klienten før lagring. Opprettelse er idempotent: samme ID to ganger gir én oppgave (dobbel Enter, nytt forsøk etter nettverksfeil).
- **Tidsfrist** kan være bare en dato («innen fredag») eller et tidspunkt. Datoer lagres som `DateOnly`, tidspunkter som UTC (`DateTimeOffset`). Alt vises i Europe/Oslo. En frist som bare er en dato, lagres ikke som midnatt UTC, fordi det kan flytte den til feil dag.
- **Sletting** er myk: `deletedAt` settes, slik at sletting kan angres. Slettede oppgaver ryddes bort etter 30 dager med TTL.
- **Samtidige endringer** fra PC og mobil håndteres med ETag (optimistisk låsing). Har oppgaven endret seg siden den ble lest, svarer serveren 412, og grensesnittet viser det.

## 1.2 Roller og tilgang
- **Eier:** Google-kontoen på tillatelseslisten (konfigurasjon, ikke kode).
- **Demo:** hvert demobesøk får sin egen midlertidige bruker (`demo-<uuid>`) med syntetiske data, som slettes automatisk etter 24 timer med TTL.
- Alle ruter under `/api` krever innlogging. Bare innloggingsrutene er åpne.
- `userId` kommer **alltid** fra innloggingen på serveren, aldri fra forespørselen. Hver spørring bruker den som partisjonsnøkkel.
- Oppgaver som ikke tilhører brukeren, gir 404 (beslutning 5). Ikke innlogget gir 401.
- Det finnes ingen administratorroller i versjon 1.

## 1.3 Det som er tregt eller må kunne prøves på nytt
- **KI-kallet** skjer direkte i forespørselen, med en tidsgrense på ca. 5 sekunder. Det trengs ingen kø, fordi kallet er kort. Ved feil eller tidsavbrudd lagres oppgaven med bare tittel.
- **Opprettelse** er idempotent (klienten lager ID-en), så det er trygt å prøve på nytt.
- Det er ingen bakgrunnsjobber i versjon 1. Opprydding skjer med Cosmos TTL.

## 1.4 Eksterne tjenester og grenser
| Tjeneste | Grense | Hva vi gjør |
|---|---|---|
| Google OIDC | Tjenesten kan være nede | Innlogging feiler med en tydelig melding. Allerede innloggede brukere påvirkes ikke. |
| Claude-API-et | Kostnad, 429-svar, tidsavbrudd | Tidsgrense, reserveløsning, tak på antall kall per bruker (demo: lavt tak) og globalt per time, pluss utgiftstak i Console |
| Cosmos DB | 1 000 RU/s gratis | Tak på total gjennomstrømning. SDK-en prøver på nytt ved 429. Punktlesing med id og partisjonsnøkkel. |
| Container Apps | Kald start, månedlig gratiskvote | Maks 1 replika. Grensesnittet er bufret som PWA, så bare API-et venter. |

## 1.5 Kanttilfeller i dette domenet
- Sommertid: en frist kl. 02:30 natten sommertiden starter eller slutter.
- En frist som bare er en dato, må ikke flytte seg en dag på grunn av tidssone.
- Dobbel Enter eller dobbeltklikk skal gi én oppgave.
- Hurtigtaster må virke med Caps Lock og norsk tastatur.
- Tittel som er tom etter trimming, eller som bare inneholder mellomrom eller usynlige tegn, avvises.
- Veldig lang tekst får en maksimal lengde på tittel og beskrivelse.
- Samme oppgave endret samtidig fra PC og mobil gir 412 og en melding.
- KI-en foreslår en liste som ikke finnes, en dato i fortiden, eller en negativ eller urimelig varighet. Alt valideres på serveren, og ugyldige felt forkastes.
- Prompt-injeksjon i oppgaveteksten: modellen kan bare kalle `CreateTask`, og resultatet er strukturerte felt som valideres. Fritekst fra modellen vises aldri som HTML.
- Æ, ø og å skal bevares i titler. Det brukes ingen slugs.

## 1.6 Hvordan vi ser at systemet virker
- Strukturerte logger (`ILogger`) med en korrelasjons-ID per forespørsel.
- **Aldri** oppgavetekst, tokens eller e-post i loggene. Bare ID-er, statuskoder og varighet.
- Et helsesjekkendepunkt (`/health`).
- Det som måles: feilrate, ventetid på KI-kall, andel KI-tolkninger som falt tilbake til reserveløsningen, og KI-kostnad.
- Kostnaden for Log Analytics må sjekkes i oppsettfasen, og loggnivået holdes lavt i drift.

## Hva som må endres hvis appen vokser
- Flere brukere: åpen registrering, sletting av konto (personvern) og en annen strategi for kvoter.
- Mer trafikk: flere replikaer krever at kvotene ligger i databasen. Det gjør de allerede.
- Gjentakende oppgaver eller varsler: da trengs bakgrunnsjobber og en planlegger i UTC.
