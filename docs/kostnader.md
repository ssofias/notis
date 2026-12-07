# Kostnader og gratisnivåer

Sjekket 2026-12-06, før noe er opprettet i Azure. Gratisnivåer endres, så dette sjekkes på nytt før vi oppretter ressurser og deretter én gang i året.

## Viktig: Azure stopper ikke av seg selv
Et budsjett i Azure Cost Management **varsler**, men stopper ingenting. Et ekte utgiftstak finnes bare på prøveabonnementer med kreditt. Derfor må arkitekturen sørge for at vi holder oss innenfor gratisnivåene, og budsjettet er bare en alarm.

## Gratisnivåene vi er avhengige av

| Tjeneste | Gratis | Hva Notis bruker (anslag) | Sperre som hindrer overforbruk |
|---|---|---|---|
| Container Apps (Consumption) | Per abonnement per måned: 180 000 vCPU-sekunder, 360 000 GiB-sekunder, 2 millioner forespørsler | Med 0,25 vCPU og 0,5 GiB gir kvoten ca. 200 aktive timer i måneden. Daglig bruk er noen få timer. | Maks 1 replika, skalerer til null |
| Cosmos DB (gratisnivå) | 1 000 RU/s og 25 GB, hver måned så lenge kontoen finnes. Én gratiskonto per abonnement, og må velges når kontoen opprettes. Ikke for serverless. | Langt under | Tak på total gjennomstrømning på kontoen (1 000 RU/s). Over taket svarer Cosmos 429 i stedet for å fakturere. |
| Log Analytics | 5 GB inntak per måned per faktureringskonto. Lagring i 31 dager er inkludert. | Lavt loggnivå i drift, langt under 1 GB | **Daglig tak** på arbeidsområdet (f.eks. 0,1 GB/dag, maks ca. 3 GB/mnd). Når taket er nådd, slutter Azure å ta imot logger resten av døgnet. |
| GitHub Container Registry | Gratis for offentlige pakker | Ett bilde | – |
| GitHub Actions | Gratis for offentlige repoer | Noen minutter per PR | – |

## Det som koster penger
- **Claude-API-et:** betales med API-kreditten fra Max. Rammen er under 20 kr per måned, og utgiftstaket i Anthropic Console beholdes (beslutning 7).

## Tiltak når vi oppretter Azure-ressursene
1. Container Apps: maks 1 replika, minimum 0, 0,25 vCPU og 0,5 GiB.
2. Cosmos DB: velg gratisnivå ved opprettelse, og sett tak på total gjennomstrømning til 1 000 RU/s.
3. Log Analytics: sett daglig tak, og bruk loggnivå `Warning` i drift.
4. Budsjett i Cost Management på 10 kr per måned, med varsel på e-post ved 50 % og 100 %.
5. Ingen ressurser utenfor dette uten en ny beslutning i `beslutninger.md`.

## Kilder
- [Container Apps: fakturering](https://learn.microsoft.com/azure/container-apps/billing)
- [Container Apps: priser](https://azure.microsoft.com/pricing/details/container-apps/)
- [Cosmos DB: gratisnivå](https://learn.microsoft.com/azure/cosmos-db/free-tier)
- [Azure Monitor / Log Analytics: priser](https://azure.microsoft.com/pricing/details/monitor/)
