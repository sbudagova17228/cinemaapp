# CinemaApp — Grand Cinema Box Office

A 3-tier .NET Console application for managing a cinema box office: movies, showtimes, hall seat maps, ticket sales/returns, and revenue/occupancy reports. Built with `Spectre.Console` for a cinema UI.

## Architecture

The solution (`CinemaApp.slnx`) strictly follows N-tier separation:

- `CinemaApp.DAL` — Domain models (`Movie`, `Session`, `Ticket`, `Hall`, `AgeLimit`), generic `IRepository<T>`, shared `TextFileRepository<T>`, `InMemory*Repository` (static lists), and `File*Repository` (pipe-delimited `.txt` files using `InvariantCulture`).
- `CinemaApp.BLL` — DTOs (`MovieDto`, `SessionDto`, `TicketDto`, `MovieRevenueReportDto`, `MovieRevenueRowDto`, `SessionOccupancyDto`), `StorageType` enum (`InMemory`, `File`), `CinemaAppFactory`, `CinemaAppServices`, and services (`MovieService`, `SessionService`, `TicketService`, `ReportService`) enforcing all 16 business rules with zero `Console` calls.
- `CinemaApp.ConsoleUI` — Presentation layer using `Spectre.Console` (`CinemaTheme`, `MoviesUI`, `SessionsUI`, `BoxOfficeUI`, `ReportsUI`, `Program.cs`). References only `CinemaApp.BLL` (no `using CinemaApp.DAL`).

### Notes on Changes
- `Genre` as `string`: `Movie.Genre` is stored as a validated non-empty string instead of an enum so genres such as `Action`, `SciFi`, `Horror`, `Comedy`, and `Animation` can be added directly without enum mismatches.
- `sample-data/`:** Includes 10 global movies, 8 upcoming sessions, and 14 pre-sold tickets in `movies.txt`, `sessions.txt`, and `tickets.txt`.

## How to Run

1. Copy the sample data files into your Documents folder (if you want pre-loaded movies, sessions, and tickets):
   - **macOS / Linux:**
     ```bash
     mkdir -p ~/Documents/CinemaApp && cp sample-data/*.txt ~/Documents/CinemaApp/
     ```
   - **Windows (PowerShell):**
     ```powershell
     New-Item -ItemType Directory -Force "$HOME\Documents\CinemaApp" | Out-Null
     Copy-Item sample-data\*.txt "$HOME\Documents\CinemaApp\"
     ```
2. Run the console app from the repository root:
   ```bash
   dotnet run --project CinemaApp.ConsoleUI

