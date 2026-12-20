# 🎱 Snooker Tournament API - Turneringssystem med TDD

**Kod:** https://github.com/nninnie/SnookerTournamentAPI · **Dokumentation:** [Testplan](docs/Testplan.md) · [Acceptansbedömning](docs/Acceptansbedomning.md) · [Felrapport](docs/Felrapport.md)

<p align="center">
  <img src="image/readme.png" alt="Swagger med alla endpoints i Snooker Tournament API" width="1100"/>
</p>

Ett **ASP.NET Core Web API** för att hantera spelare, snookerturneringar, anmälningar och lottning av matcher, byggt med **Entity Framework Core** och **SQL Server**.
Startprojektet innehöll avsiktliga buggar och ofärdiga affärsregler. Jag har åtgärdat dem med **testdriven utveckling (TDD)** och verifierat all funktionalitet med enhetstester och integrationstester.
Utvecklat som individuell examination i kursen Testdriven utveckling, inom utbildningen Systemutvecklare .NET på YH Akademin.

> Fokus i projektet är inte bara koden, utan att **testerna kom först**. Git-historiken visar separata RED- och GREEN-commits för varje krav som byggdes med TDD.

---

## ✨ Funktionalitet

### 👤 Spelare (KRAV-01, KRAV-02)
- Registrera spelare med namn och e-post
- **Unik e-post:** samma e-post två gånger ger `409 Conflict` (bugg som fixades med TDD, tidigare `201`)
- Hämta alla spelare eller en spelare med id, okänt id ger `404`

### 📝 Anmälan till turnering (KRAV-03, KRAV-04, KRAV-05)
- Anmäl en spelare till en turnering med `playerId` som heltal i body, t.ex. `1`, inte ett objekt som `{ "playerId": 1 }`
- Okänd spelare eller turnering ger `404`
- **Ingen dubbelanmälan:** samma spelare två gånger ger `409` (bugg som fixades med TDD, tidigare `200`)
- **Max 16 deltagare:** den 17:e spelaren nekas med `409` (saknades, byggdes med TDD)
- Servicen svarar med en enum, `RegistrationResult` (`Success`, `PlayerNotFound`, `AlreadyRegistered`, `TournamentFull`), som controllern översätter till statuskoder

### 📋 Anmälda spelare (KRAV-06)
- Hämta turneringens anmälda spelare, eller en tom lista om ingen är anmäld

### 🎲 Lottning (KRAV-07)
- Slumpar ihop de anmälda spelarna två och två till matcher
- Minst **8** spelare och **jämnt antal** krävs, annars `400 Bad Request` (gav tidigare `500`)
- Varje spelare förekommer i exakt en match
- Byggd med TDD i tre varv: ogiltigt antal → rätt antal matcher → varje spelare exakt en gång

---

## 🧪 Testning

**26 automatiska tester, alla gröna:** 21 enhetstester och 5 integrationstester.

### Enhetstester (xUnit + Moq)
- Testar affärsreglerna i `PlayerService` och `TournamentService`
- Repositories mockas med **Moq** (`Setup`, `ReturnsAsync`, `Verify`), så att testerna aldrig rör databasen
- **Gränsvärden:** 15 anmälda släpps in och 16 anmälda ger full turnering. Lottning med 6, 7 och 9 spelare nekas, medan 8, 10 och 16 godkänns (`[Theory]` + `[InlineData]`)
- **Regressionstester** för krav som redan fungerade (KRAV-02, 03, 06), så att de inte går sönder senare

### Integrationstester (WebApplicationFactory + SQLite)
- Testar hela kedjan via riktiga HTTP-anrop: Controller → Service → Repository → EF Core → databas
- `TestWebApplicationFactory` byter ut SQL Server mot **SQLite in-memory**, så att `SnookerMatchDb` aldrig används eller ändras
- Databasen återställs före varje test, så att testerna inte påverkar varandra

### Manuell testning
- `SnookerTournamentAPI.http` innehåller färdiga anrop för KRAV-01 till KRAV-07 i ordning
- Swagger för att utforska API:t

Alla tester följer **Arrange – Act – Assert** och namnges `Metod_Scenario_FörväntatResultat`.

---

## 🧱 Arkitektur

API:t är uppdelat i lager. Controllern pratar aldrig direkt med databasen, den går alltid via en service.

```
HTTP  →  Controller  →  Service  →  Repository  →  EF Core  →  SQL Server
                          ↑ affärsregler            ↑ interface (mockas i enhetstester)
```

**Exempel – anmälan:** `TournamentsController` tar emot `playerId` →
`TournamentService.RegisterPlayerAsync()` kontrollerar att spelaren finns, inte redan är anmäld och att turneringen inte är full →
returnerar ett `RegistrationResult` som controllern översätter till `200`, `404` eller `409`.

| Klass | Ansvar |
|---|---|
| `PlayersController` · `TournamentsController` | Tar emot anropet och väljer statuskod, ingen affärslogik |
| `PlayerService` | Registrering med unik e-post, hämta spelare |
| `TournamentService` | Anmälan (dubbelanmälan, max 16), anmälda spelare och lottning |
| `RegistrationResult` | Enum med utfallet av en anmälan |
| `PlayerRepository` · `TournamentRepository` | Pratar med databasen via EF Core. Interfacen gör att de kan mockas |
| `ApplicationDbContext` | EF Core-kopplingen till SQL Server |
| `DataInitializer` | Kör migrations och lägger in grunddata vid start |
| `Program.cs` | Dependency Injection som kopplar ihop lagren |

---

## 🧪 Tekniker

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core med SQL Server (Code First och migrations)
- Dependency Injection
- xUnit
- Moq
- WebApplicationFactory (`Microsoft.AspNetCore.Mvc.Testing`)
- SQLite in-memory
- Swagger och `.http`-fil
- Git & GitHub

