# Notis – oversikt (fase 0)

## Problemet
Det tar for lang tid å skrive inn oppgaver i dagens todo-apper, så oppgaver blir ikke skrevet ned. Jobb og fritid blandes i samme liste, og det gjør det vanskelig å fokusere på det ene om gangen.

## Hvem
Én bruker (meg) som jobber som utvikler. Appen brukes daglig på PC og mobil. Den er også et porteføljeprosjekt, og en demokonto lar andre prøve den.

## Hovedflyten
1. Jeg åpner appen og er allerede innlogget i rommet jeg sist brukte (Jobb eller Fritid).
2. Inntastingsfeltet har fokus. Jeg skriver en tittel og trykker Enter.
3. Oppgaven er lagret i den aktive listen og vises med en gang. Feltet er tomt og klart for neste oppgave.
4. Hvis jeg vil, åpner jeg oppgaven og legger til beskrivelse, underoppgaver, tidsfrist og varighet.

## Innenfor omfanget (versjon 1)
- Webapp som fungerer på PC og mobil.
- Innlogging med Google, bare for min konto (tillatelsesliste). Knappen «Prøv demo» logger inn en demobruker med syntetiske data som nullstilles.
- To faste rom, Jobb og Fritid. Ett rom vises om gangen, og hvert rom har sin egen farge.
- Lister i hvert rom (for eksempel kodeprosjekter på jobb, eller Skole og Trening på fritid).
- Oppgaver med tittel (påkrevd), beskrivelse, tidsfrist og varighet (valgfrie).
- Underoppgaver som en enkel sjekkliste.
- Listevisning: oppgaver med frist først, sortert etter frist, og deretter de nyeste.
- Kalendervisning som viser oppgaver med frist. Varigheten lagres, men brukes ikke til tidsplanlegging ennå.
- Fullførte oppgaver skjules, men kan vises med et filter. Sletting kan angres.
- Norsk grensesnitt. Koden skrives på engelsk.
- KI-inntasting: skriv en setning med naturlig språk, og en språkmodell foreslår tittel, liste, frist og varighet. Jeg godtar forslaget med Enter. Hvis språkmodellen ikke svarer, lagres teksten som en vanlig oppgave med bare tittel.
- Et testsett (eval) med norske setninger og fasit som måler hvor ofte KI-tolkningen treffer.

## Utenfor omfanget (versjon 1)
- Åpen registrering for andre brukere.
- Gjentakende oppgaver.
- Tidsplanlegging der varigheten plasserer oppgaven i et tidsrom i kalenderen.
- Prioritetsfelt og manuell sortering ved å dra oppgaver.
- Synkronisering med Google Calendar eller Outlook.
- Varsler og påminnelser.
- Deling og samarbeid.
- KI som gjør mer enn å tolke inntastingen (for eksempel planlegger uken).

## Rammebetingelser
- Hosting og database skal koste 0 kr. Gratisnivåer endres ofte, så vilkårene må sjekkes når vi velger.
- KI-kall skal koste under 20 kr per måned, med et hardt utgiftstak. Claude-API-et faktureres separat fra Claude-abonnementet, men betales foreløpig med API-kreditten som følger med Max (beslutning 7).

## Suksesskriterier (skal kunne bli tester)
- En oppgave med bare tittel lagres med Enter, uten at jeg trenger å bruke musen.
- En oppgave opprettet i Jobb vises ikke i Fritid, og omvendt.
- En Google-konto som ikke står på tillatelseslisten får ikke tilgang.
- Demobrukeren får 404 når den prøver å lese, endre eller slette mine oppgaver.
- Å trykke Enter to ganger raskt lager én oppgave, ikke to.
- Hvis lagringen feiler, beholdes teksten i inntastingsfeltet og det vises en feilmelding.
- En frist natten sommertiden starter (28. mars 2027) lagres i UTC og vises riktig i Europe/Oslo.
- Hovedflyten fungerer på en mobilskjerm.
- Hosting koster 0 kr per måned, og KI-kostnaden holder seg under taket.
- Når språkmodellen feiler eller bruker for lang tid, lagres oppgaven likevel med bare tittel.
- Demobrukeren blir stoppet etter et fast antall KI-kall per time, og grensen sjekkes på serveren.
- KI-tolkningen har en målt treffprosent på testsettet, og vi har valgt en grense den må nå.

## Læringsmål (adskilt fra problemet)
- Lære C# og .NET fra nybegynnernivå.
- Vise nivå 2 og 3 på nivåstigen i «Ingeniørvurderinger» i et porteføljeprosjekt.
- Dekke kravene i en konkret stillingsannonse: C#/.NET, Azure, språkmodeller, agentbaserte arbeidsflyter, API-er, Git, CI/CD, automatisert testing, kvalitet, sikkerhet og ansvarlig KI.
