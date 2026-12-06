# Notis

En todo-app der det skal gå raskt å skrive inn oppgaver, og der jobb og fritid holdes adskilt.

> Under utvikling. Se [fremdriften](docs/fremdrift.md).

## Hva den gjør
- To rom, **Jobb** og **Fritid**, og bare ett vises om gangen.
- Skriv en tittel og trykk Enter. Oppgaven er lagret.
- Eller skriv en hel setning, for eksempel «meld deg opp til AZ-204 innen fredag», så foreslår en språkmodell tittel, frist og liste.
- Underoppgaver, frister, varighet og en kalendervisning.

## Teknologi
- **C# / .NET 10**: Blazor WebAssembly (PWA) og ASP.NET Core i én app
- **Azure**: Container Apps og Cosmos DB, på gratisnivå
- **KI**: Claude Haiku med verktøykall, validering på serveren, reserveløsning og et testsett (eval)
- **GitHub Actions**: bygg og tester ved hver pull request

## Dokumentasjon
- [Oversikt](docs/oversikt.md): problemet, omfanget og suksesskriteriene
- [Arkitektur](docs/arkitektur.md): data, tilgang, feilhåndtering og kanttilfeller
- [Beslutninger](docs/beslutninger.md): hva som ble valgt, og hva det koster
- [Kostnader](docs/kostnader.md): gratisnivåer og sperrer mot overforbruk
- [Konvensjoner](docs/konvensjoner.md)

## Kjøre lokalt
Krever .NET SDK 10.

```
dotnet test Notis.slnx
dotnet run --project src/Notis.Server
```
