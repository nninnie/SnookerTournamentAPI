\# Felrapport – Spelare kan anmälas två gånger till samma turnering



| | |

|---|---|

| \*\*Krav\*\* | KRAV-04 Förhindra dubbelanmälan |

| \*\*Severity\*\* | Hög – samma spelare kan finnas flera gånger i turneringen, vilket ger fel deltagarlista och fel underlag för lottningen |

| \*\*Priority\*\* | Hög – måste rättas innan lottning används, annars kan en spelare lottas mot sig själv eller ta flera platser |

| \*\*Frekvens\*\* | Alltid – händer varje gång samma anmälan skickas två gånger |

| \*\*Status\*\* | Åtgärdad i PR #6, verifierad |



\## Beskrivning

En spelare som redan är anmäld till en turnering kan anmälas igen.

API:t svarar 200 OK båda gångerna, och anmälan sparas två gånger i databasen.

Effekt: deltagarlistan visar samma spelare flera gånger, och lottningen kan få fel antal spelare.



\## Förutsättningar

\- API:t körs mot `SnookerMatchDb` med startdata från `DataInitializer`.

\- Spelare med id 1 och turnering med id 1 finns (Karlstad Snooker Open).

\- Spelare 1 är ännu inte anmäld till turnering 1.



\## Steg för att återskapa

1\. Skicka `POST /api/tournaments/1/registrations` med body `1`.

2\. Skicka exakt samma anrop en gång till.

3\. Skicka `GET /api/tournaments/1/players`.



\## Förväntat resultat

\- Steg 1: `200 OK` "Spelaren har anmälts."

\- Steg 2: `409 Conflict` "Spelaren är redan anmäld."

\- Steg 3: spelare 1 finns med en gång.



\## Faktiskt resultat

\- Steg 1: `200 OK`

\- Steg 2: `200 OK` – anmälan sparades en gång till.

\- Steg 3: spelare 1 finns med två gånger. Efter flera körningar syntes Ronnie (id 1) 8 gånger.



\## Loggar / felmeddelanden

Inget felmeddelande. API:t svarade "lyckat" (200) trots att regeln bröts, så felet syns bara i datat.

Unit test i RED-fasen: \*Expected AlreadyRegistered, Actual Success\*.



\## Skärmbilder

Inga. Felet återskapas med `.http`-filen i repot (anropen under KRAV-04).



\## Systeminformation

\- OS: Windows 11

\- Utvecklingsmiljö: Visual Studio 2022

\- Ramverk: .NET 8, ASP.NET Core Web API, EF Core (Code First)

\- Databas: SQL Server på localhost, databasen `SnookerMatchDb`

\- Testverktyg: xUnit, Moq, `.http`-fil

\- Version med felet: `master` commit `6303677` (före PR #6)



\## Orsak

`TournamentService.RegisterPlayerAsync` kontrollerade aldrig om spelaren redan var anmäld. Kontrollen fanns bara som en `// TODO`.



\## Åtgärd och verifiering

\- RED: testet `RegisterPlayerAsync\_PlayerAlreadyRegistered\_ReturnsAlreadyRegistered` – mocken svarar `true` för `IsPlayerRegisteredAsync(1, 1)`. Commit `7bad4f6`.

\- GREEN: servicen anropar `IsPlayerRegisteredAsync` och returnerar `AlreadyRegistered` → controllern svarar `409 Conflict`. Commit `79123c6`.

\- Retest: andra anmälan i `.http` ger nu `409 Conflict`.

\- Regression: alla andra tester fortfarande gröna.



\## Följdfel

Dubbletterna som skapades innan fixen låg kvar i databasen. Fixen stoppar nya men tar inte bort gamla.

Löst genom att radera och återskapa den lokala databasen (`dotnet ef database drop`).



\## Förbättringsförslag

Databasen saknar en unik spärr på (`TournamentId`, `PlayerId`). Skyddet finns bara i servicen.

Ett unikt index med en migration skulle skydda även om någon går förbi servicen.

