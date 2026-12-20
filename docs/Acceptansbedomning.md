# Acceptansbedömning – Snooker Tournament API

- **Datum:** 2026-12-20
- **Version:** `master` efter PR #12
- **Testresultat:** 26 av 26 automatiska tester gröna (21 enhetstester + 5 integrationstester)
- **Underlag:** kravspecifikationen KRAV-01–07, automatiska tester, manuell testning i `.http`-filen och min bugglogg

## Resultat per krav

| Krav | Resultat | Tester som visar det | Kommentar |
|---|---|---|---|
| **KRAV-01** Registrera spelare, unik e-post | ✅ PASS | Unit: `CreateAsync_NewEmail_AddsPlayer`, `CreateAsync_DuplicateEmail_ThrowsInvalidOperationException`<br>Integration: `PostPlayer_NewPlayer_ReturnsCreated`, `PostPlayer_DuplicateEmail_ReturnsConflict` | Bugg hittad: dubblett-e-post gav 201. Fixad med TDD (PR #1). Dubblett ger nu 409 Conflict. |
| **KRAV-02** Visa spelare | ✅ PASS | Unit: `GetAllAsync_PlayersExist_ReturnsAllPlayers`, `GetByIdAsync_ExistingId_ReturnsPlayer`, `GetByIdAsync_NonExistingId_ReturnsNull` | Fungerade redan. Regressionstester. Okänt id ger 404 (verifierat i `.http`). |
| **KRAV-03** Anmäla spelare till turnering | ✅ PASS | Unit: `RegisterPlayerAsync_ExistingPlayer_ReturnsSuccess`, `RegisterPlayerAsync_NonExistingPlayer_ReturnsPlayerNotFound`<br>Integration: `RegisterPlayer_ThenGetPlayers_PlayerIsInList`, `RegisterPlayer_NonExistingPlayer_ReturnsNotFound` | Fungerade redan. Regressionstester. Okänd spelare ger 404. Okänd turnering ger 404 (verifierat manuellt i `.http`). |
| **KRAV-04** Förhindra dubbelanmälan | ✅ PASS | Unit: `RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegistered` | Bugg hittad: andra anmälan gav 200. Fixad med TDD, separata RED- och GREEN-commits (PR #6). Ger nu 409. Se `docs/Felrapport.md`. |
| **KRAV-05** Max 16 deltagare | ✅ PASS | Unit: `RegisterPlayerAsync_TournamentFull_ReturnsTournamentFull` (16 anmälda), `RegisterPlayerAsync_FifteenRegistered_ReturnsSuccess` (15 anmälda) | Saknades helt. Byggd med TDD (PR #7). Gränsvärden 15 och 16. Ej testad manuellt: startdatan har bara 9 spelare. |
| **KRAV-06** Visa anmälda spelare | ✅ PASS | Unit: `GetPlayersAsync_PlayersRegistered_ReturnsPlayers`, `GetPlayersAsync_NoPlayersRegistered_ReturnsEmptyList`<br>Integration: `RegisterPlayer_ThenGetPlayers_PlayerIsInList` | Fungerade redan. Regressionstester inkl. kantfallet tom lista. |
| **KRAV-07** Lottning | ✅ PASS | Unit: `DrawMatchesAsync_InvalidPlayerCount_ThrowsInvalidOperationException` (6, 7, 9), `DrawMatchesAsync_ValidPlayerCount_ReturnsHalfAsManyMatches` (8, 10, 16), `DrawMatchesAsync_ValidPlayerCount_EachPlayerAppearsExactlyOnce` (8, 10, 16)<br>Integration: `DrawMatches_NoPlayersRegistered_ReturnsBadRequest` | Gav 500 (ej implementerad). Byggd med TDD i tre varv (PR #10). Färre än 8 eller ojämnt antal ger 400. Gränsvärden 7/8 och 9 (ojämnt). |

## Sammanfattning

| | Antal |
|---|---|
| Krav som uppfyller acceptanskriterierna | 7 av 7 |
| Buggar hittade och åtgärdade | 3 (KRAV-01, KRAV-04, KRAV-07) |
| Saknad funktionalitet som byggts | 1 (KRAV-05) + lottningen i KRAV-07 |
| Automatiska tester | 26 av 26 gröna |

## Kvarstående risker

- **Ingen unik spärr i databasen** på (`TournamentId`, `PlayerId`). Dubbelanmälan stoppas bara i servicen. Låg risk så länge all anmälan går via API:t.
- **KRAV-05 är bara verifierat med enhetstester.** Inget integrationstest eller manuellt test med 17 riktiga spelare.
- **Integrationstesterna kör mot SQLite**, inte SQL Server. Ett fåtal databasspecifika skillnader kan finnas.

## Bedömning

**Systemet godkänns.**

Alla sju krav är uppfyllda och verifierade med automatiska tester. Alla tester är gröna. De buggar som hittades (dubblett-e-post, dubbelanmälan och lottning som gav 500) är åtgärdade, retestade och skyddade av tester så att de inte kommer tillbaka.

Kvarstående risker är låga och påverkar inte kraven. De är förbättringsförslag inför nästa version, inte blockerande fel.