---

## 📁 Projektstruktur

```
SnookerTournamentAPI/
├── SnookerTournamentAPI/              # Web API
│   ├── Controllers/                   # PlayersController, TournamentsController
│   ├── Services/                      # PlayerService, TournamentService, RegistrationResult
│   ├── Repositories/                  # interfaces och EF Core-repositories
│   ├── Models/                        # Player, Tournament, TournamentRegistration, Match
│   ├── Data/                          # ApplicationDbContext, DataInitializer (grunddata)
│   ├── Migrations/                    # EF Core-migrering
│   ├── Program.cs                     # DI och start
│   └── SnookerTournamentAPI.http      # manuella testanrop för KRAV-01–07
├── SnookerTournamentAPI.Tests/        # testprojekt
│   ├── UnitTests/                     # PlayerServiceTests, TournamentServiceTests
│   └── IntegrationTests/              # PlayersApiTests, TournamentsApiTests, TestWebApplicationFactory
├── docs/                              # Testplan, Acceptansbedömning, Felrapport
├── image/                             # bilder till README
├── SnookerTournamentAPI.slnx
└── README.md
```

---

## 🛠️ Installation (F5 mot egen databas)

**Krav:** Visual Studio 2022, .NET 8 SDK, SQL Server som nås via `localhost` med Windows-autentisering

1. Klona repot:
   ```bash
   git clone https://github.com/nninnie/SnookerTournamentAPI.git
   ```
2. Öppna `SnookerTournamentAPI.slnx` i Visual Studio
3. Kontrollera anslutningssträngen i `SnookerTournamentAPI/appsettings.json`. Om din SQL Server inte heter `localhost`, ändra `Server=`
4. Kontrollera att **SnookerTournamentAPI** är startprojekt, välj profilen `http` och tryck **F5**
5. Swagger öppnas på **http://localhost:5233/swagger**

Vid första start skapar `DataInitializer` databasen `SnookerMatchDb` med migrations och lägger in grunddata: turneringen **Karlstad Snooker Open** och nio spelare, t.ex. Ronnie O'Sullivan och Judd Trump. Spelarna är **inte** anmälda till turneringen från början, så anmäl dem i Swagger eller med `.http`-filen. Inget manuellt `Update-Database` behövs.

### Köra testerna

- **Visual Studio:** **Test → Test Explorer → Run All Tests**
- **Terminal** (i mappen där `.slnx` ligger):
  ```bash
  dotnet test
  ```

Testerna behöver **inte** SQL Server. Enhetstesterna mockar databasen och integrationstesterna har en egen databas i minnet.

---

## 🔌 API-endpoints

| Metod | Endpoint | Beskrivning | Svar |
|---|---|---|---|
| GET | `/api/players` | Hämta alla spelare | 200 |
| GET | `/api/players/{id}` | Hämta spelare med id | 200 / 404 |
| POST | `/api/players` | Registrera spelare | 201 / 409 |
| GET | `/api/tournaments` | Hämta turneringar | 200 |
| GET | `/api/tournaments/{id}` | Hämta turnering med id | 200 / 404 |
| POST | `/api/tournaments/{id}/registrations` | Anmäl spelare | 200 / 404 / 409 |
| GET | `/api/tournaments/{id}/players` | Hämta anmälda spelare | 200 |
| POST | `/api/tournaments/{id}/draw` | Lotta matcher | 200 / 400 |

---

## 🧩 Arbetssätt och lärdomar

Principer jag har följt:

- **TDD:** RED → GREEN → REFACTOR, ett krav i taget. Testet skrivs först och ska faila av rätt anledning
- **Separata RED- och GREEN-commits**, så att historiken visar att testet kom först (se t.ex. PR #6 för KRAV-04)
- **Git:** en branch och en pull request per steg, med prefix som `feature/`, `bugfix/`, `test/` och `docs/`
- **Regressionstester** även för det som redan fungerade
- **Gränsvärdesanalys:** testa precis på gränsen (15/16 deltagare, 7/8 spelare)

Lärdomar:

- Ett grönt test bevisar ingenting om man aldrig sett det rött. Man måste se det faila först
- Mocka bara det som behövs. Moq gör enhetstester snabba, men det är integrationstesterna som visar att lagren fungerar ihop
- Statuskoder är en del av kravet: `409` för konflikt och `400` för ogiltig begäran säger mer än `200` eller `500`
- Integrationstester får aldrig röra den riktiga databasen. Därför byttes SQL Server ut mot SQLite i minnet
- Ett krav räknas inte som klart bara för att testerna är gröna. Acceptansbedömningen går igenom varje krav och dess risker
- Push är inte samma sak som merge. Kolla att PR:en är mergad och att master har commiten

---

## ⚠️ Kända begränsningar

- Databasen saknar en unik spärr på (`TournamentId`, `PlayerId`). Dubbelanmälan stoppas bara i servicen
- KRAV-05 (max 16) är verifierat med enhetstester, inte med integrationstest eller manuellt. Grunddatan har bara nio spelare
- Integrationstesterna kör mot SQLite, inte SQL Server, så databasspecifika skillnader kan finnas

## 🔜 Framtida förbättringar

- **Unikt index** på (`TournamentId`, `PlayerId`) i databasen, som en extra spärr mot dubbelanmälan
- **Fler integrationstester**, t.ex. för full turnering och lyckad lottning
- **Spara lottade matcher** i databasen och kunna registrera resultat

---

## ✍️ Utvecklat av
**Ninnie Dahlström** · [nninnie.se](https://nninnie.se) · [GitHub](https://github.com/nninnie) · [LinkedIn](https://linkedin.com/in/ninnie-dahlstrom)
