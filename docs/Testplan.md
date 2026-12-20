# Test Plan – Snooker Tournament API

- **Project:** Snooker Tournament API (ASP.NET Core Web API, .NET 8)
- **Author:** Ninnie Dahlström
- **Date:** 2026-12-20
- **Requirements:** KRAV-01 – KRAV-07

---

## 1. Purpose and Scope

### Purpose

The purpose of testing is to verify that the Snooker Tournament API fulfils requirements KRAV-01 to KRAV-07, and to find and fix defects in the existing starter project.

The starter project contains intentionally broken and unfinished business rules. Testing shall:

- verify that existing functionality works as intended (KRAV-02, KRAV-03, KRAV-06)
- find and fix defects using test-driven development (KRAV-01, KRAV-04)
- drive the implementation of missing functionality using TDD (KRAV-05, KRAV-07)
- protect all requirements with automated regression tests

### In scope

| Requirement | Description | Endpoint |
|---|---|---|
| KRAV-01 | Register a player with a unique e-mail | `POST /api/players` |
| KRAV-02 | Get all players and a player by id | `GET /api/players`, `GET /api/players/{id}` |
| KRAV-03 | Register a player for a tournament | `POST /api/tournaments/{id}/registrations` |
| KRAV-04 | Prevent duplicate registration | `POST /api/tournaments/{id}/registrations` |
| KRAV-05 | Maximum 16 participants per tournament | `POST /api/tournaments/{id}/registrations` |
| KRAV-06 | Get registered players of a tournament | `GET /api/tournaments/{id}/players` |
| KRAV-07 | Draw matches (at least 8 players, even number) | `POST /api/tournaments/{id}/draw` |

### Out of scope

- Performance and load testing
- Security testing (authentication and authorization are not part of the requirements)
- User interface (the system is an API only)
- Entity Framework Core and SQL Server themselves (third-party code)
- VG requirement KRAV-VG01 (notifications)

---

## 2. Test Objects

| Test object | What is tested |
|---|---|
| `PlayerService` | Player registration with unique e-mail, get all players, get player by id |
| `TournamentService` | Registration rules (player exists, no duplicates, max 16), registered players, draw |
| `PlayersController` · `TournamentsController` | Correct HTTP status codes (`200`, `201`, `400`, `404`, `409`) |
| The Web API as a whole | The full chain HTTP → Controller → Service → Repository → EF Core → database |

---

## 3. Test Levels

| Level | Tools | What is tested |
|---|---|---|
| **Unit tests** | xUnit, Moq | Business rules in the service layer. Repositories are mocked, so no database is used |
| **Integration tests** | WebApplicationFactory, HttpClient, SQLite in-memory | The full chain: HTTP → Controller → Service → Repository → EF Core → database |
| **Manual tests** | `.http` file, Swagger | Exploratory testing and retesting of fixed defects against SQL Server |

### Approach

Requirements that were broken or missing (KRAV-01, 04, 05, 07) are developed with **Red → Green → Refactor**:

1. Write a test for the requirement and see it fail (RED)
2. Write the minimum code to make it pass (GREEN)
3. Clean up the code while the tests stay green (REFACTOR)

RED and GREEN are committed separately, so the Git history shows that the test was written first.

Test design techniques:

- **Equivalence partitioning:** e.g. registration with an existing player, a non-existing player and an already registered player
- **Boundary value analysis:** KRAV-05 with 15 registered (accepted) and 16 registered (full). KRAV-07 with 7 players (rejected), 8 players (accepted) and 9 players (odd, rejected)
- **Regression testing:** tests for requirements that already worked (KRAV-02, 03, 06), so that later changes do not break them

All tests follow **Arrange – Act – Assert** and are named `Method_Scenario_ExpectedResult`. `[Theory]` with `[InlineData]` is used to test several values with the same test.

---

## 4. Test Environment

