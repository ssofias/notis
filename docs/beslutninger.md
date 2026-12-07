# Beslutninger

Korte notater om valg der noe ble valgt bort. Format: situasjon, beslutning, alternativer, hva det koster.

## 1. Webapp
- **Situasjon:** Appen skal være tilgjengelig på alle enheter og være et porteføljeprosjekt.
- **Beslutning:** Webapp med innlogging, laget med C# og ASP.NET Core.
- **Alternativer:** En skrivebordsapp (WinUI eller Avalonia) er enklest og trenger ingen server, men virker bare på én maskin. .NET MAUI gir apper på mobil og PC, men da må vi bygge synkronisering mellom enhetene selv.
- **Hva det koster:** Vi trenger server, hosting og innlogging. Hver endring må sjekke på serveren at oppgaven tilhører brukeren (1.2).

## 2. Bare min konto og en demokonto
- **Situasjon:** Appen er for personlig bruk, men andre skal kunne prøve den.
- **Beslutning:** En tillatelsesliste med min e-post. Knappen «Prøv demo» lager en midlertidig demobruker for hvert besøk, med syntetiske data som slettes automatisk etter 24 timer (Cosmos TTL). *(Endret i fase 1. Først var planen én felles demobruker som ble nullstilt ved hvert klikk.)*
- **Alternativer:** Bare én konto er enklest, men ingen andre kan se appen. Åpen registrering viser mest i porteføljen, men da må vi håndtere misbruk og andres personopplysninger. Én felles demobruker gjør at besøkende ser hverandres data og kan nullstille hverandre midt i bruken.
- **Hva det koster:** Mange små demopartisjoner, men TTL rydder dem bort. Det må også være en grense for hvor mange demobrukere som kan lages per time. Demobrukere og eieren må være skikkelig adskilt, og det må testes.

## 3. Innlogging med Google
- **Situasjon:** Innloggingen skal være gratis, trygg og rask på mobil.
- **Beslutning:** Google-innlogging. Bare kontoer på tillatelseslisten slipper inn.
- **Alternativer:** Med eget brukernavn og passord (ASP.NET Core Identity) er vi uavhengige av Google, men må lagre passord og bygge «glemt passord».
- **Hva det koster:** Appen blir avhengig av Google. Google bekrefter hvem personen er, ikke at personen har lov til å bruke appen, så tillatelseslisten er påkrevd.

## 4. To faste rom
- **Situasjon:** Jobb og fritid skal holdes adskilt, og inntastingen skal kreve så få valg som mulig.
- **Beslutning:** To faste rom, Jobb og Fritid, og bare ett vises om gangen. Kategorier som Skole og Trening er lister i Fritid. Kodeprosjekter er lister i Jobb.
- **Alternativer:** Et felt på hver oppgave gir mer fleksibilitet, men krever et valg hver gang. Automatisk gjetting er raskest når den treffer, men det er mest arbeid å bygge og irriterende når den bommer.
- **Hva det koster:** Det er lett å glemme å bytte rom. Hvert rom får derfor en tydelig farge, og appen åpner i rommet jeg sist brukte.

## 5. Ressurser som ikke er dine gir 404
- **Situasjon:** Hva skal serveren svare når noen ber om en oppgave de ikke eier?
- **Beslutning:** 404, ikke 403.
- **Alternativer:** 403 er mer presist, men avslører at oppgaven finnes.
- **Hva det koster:** Feilsøkingen blir litt vanskeligere, fordi «finnes ikke» og «ikke din» ser like ut utenfra.

