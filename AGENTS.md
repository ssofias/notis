# AGENTS.md – regler for KI-agenter i Notis

Notis er et todo-program med to rom (Jobb og Fritid), laget med Blazor WebAssembly og ASP.NET Core. Les `docs/oversikt.md`, `docs/arkitektur.md` og `docs/beslutninger.md` før du foreslår endringer.

## Metode
Prosjektet følger pensumet «Ingeniørvurderinger». PDF-en ligger lokalt hos eieren i `%USERPROFILE%\Downloads\Ingeniorvurderinger.pdf` og skal ikke legges i repoet. Les den ved starten av en økt hvis den finnes.
- Del 1 (varige prinsipper) og tabellen over kanttilfeller i 1.5 gjelder all kode og alle tester.
- Gå gjennom kode med de fem stegene i 2.2. «Ferdig» betyr tester som passerer i CI (2.1).
- Hver enhet følger løkken i del 4, steg 4: spesifikasjon, gren, tester, plan, implementasjon, gjennomgang, pull request, fremdrift.
- Henvis til avsnittet (for eksempel «1.5») når du bruker et prinsipp, så eieren lærer å kjenne det igjen.
- Finnes ikke PDF-en, gjelder reglene i denne filen alene. Ikke gjett hva den sier.

## Hvordan vi jobber
- Diskuter og bli enig med eieren før du skriver kode for en ny del. Vis forslaget først.
- Eieren lærer C#. Datamodellen og de første testene skriver eieren selv. Gi oppgave og hint, ikke ferdig kode, med mindre eieren ber om det.
- Forklar det du skriver på en måte en nybegynner forstår. Skriv på norsk i samtalen.
- Én endring per pull request. Hovedgrenen `main` er beskyttet, og CI må være grønn.
- Oppdater `docs/fremdrift.md` når en oppgave er ferdig. Nye valg der noe ble valgt bort, skrives i `docs/beslutninger.md`.
- Følg `docs/konvensjoner.md`.
- Feilmeldinger og stack traces under feilsøking samles i `notes/feillogg.md` (lokal, ikke i git). Rens dem for hemmeligheter før noe kopieres til en PR eller et issue.

## Kommandoer
- Bygg: `dotnet build Notis.slnx`
- Test: `dotnet test Notis.slnx`
- Kjør: `dotnet run --project src/Notis.Server`

## Sikkerhet (absolutte regler)
- Aldri hemmeligheter i koden eller i git. Lokalt: `dotnet user-secrets`. I drift: hemmeligheter i Azure Container Apps.
- `userId` kommer alltid fra innloggingen på serveren, aldri fra forespørselen.
- Ressurser som ikke tilhører brukeren gir 404. Ikke innlogget gir 401.
- Aldri oppgavetekst, tokens eller e-post i loggene.
- Svar fra språkmodellen valideres på serveren og vises aldri som HTML.
- Demoen bruker bare syntetiske data.

## Ikke gjør
- Ikke legg til pakker, tjenester eller skyressurser som koster penger uten å spørre.
- Ikke endre beslutningene i `docs/beslutninger.md` uten å diskutere det først.
- Ikke slå av tester eller advarsler for å få CI grønn.