| Item | Value |
|---|---|
| Operating system | Windows 11 |
| IDE | Visual Studio 2022 |
| Framework | .NET 8, ASP.NET Core Web API |
| Database (application) | SQL Server on `localhost`, database `SnookerMatchDb` |
| Database (integration tests) | SQLite in-memory, reset before each test |
| Test framework | xUnit |
| Mocking | Moq |
| Integration testing | `Microsoft.AspNetCore.Mvc.Testing` (WebApplicationFactory) |
| Manual testing | `SnookerTournamentAPI.http`, Swagger |
| Version control | Git and GitHub, one branch and pull request per step |

---

## 5. Test Cases

| ID | Requirement | Test case | Expected result | Level |
|---|---|---|---|---|
| TC-01 | KRAV-01 | Register a player with a new e-mail | Player is saved, `201 Created` | Unit + Integration |
| TC-02 | KRAV-01 | Register a player with an e-mail that already exists | `409 Conflict` | Unit + Integration |
| TC-03 | KRAV-02 | Get all players | All players returned, `200` | Unit |
| TC-04 | KRAV-02 | Get a player with an existing id | The player, `200` | Unit |
| TC-05 | KRAV-02 | Get a player with a non-existing id | `404 Not Found` | Unit + Manual |
| TC-06 | KRAV-03 | Register an existing player for a tournament | `200`, player is in the list | Unit + Integration |
| TC-07 | KRAV-03 | Register a non-existing player | `404 Not Found` | Unit + Integration |
| TC-08 | KRAV-04 | Register the same player twice | `409 Conflict` | Unit + Manual |
| TC-09 | KRAV-05 | Register a player when 15 are registered | `200` (boundary) | Unit |
| TC-10 | KRAV-05 | Register a player when 16 are registered | `409 Conflict` (boundary) | Unit |
| TC-11 | KRAV-06 | Get registered players | List of registered players | Unit + Integration |
| TC-12 | KRAV-06 | Get registered players when none are registered | Empty list | Unit |
| TC-13 | KRAV-07 | Draw with 6, 7 or 9 players | `400 Bad Request` | Unit |
| TC-14 | KRAV-07 | Draw with no players | `400 Bad Request` | Integration |
| TC-15 | KRAV-07 | Draw with 8, 10 or 16 players | Half as many matches as players | Unit |
| TC-16 | KRAV-07 | Draw with 8, 10 or 16 players | Every player appears exactly once | Unit |

---

## 6. Test Data

- **Unit tests** create their own data in each test (players, registrations) and return it from mocked repositories. No database is used
- **Integration tests** create their own data through the API, e.g. `POST /api/players`, in a SQLite in-memory database that is reset before each test. They can be run repeatedly with the same result and do not depend on each other
- **Seed data** in `SnookerMatchDb` (the tournament Karlstad Snooker Open and nine players) is only used for manual testing in Swagger and the `.http` file. The automated tests do not depend on it

---

## 7. Risks

| Risk | Impact | Mitigation |
|---|---|---|
| Integration tests change the real database `SnookerMatchDb` | High | `TestWebApplicationFactory` replaces SQL Server with SQLite in-memory |
| Tests affect each other through shared data | Medium | The test database is reset before each test |
| SQLite behaves differently from SQL Server | Low | Manual retesting against SQL Server with the `.http` file |
| Random draw makes tests unpredictable | Medium | Tests check rules (number of matches, every player once), not the exact pairing |
| Duplicate registration is only stopped in the service, not in the database | Low | Covered by unit test; a unique index is suggested as a future improvement |
| KRAV-05 cannot be tested manually, since seed data has only nine players | Low | Covered by unit tests with boundary values 15 and 16 |

---

## 8. Acceptance Criteria

The system can be accepted when:

- All requirements KRAV-01 to KRAV-07 are covered by at least one automated test
- All automated tests pass (green)
- All found defects are fixed, retested and protected by a regression test
- No known critical or high severity defects remain open
- Results are documented in [Acceptansbedömning](Acceptansbedomning.md) and defects in [Felrapport](Felrapport.md)

**Status:** All acceptance criteria are met. 26 of 26 tests pass (21 unit tests and 5 integration tests). 
