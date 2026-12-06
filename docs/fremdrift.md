# Fremdrift

## Fase 0 – avgrens ✅
- [x] Problemet, omfanget og suksesskriteriene (`oversikt.md`)

## Fase 1 – design ✅
- [x] Arkitektur (`arkitektur.md`)
- [x] Beslutning 1–10 (`beslutninger.md`)
- [x] Forståelsen er sjekket: én app og innloggingskapsel, Cosmos DB i stedet for SQL, reserveløsning for KI

## Fase 2 – oppsett ✅
- [x] .NET 10 SDK og GitHub CLI installert
- [x] Løsning med Client, Server, Shared og Tests
- [x] Første test: `/health`
- [x] CI-arbeidsflyt
- [x] AGENTS.md, README, konvensjoner, fremdrift
- [x] Offentlig repo på GitHub og første push
- [x] CI grønn på GitHub
- [x] Beskyttet `main` (pull request og grønn CI kreves)
- [x] Sjekk kostnaden for Log Analytics og vilkårene for gratisnivåene i Azure på nytt (`kostnader.md`)

## Fase 3 – oppdeling (pågår)
Versjon 1 bygges skive for skive. Hver skive går gjennom alle lagene og har en spesifikasjon i `spesifikasjoner/`.

- [ ] 1. Rask inntasting: tittel og Enter, i minnet, bare lokalt ([spesifikasjon](spesifikasjoner/01-rask-inntasting.md))
- [ ] 2. Lagring i Cosmos DB
- [ ] 3. Innlogging med Google og tillatelseslisten
- [ ] 4. Utrulling til Azure
- [ ] 5. Rom: Jobb og Fritid, med farge og sist brukte rom
- [ ] 6. Lister i rommene
- [ ] 7. Detaljer: beskrivelse, frist, varighet og underoppgaver
- [ ] 8. Fullføre, slette og angre
- [ ] 9. Kalender
- [ ] 10. Demobrukere
- [ ] 11. KI-inntasting og testsett
- [ ] 12. Mobil og PWA

## Senere idéer
- Norske helligdager og røde dager i kalenderen
