using CinemaApp.BLL;
using CinemaApp.BLL.DTOs;
using Spectre.Console;

namespace CinemaApp.ConsoleUI;

public static class MoviesUI
{
    public static void ShowMenu(CinemaAppServices services)
    {
        while (true)
        {
            CinemaTheme.ShowHeader("Movies");

            string choice = CinemaTheme.AskMenu(
                "Movies Menu:",
                "1. List All Movies",
                "2. Add Movie",
                "3. Update Movie",
                "4. Delete Movie",
                "5. Search Movie by Title",
                "0. Back to Lobby");

            try
            {
                switch (choice[0])
                {
                    case '1':
                        ListMovies(services.Movies.GetAll(), "All Movies");
                        CinemaTheme.Pause();
                        break;
                    case '2':
                        AddMovie(services);
                        break;
                    case '3':
                        UpdateMovie(services);
                        break;
                    case '4':
                        DeleteMovie(services);
                        break;
                    case '5':
                        SearchMovies(services);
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

    public static void ListMovies(List<MovieDto> movies, string heading)
    {
        if (movies.Count == 0)
        {
            AnsiConsole.MarkupLine($"[{CinemaTheme.Muted}]No movies found.[/]");
            return;
        }

        var table = new Table()
            .Title($"[bold black on gold1]  {Markup.Escape(heading.ToUpper())}  [/]")
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Red)
            .AddColumn($"[{CinemaTheme.Gold}]ID[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Title[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Genre[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Duration[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Age Limit[/]");

        foreach (MovieDto m in movies)
        {
            string ageColor = m.AgeLimit >= 16 ? "bold white on red"
                            : m.AgeLimit >= 12 ? "bold black on gold1"
                            : "bold black on springgreen2";

            table.AddRow(
                m.Id.ToString(),
                $"[bold wheat1]{Markup.Escape(m.Title)}[/]",
                $"[turquoise2]{Markup.Escape(m.Genre)}[/]",
                $"{m.DurationMinutes} min",
                $"[{ageColor}] {m.AgeLimit}+ [/]");
        }

        AnsiConsole.Write(table);
    }

    private static void AddMovie(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Add Movie");

        string title = CinemaTheme.AskText("Title");
        string genre = CinemaTheme.AskText("Genre (must match your Genre enum)");
        int duration = CinemaTheme.AskInt("Duration (30-300 min)");
        int ageLimit = CinemaTheme.AskInt("Age limit (0, 6, 12, 16, 18)");

        services.Movies.Add(new MovieDto
        {
            Title = title,
            Genre = genre,
            DurationMinutes = duration,
            AgeLimit = ageLimit
        });

        CinemaTheme.ShowSuccess($"'{title}' added to the billboard!");
        CinemaTheme.Pause();
    }

    private static void UpdateMovie(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Update Movie");
        ListMovies(services.Movies.GetAll(), "Movies");

        int id = CinemaTheme.AskInt("Enter Movie ID to update");
        MovieDto? existing = services.Movies.GetById(id);
        if (existing is null)
            throw new ArgumentException($"Movie #{id} not found.");

        AnsiConsole.MarkupLine($"[{CinemaTheme.Muted}]Updating: {Markup.Escape(existing.Title)}[/]");
        string title = CinemaTheme.AskText("New Title");
        string genre = CinemaTheme.AskText("New Genre");
        int duration = CinemaTheme.AskInt("New Duration (30-300 min)");
        int ageLimit = CinemaTheme.AskInt("New Age limit (0, 6, 12, 16, 18)");

        services.Movies.Update(new MovieDto
        {
            Id = id,
            Title = title,
            Genre = genre,
            DurationMinutes = duration,
            AgeLimit = ageLimit
        });

        CinemaTheme.ShowSuccess($"Movie #{id} updated!");
        CinemaTheme.Pause();
    }

    private static void DeleteMovie(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Delete Movie");
        ListMovies(services.Movies.GetAll(), "Movies");

        int id = CinemaTheme.AskInt("Enter Movie ID to delete");
        services.Movies.Delete(id);

        CinemaTheme.ShowSuccess($"Movie #{id} removed.");
        CinemaTheme.Pause();
    }

    private static void SearchMovies(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Search Movies");
        string query = CinemaTheme.AskText("Search text");
        List<MovieDto> results = services.Movies.SearchByTitle(query);
        ListMovies(results, $"Results for '{query}'");
        CinemaTheme.Pause();
    }
}