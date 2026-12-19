using System.Text;
using CinemaApp.BLL;
using CinemaApp.BLL.DTOs.Reports;
using Spectre.Console;

namespace CinemaApp.ConsoleUI;

public static class ReportsUI
{
    public static void ShowMenu(CinemaAppServices services)
    {
        while (true)
        {
            CinemaTheme.ShowHeader("Reports");

            string choice = CinemaTheme.AskMenu(
                "Reports Menu:",
                "1. Revenue by Movie (+ Chart)",
                "2. Session Occupancy",
                "3. Export Revenue Report to TXT (Bonus)",
                "0. Back to Lobby");

            try
            {
                switch (choice[0])
                {
                    case '1':
                        ShowRevenue(services);
                        break;
                    case '2':
                        ShowOccupancy(services);
                        break;
                    case '3':
                        ExportRevenueReport(services);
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

    private static void ShowRevenue(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Revenue by Movie");
        MovieRevenueReportDto report = services.Reports.GetMovieRevenue();

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Gold1)
            .AddColumn($"[{CinemaTheme.Gold}]Movie[/]")
            .AddColumn(new TableColumn($"[{CinemaTheme.Gold}]Tickets[/]").RightAligned())
            .AddColumn(new TableColumn($"[{CinemaTheme.Gold}]Revenue[/]").RightAligned());

        foreach (MovieRevenueRowDto row in report.Movies)
        {
            table.AddRow(
                Markup.Escape(row.MovieTitle),
                row.TicketsSold.ToString(),
                $"[turquoise2]{row.Revenue:0.00} AZN[/]");
        }

        table.AddEmptyRow();
        table.AddRow(
            "[bold black on gold1] TOTAL [/]",
            $"[bold]{report.Movies.Sum(m => m.TicketsSold)}[/]",
            $"[bold black on springgreen2] {report.TotalRevenue:0.00} AZN [/]");

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();

        // Colorful Spectre.Console BarChart (Bonus!)
        if (report.Movies.Any(m => m.Revenue > 0))
        {
            Color[] palette = { Color.HotPink, Color.Turquoise2, Color.Gold1, Color.SpringGreen2, Color.Red };
            var chart = new BarChart()
                .Width(60)
                .Label($"[{CinemaTheme.Gold} bold]REVENUE CHART (AZN)[/]")
                .CenterLabel();

            for (int i = 0; i < report.Movies.Count; i++)
            {
                MovieRevenueRowDto row = report.Movies[i];
                if (row.Revenue > 0)
                    chart.AddItem(row.MovieTitle, (double)row.Revenue, palette[i % palette.Length]);
            }

            AnsiConsole.Write(chart);
        }

        CinemaTheme.Pause();
    }

    private static void ShowOccupancy(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Session Occupancy");
        List<SessionOccupancyDto> items = services.Reports.GetSessionOccupancy();

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Turquoise2)
            .AddColumn($"[{CinemaTheme.Gold}]Movie[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Time[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Hall[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Sold[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Occupancy[/]");

        foreach (SessionOccupancyDto item in items)
        {
            string color = item.OccupancyPercent >= 70 ? "springgreen2"
                         : item.OccupancyPercent >= 30 ? "gold1"
                         : "red";

            table.AddRow(
                Markup.Escape(item.MovieTitle),
                $"{item.StartTime:dd.MM HH:mm}",
                $"Hall {item.Hall}",
                $"{item.SoldCount}/{item.Capacity}",
                $"[{color} bold]{item.OccupancyPercent:0}%[/]");
        }

        AnsiConsole.Write(table);
        CinemaTheme.Pause();
    }

    private static void ExportRevenueReport(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Export Report");
        MovieRevenueReportDto report = services.Reports.GetMovieRevenue();

        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);

        string fileName = $"report-{DateTime.Now:yyyy-MM-dd}.txt";
        string fullPath = Path.Combine(folder, fileName);

        var sb = new StringBuilder();
        sb.AppendLine($"CINEMA REVENUE REPORT ({DateTime.Now:dd.MM.yyyy HH:mm})");
        sb.AppendLine(new string('=', 48));
        foreach (MovieRevenueRowDto row in report.Movies)
        {
            sb.AppendLine($"{row.MovieTitle,-25} {row.TicketsSold,4} tickets  {row.Revenue,8:0.00} AZN");
        }
        sb.AppendLine(new string('-', 48));
        sb.AppendLine($"{"TOTAL",-25} {report.Movies.Sum(m => m.TicketsSold),4} tickets  {report.TotalRevenue,8:0.00} AZN");

        File.WriteAllText(fullPath, sb.ToString());
        CinemaTheme.ShowSuccess($"Saved to:\n{fullPath}");
        CinemaTheme.Pause();
    }
}