## 6. KI-inntasting med reserveløsning
- **Situasjon:** Kjerneproblemet er at det tar for lang tid å skrive inn oppgaver, og prosjektet skal vise praktisk erfaring med språkmodeller.
- **Beslutning:** En språkmodell tolker en setning gjennom ett verktøy, `CreateTask`, og hvert felt valideres på serveren. Jeg godtar forslaget før oppgaven lagres. Hvis kallet feiler, lagres teksten som en vanlig oppgave. Vi starter med Claude Haiku 5.5 og bytter modell bare hvis testsettet viser at den ikke er god nok.
- **Alternativer:** En egen regelbasert tolker er gratis og forutsigbar, men skjør for norsk fritekst. Å la modellen returnere én stor JSON-klump gjør svaret vanskeligere å validere (5.1 i «Ingeniørvurderinger»).
- **Hva det koster:** Noen kroner i måneden, og avhengighet av en ekstern tjeneste. Oppgavetekstene mine sendes til leverandøren. Demoen må ha grenser for antall KI-kall, ellers kan kostnaden løpe løpsk.

## 7. Kostnadsramme
- **Situasjon:** Appen skulle egentlig være helt gratis, men KI-kall koster penger per kall. API-kall fra egne apper faktureres separat fra Claude-abonnementet, men Max-abonnementet gir 100 dollar i API-kreditt hver måned.
- **Beslutning:** 0 kr for hosting og database. KI-kallene betales med API-kreditten fra Max. Rammen er fortsatt under 20 kr per måned, med et hardt utgiftstak i Anthropic Console, slik at appen fortsatt har råd til å kjøre hvis kreditten forsvinner.
- **Alternativer:** Et eget API-kort med forhåndsbetalt kreditt fra starten (var den første planen, er nå reserven), gratisnivåer med strenge grenser, eller ingen KI.
- **Hva det koster:** Notis blir avhengig av at jeg har Max. Uten Max må et eget API-kort tas i bruk. Noen må fortsatt passe på forbruket, og taket på antall kall i demoen beholdes som vern mot misbruk.

## 8. Stakk: Blazor WebAssembly og ASP.NET Core i én app
- **Situasjon:** C# skal være hovedspråket, jeg er nybegynner, og annonsen ber om C#/.NET.
- **Beslutning:** Blazor WebAssembly for grensesnittet, og ASP.NET Core som både leverer grensesnittet og har API-et (backend for frontend, BFF). Innloggingen bruker en HttpOnly-informasjonskapsel på samme domene.
- **Alternativer:** React eller Vue er mer utbredt, men da må jeg lære to språk. Blazor Server krever en åpen forbindelse hele tiden og passer dårlig med mobil og en server som sover. Frontend og API på hvert sitt domene gir problemer med informasjonskapsler mellom domener, eller tokens i nettleseren.
- **Hva det koster:** Blazor laster tregere første gang og har et mindre økosystem. Grensesnittet og API-et rulles ut sammen.

## 9. Hosting: Azure Container Apps
- **Situasjon:** Hostingen skal være gratis, i Azure, og kunne kjøre et vanlig ASP.NET Core-API.
- **Beslutning:** Container Apps (Consumption) som skalerer til null, med maks 1 replika. Bildet lagres i GitHub Container Registry.
- **Alternativer:** App Service F1 har 60 CPU-minutter per dag og stopper helt når kvoten er brukt opp. Static Web Apps Free støtter bare Azure Functions som API.
- **Hva det koster:** Noen sekunders kald start etter en pause. Vi må lære containere og Docker. Kostnaden for Log Analytics må sjekkes.

## 10. Database: Azure Cosmos DB (gratisnivå)
- **Situasjon:** Databasen skal være gratis og rask å vekke, og dataene er enkle hierarkier (rom, liste, oppgave, underoppgave) som tilhører én bruker.
- **Beslutning:** Cosmos DB, gratisnivået (1 000 RU/s og 25 GB, så lenge kontoen finnes). Én container partisjonert på `/userId`, med tak på total gjennomstrømning.
- **Alternativer:** Azure SQL sitt gratistilbud er vanlig SQL med EF Core og mest utbredt i .NET-stillinger. Men det pauses etter 15 minutter, tåler bare ca. 6–7 oppvåkninger per dag innenfor kvoten, og bruker tid på å våkne.
- **Hva det koster:** Jeg lærer NoSQL i stedet for SQL. Spørringene må planlegges ut fra partisjonsnøkkelen. Det finnes ingen innebygd stopp hvis noe går utover gratisnivået, så taket på gjennomstrømning må settes.
