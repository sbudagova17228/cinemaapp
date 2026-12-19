using CinemaApp.BLL;
using CinemaApp.BLL.DTOs;
using Spectre.Console;

namespace CinemaApp.ConsoleUI;

public static class SessionsUI
{
    public static void ShowMenu(CinemaAppServices services)
    {
        while (true)
        {
            CinemaTheme.ShowHeader("Sessions");

            string choice = CinemaTheme.AskMenu(
                "Sessions Menu:",
                "1. List All Sessions",
                "2. Add Session",
                "3. Update Session",
                "4. Delete Session",
                "5. Today's Sessions",
                "0. Back to Lobby");

            try
            {
                switch (choice[0])
                {
                    case '1':
                        ListSessions(services.Sessions.GetAll(), "All Sessions");
                        CinemaTheme.Pause();
                        break;
                    case '2':
                        AddSession(services);
                        break;
                    case '3':
                        UpdateSession(services);
                        break;
                    case '4':
                        DeleteSession(services);
                        break;
                    case '5':
                        ListSessions(services.Sessions.GetTodaySessions(), "Today's Sessions");
                        CinemaTheme.Pause();
                        break;
                    case '0':
                        return;
                }
            }
            catch (ArgumentException ex)
            {
                CinemaTheme.ShowError(ex.Message);
                CinemaTheme.Pause();
            }
        }
    }

    public static void ListSessions(List<SessionDto> sessions, string heading)
    {
        if (sessions.Count == 0)
        {
            AnsiConsole.MarkupLine($"[{CinemaTheme.Muted}]No sessions found.[/]");
            return;
        }

        var table = new Table()
            .Title($"[bold black on turquoise2]  {Markup.Escape(heading.ToUpper())}  [/]")
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Gold1)
            .AddColumn($"[{CinemaTheme.Gold}]ID[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Movie[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Hall[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Time[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Price[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Seats[/]");

        foreach (SessionDto s in sessions)
        {
            string seatColor = s.SoldCount >= 35 ? "bold white on red"
                             : s.SoldCount >= 20 ? "bold black on gold1"
                             : "bold black on springgreen2";

            table.AddRow(
                s.Id.ToString(),
                $"[bold wheat1]{Markup.Escape(s.MovieTitle)}[/]",
                $"[hotpink]Hall {s.Hall}[/]",
                $"{s.StartTime:dd.MM.yyyy HH:mm}–{s.EndTime:HH:mm}",
                $"[turquoise2]{s.Price:0.00} AZN[/]",
                $"[{seatColor}] {s.SoldCount}/40 [/]");
        }

        AnsiConsole.Write(table);
    }

    private static void AddSession(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Add Session");
        MoviesUI.ListMovies(services.Movies.GetAll(), "Pick a Movie");

        int movieId = CinemaTheme.AskInt("Movie ID");
        int hall = CinemaTheme.AskInt("Hall (1-3)");
        DateTime startTime = CinemaTheme.AskDateTime("Start time");
        decimal price = CinemaTheme.AskDecimal("Ticket price (AZN)");

        services.Sessions.Add(new SessionDto
        {
            MovieId = movieId,
            Hall = hall,
            StartTime = startTime,
            Price = price
        });

        CinemaTheme.ShowSuccess("New session scheduled!");
        CinemaTheme.Pause();
    }

    private static void UpdateSession(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Update Session");
        ListSessions(services.Sessions.GetAll(), "Sessions");

        int id = CinemaTheme.AskInt("Enter Session ID to update");
        if (services.Sessions.GetById(id) is null)
            throw new ArgumentException($"Session #{id} not found.");

        MoviesUI.ListMovies(services.Movies.GetAll(), "Pick a Movie");
        int movieId = CinemaTheme.AskInt("New Movie ID");
        int hall = CinemaTheme.AskInt("New Hall (1-3)");
        DateTime startTime = CinemaTheme.AskDateTime("New Start time");
        decimal price = CinemaTheme.AskDecimal("New Ticket price (AZN)");

        services.Sessions.Update(new SessionDto
        {
            Id = id,
            MovieId = movieId,
            Hall = hall,
            StartTime = startTime,
            Price = price
        });

        CinemaTheme.ShowSuccess($"Session #{id} updated!");
        CinemaTheme.Pause();
    }

    private static void DeleteSession(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Delete Session");
        ListSessions(services.Sessions.GetAll(), "Sessions");

        int id = CinemaTheme.AskInt("Enter Session ID to delete");
        services.Sessions.Delete(id);

        CinemaTheme.ShowSuccess($"Session #{id} deleted.");
        CinemaTheme.Pause();
    }
}