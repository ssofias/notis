# Skive 1: rask inntasting

**Status:** klar til bygging
**Mål:** Den minste skiven som går gjennom alle lagene: Blazor → API → lagring. Den legger veien alle de andre skivene skal gå.

## Brukerhistorie
Som bruker skriver jeg en tittel og trykker Enter, og oppgaven er lagret og vises med en gang, uten at jeg bruker musen.

## Innenfor
- Ett inntastingsfelt som har fokus når siden åpnes.
- Enter lagrer. Feltet tømmes og beholder fokus, klart for neste oppgave.
- Listen under feltet viser oppgavene, nyeste først.
- Klienten lager ID-en (UUIDv7, `Guid.CreateVersion7()`), så dobbel Enter gir én oppgave.
- Tom tittel avvises. Teksten blir stående i feltet, og det vises en feilmelding.
- Lagring i minnet bak et grensesnitt (`ITaskRepository`), så det kan byttes med Cosmos DB i skive 2.

## Utenfor (kommer i senere skiver)
- Innlogging og `userId` (skive 3). Til da kjører appen **bare lokalt**, aldri i Azure.
- Rom, lister, detaljer, fullføring og sletting.
- Varig lagring. Alt forsvinner når serveren starter på nytt.

## Datamodell (`Notis.Shared`)
| Felt | Type | Regel |
|---|---|---|
| `Id` | `Guid` | Lages av klienten. Kan ikke være `Guid.Empty`. |
| `Title` | `string` | Påkrevd. Lagres trimmet. Maks 200 tegn etter trimming. |
| `CreatedAt` | `DateTimeOffset` | Settes av **serveren** i UTC, fra `TimeProvider`. Klienten sender den ikke. |

DTO-er:
- `CreateTaskRequest(Guid Id, string Title)`
- `TaskDto(Guid Id, string Title, DateTimeOffset CreatedAt)`

### Validering av tittel
- Mellomrom foran og bak fjernes (også linjeskift og tabulator).
- Tittelen er tom hvis den bare består av mellomrom eller usynlige tegn (for eksempel null-bredde-mellomrom `U+200B`). Da avvises den.
  - Et tegn regnes som usynlig når `char.IsWhiteSpace` er sann, eller når Unicode-kategorien er `Format` (der `U+200B` og `U+200D` hører hjemme). Tittelen er gyldig hvis minst ett tegn ikke er usynlig. Vi sjekker bare og fjerner ingen tegn, så emoji som er satt sammen med usynlige tegn (for eksempel 👨‍👩‍👧), beholdes uendret.
- Over 200 tegn etter trimming avvises. Den kuttes ikke i stillhet.
  - Lengden måles med `string.Length`, altså i UTF-16-enheter. Det er det samme JSON og databasen måler. En emoji som 😊 teller derfor 2. Vi har valgt bort å telle synlige tegn, fordi det er mer komplisert og 200 er romslig nok.
- Æ, ø, å og emoji beholdes uendret.
- Valideringen ligger i `Notis.Shared`, så klienten og serveren bruker nøyaktig samme regel. **Serveren validerer alltid**, uansett hva klienten har sjekket.

## API
### `POST /api/tasks`
Body: `CreateTaskRequest`

| Situasjon | Svar |
|---|---|
| Ny gyldig oppgave | `201 Created`, `Location: /api/tasks/{id}`, body: `TaskDto` |
| Samme `Id` finnes allerede | `200 OK`, body: den lagrede oppgaven. Den første versjonen vinner. |
| Tom eller for lang tittel, eller `Id` er `Guid.Empty` | `400 Bad Request` med `ProblemDetails` som sier hvilket felt som er feil |

### `GET /api/tasks`
`200 OK`, body: `TaskDto[]`, sortert etter `CreatedAt`, nyeste først.

## Grensesnittet (`Notis.Client`)
- Feltet har `autofocus`, og fokus settes tilbake etter lagring.
- Mens en lagring pågår, sender ikke Enter en ny forespørsel. ID-en er uansett lik, så serveren ville gitt samme svar.
- Ved suksess: oppgaven vises øverst i listen, og feltet tømmes.
- Ved feil (400, nettverksfeil eller serverfeil): teksten blir stående, og en kort melding på norsk vises under feltet. Neste forsøk bruker **samme ID**.
- En ny ID lages først når en oppgave er lagret.
- Tittelen vises som tekst. Blazor gjør det automatisk, og det skal aldri brukes `MarkupString` på brukerdata.

## Akseptansekriterier (blir tester)
**Valideringen (enhetstester, `Notis.Shared`):**
1. `"  Les artikkel  "` er gyldig og blir `"Les artikkel"`.
2. `""`, `"   "` og `"\u200B"` er ugyldige.
3. 200 tegn er gyldig, og 201 tegn er ugyldig.
4. `"Svar på mail fra Åse 😊"` beholdes uendret.

**API-et (integrasjonstester med `WebApplicationFactory`):**
5. `POST` med en gyldig tittel gir 201, og oppgaven finnes i `GET`.
6. `POST` med samme ID to ganger gir én oppgave i `GET`, og andre svar er 200.
7. `POST` med tom tittel gir 400, og ingenting lagres.
8. `POST` med `Guid.Empty` gir 400.
9. `GET` returnerer nyeste først. Tiden styres med en falsk `TimeProvider`, ikke `Thread.Sleep`.
10. `CreatedAt` settes av serveren og er i UTC.

**Manuelt (grensesnittet):**
11. Åpne siden, skriv, trykk Enter: oppgaven vises, og feltet er tomt og har fokus.
12. Stopp serveren, skriv og trykk Enter: teksten står igjen og det vises en feilmelding. Start serveren og trykk Enter igjen: én oppgave blir lagret.

## Hvem skriver hva
| Del | Hvem |
|---|---|
| Datamodell, DTO-er og validering i `Notis.Shared` | **Du**, med hint |
| Enhetstester 1–4 | **Du**, med hint |
| `ITaskRepository` og minnelagringen | **Du**, med hint (første møte med grensesnitt) |
| API-endepunktene og integrasjonstestene 5–10 | Jeg, og du leser gjennom og forklarer tilbake |
| Grensesnittet | Jeg, og vi ser på det sammen |

## Rekkefølge (én pull request per punkt)
1. `feat(shared): add task records` (#7)
2. `feat(shared): add title validation`, med tester 1–4 (#8)
3. `feat(server): add in-memory task repository` (#9)
4. `feat(api): add endpoints for creating and listing tasks`, med tester 5–10 (#11)
5. `feat(client): add quick-add input and task list`, med manuell sjekk 11–12
