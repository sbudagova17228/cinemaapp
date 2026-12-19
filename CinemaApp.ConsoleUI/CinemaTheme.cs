using System.Globalization;
using System.Text;
using Spectre.Console;

namespace CinemaApp.ConsoleUI;

public static class CinemaTheme
{
    public const string Gold = "gold1";
    public const string Red = "red";
    public const string HotPink = "hotpink";
    public const string Cream = "wheat1";
    public const string Cyan = "turquoise2";
    public const string Muted = "grey70";

    private const string CurtainRed = "#8a0c20";
    private const string CurtainHighlight = "#c81935";

    public static void ApplyBackground()
    {
        // Resets terminal color before wiping the previous screen so no red floods the center
        Console.ResetColor();
        Console.Clear();
    }

    private static Markup BuildGlowingCinemaTitle()
    {
        // Solid block pattern for CINEMA (each row is 55 chars)
        string[] raw =
        {
            " #####   ######  ##    ##  #######  ##     ##    ####  ",
            "##   ##    ##    ###   ##  ##       ###   ###   ##  ## ",
            "##         ##    ####  ##  ######   #### ####  ##    ##",
            "##         ##    ## ## ##  ##       ## ### ##  ########",
            "##   ##    ##    ##  ####  ##       ##  #  ##  ##    ##",
            " #####   ######  ##   ###  #######  ##     ##  ##    ##"
        };

        int height = raw.Length;
        int width = raw[0].Length;
        int outHeight = height + 1; // +1 row for bottom shadow
        int outWidth = width + 1;   // +1 col for right shadow

        var sb = new StringBuilder();

        for (int r = 0; r < outHeight; r++)
        {
            for (int c = 0; c < outWidth; c++)
            {
                bool isFace = r < height && c < width && raw[r][c] == '#';
                bool isShadow = r > 0 && c > 0 && r - 1 < height && c - 1 < width && raw[r - 1][c - 1] == '#';

                if (isFace)
                    sb.Append($"[{Gold}]█[/]");
                else if (isShadow)
                    sb.Append("[darkorange3]▓[/]");
                else
                    sb.Append(' ');
            }

            if (r < outHeight - 1)
                sb.AppendLine();
        }

        return new Markup(sb.ToString());
    }

    public static void ShowHeader(string subtitle = "THE GRAND LOBBY")
    {
        ApplyBackground();

        // Top scalloped velvet curtain border with stars
        string valanceTop =
            $"[{CurtainHighlight} on {CurtainRed}]" +
            "▄█▀█▄ ★ ▄█▀█▄ ★ ▄█▀█▄ ★ ▄█▀█▄ ★ ▄█▀█▄ ★ ▄█▀█▄ ★ ▄█▀█▄ ★ ▄█▀█▄" +
            "[/]";

        string valanceDrop =
            $"[{Gold} on {CurtainRed}]" +
            "  ╭───╮   ╭───╮   ╭───╮   ╭───╮   ╭───╮   ╭───╮   ╭───╮   ╭───╮  " +
            "[/]";

        AnsiConsole.Write(Align.Center(new Markup(valanceTop)));
        AnsiConsole.Write(Align.Center(new Markup(valanceDrop)));

        // Solid yellow CINEMA title with corner shadow and extra top/bottom space
        var marquee = new Panel(Align.Center(BuildGlowingCinemaTitle()))
        {
            Border = BoxBorder.Double,
            BorderStyle = new Style(Color.Gold1, new Color(42, 5, 11), Decoration.Bold),
            Padding = new Padding(2, 2),
            Expand = true
        };

        // Longer curved velvet curtains framing both edges (13 lines to match marquee height)
        var stage = new Grid()
            .Expand()
            .AddColumn(new GridColumn().Width(9).PadLeft(0).PadRight(0))
            .AddColumn(new GridColumn().PadLeft(1).PadRight(1))
            .AddColumn(new GridColumn().Width(9).PadLeft(0).PadRight(0));

        string leftCurtain = string.Join("\n", new[]
        {
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓▓▓╮ [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓▓▓│ [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓▓╯  [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓▓│  [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓╯   [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓╰    [/]",
            $"[{Gold} on {CurtainRed}]═══◈     [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓╮     [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓╲    [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓╲   [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓▓╲  [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓▓▓╲ [/]",
            $"[{CurtainHighlight} on {CurtainRed}]▓▓▓▓▓▓▓▓ [/]"
        });

        string rightCurtain = string.Join("\n", new[]
        {
            $"[{CurtainHighlight} on {CurtainRed}] ╭▓▓▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}] │▓▓▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}]  ╰▓▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}]  │▓▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}]   ╰▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}]    ╯▓▓▓▓[/]",
            $"[{Gold} on {CurtainRed}]     ◈═══[/]",
            $"[{CurtainHighlight} on {CurtainRed}]     ╭▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}]    ╱▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}]   ╱▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}]  ╱▓▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}] ╱▓▓▓▓▓▓▓[/]",
            $"[{CurtainHighlight} on {CurtainRed}] ▓▓▓▓▓▓▓▓[/]"
        });

        stage.AddRow(
            new Markup(leftCurtain),
            marquee,
            new Markup(rightCurtain));

        AnsiConsole.Write(stage);
        AnsiConsole.WriteLine();

        // Neon pill badges centered underneath
        var badges = new Markup(
            $"[bold black on {Cyan}]  ✦ POPCORN READY  [/]   " +
            $"[bold white on {HotPink}]  ♥ VELVET SEATS  [/]   " +
            $"[bold black on {Gold}]  ★ {Markup.Escape(subtitle.ToUpper())} ★  [/]");

        AnsiConsole.Write(Align.Center(badges));
        AnsiConsole.WriteLine();

        // Full-width red & gold bottom frame divider
        AnsiConsole.Write(
            new Rule($"[bold {Gold}]★[/] [bold springgreen2]●[/] [bold {HotPink}]✦[/] [bold {Gold}]★[/] [bold {HotPink}]✦[/] [bold springgreen2]●[/] [bold {Gold}]★[/]")
                .RuleStyle(new Style(Color.Red, decoration: Decoration.Bold))
                .Centered());

        AnsiConsole.WriteLine();
    }

    public static void ShowError(string message)
    {
        var panel = new Panel(
            $"[bold white on {CurtainRed}]  ✖ BOX OFFICE ALERT  [/]\n\n" +
            $"[{Cream}]{Markup.Escape(message)}[/]")
        {
            Border = BoxBorder.Heavy,
            BorderStyle = new Style(Color.Red, new Color(42, 5, 11)),
            Padding = new Padding(2, 0),
            Expand = true
        };
        AnsiConsole.Write(panel);
    }

    public static void ShowSuccess(string message)
    {
        var panel = new Panel(
            $"[bold black on springgreen2]  ★ BRAVO!  [/]\n\n" +
            $"[{Cream}]{Markup.Escape(message)}[/]")
        {
            Border = BoxBorder.Double,
            BorderStyle = new Style(Color.SpringGreen2, new Color(42, 5, 11)),
            Padding = new Padding(2, 0),
            Expand = true
        };
        AnsiConsole.Write(panel);
    }

    public static void ShowTicketStub(
        int ticketId,
        string movieTitle,
        int hall,
        DateTime startTime,
        int row,
        int seat,
        string customerName,
        decimal price)
    {
        var content =
            $"[bold black on {Gold}]  ADMIT ONE • VIP CIRCUS PASS  [/]\n\n" +
            $"[{Cyan}]Ticket:[/]   [bold white]#{ticketId}[/]\n" +
            $"[{Cyan}]Movie:[/]    [bold {Gold}]{Markup.Escape(movieTitle)}[/]\n" +
            $"[{Cyan}]Hall:[/]     [{Cream}]Hall {hall}  •  Row {row}, Seat {seat}[/]\n" +
            $"[{Cyan}]Showtime:[/] [{Cream}]{startTime:dd.MM.yyyy HH:mm}[/]\n" +
            $"[{Cyan}]Guest:[/]    [{Cream}]{Markup.Escape(customerName)}[/]\n" +
            $"[{Cyan}]Price:[/]    [bold black on {Cyan}]  {price:0.00} AZN  [/]";

        var stub = new Panel(content)
        {
            Header = new PanelHeader($"[{Gold} bold] 🎟️  OFFICIAL TICKET STUB  🎟️ [/]"),
            Border = BoxBorder.Double,
            BorderStyle = new Style(Color.Gold1, new Color(42, 5, 11), Decoration.Bold),
            Padding = new Padding(3, 1),
            Expand = true
        };

        AnsiConsole.Write(stub);
    }

    public static void DrawSeatMap(
        string movieTitle,
        int hall,
        DateTime startTime,
        HashSet<(int Row, int Seat)> soldSeats)
    {
        int freeSeats = 40 - soldSeats.Count;

        var infoBar = new Markup(
            $"[bold black on {Gold}]  {Markup.Escape(movieTitle.ToUpper())}  [/] " +
            $"[bold white on {CurtainRed}]  HALL {hall}  [/] " +
            $"[bold black on {Cyan}]  {startTime:dd.MM.yyyy HH:mm}  [/] " +
            $"[bold black on springgreen2]  {freeSeats} FREE  [/] " +
            $"[bold white on red]  {soldSeats.Count} SOLD  [/]");

        AnsiConsole.Write(Align.Center(infoBar));
        AnsiConsole.WriteLine();

        // Curved glowing cinema screen arc
        AnsiConsole.Write(Align.Center(new Markup($"[bold {Gold}]╭──────────────────────────────────────────────╮[/]")));
        AnsiConsole.Write(Align.Center(new Markup($"[bold black on {Gold}]           ✨   S C R E E N   ✨              [/]")));
        AnsiConsole.Write(Align.Center(new Markup($"[bold {Gold}]╰──────────────────────────────────────────────╯[/]")));
        AnsiConsole.WriteLine();

        // Full-width colorful 5x8 seat grid framed in red
        var grid = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Red)
            .Expand()
            .AddColumn(new TableColumn($"[bold {Gold}]ROW[/]").Centered());

        for (int seat = 1; seat <= 8; seat++)
        {
            grid.AddColumn(new TableColumn($"[bold {Cyan}]{seat}[/]").Centered());
        }

        for (int row = 1; row <= 5; row++)
        {
            var cells = new List<string> { $"[bold black on {Gold}] R{row} [/]" };

            for (int seat = 1; seat <= 8; seat++)
            {
                if (soldSeats.Contains((row, seat)))
                    cells.Add($"[bold white on red] XX [/]");
                else
                    cells.Add($"[bold black on springgreen2]    [/]");
            }

            grid.AddRow(cells.ToArray());
        }

        AnsiConsole.Write(grid);
        AnsiConsole.WriteLine();

        AnsiConsole.Write(Align.Center(new Markup(
            $"[bold black on springgreen2]    [/] [{Cream}]Free seat[/]     " +
            $"[bold white on red] XX [/] [{Cream}]Taken seat[/]     " +
            $"[bold {Gold}]Hall {hall} • 5 rows × 8 seats[/]")));
        AnsiConsole.WriteLine();
    }

    public static void Pause()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Markup($"[{Muted}]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    public static string AskMenu(string title, params string[] options)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[bold {Gold}]{Markup.Escape(title)}[/]")
                .HighlightStyle(new Style(Color.Black, Color.Gold1, Decoration.Bold))
                .AddChoices(options));
    }

    public static bool Confirm(string question)
    {
        return AnsiConsole.Confirm($"[bold {HotPink}]{Markup.Escape(question)}[/]", false);
    }

    public static string AskText(string label)
    {
        return AnsiConsole.Prompt(
            new TextPrompt<string>($"[{Cream}]{Markup.Escape(label)}:[/]")
                .AllowEmpty());
    }

    public static int AskInt(string label)
    {
        return AnsiConsole.Prompt(
            new TextPrompt<int>($"[{Cream}]{Markup.Escape(label)}:[/]")
                .ValidationErrorMessage($"[{Red}]Numbers only! Enter a whole number.[/]"));
    }

    public static decimal AskDecimal(string label)
    {
        while (true)
        {
            string input = AskText(label).Replace(',', '.');
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                return value;

            AnsiConsole.MarkupLine($"[{Red}]Invalid price. Try something like 9.50.[/]");
        }
    }

    public static DateTime AskDateTime(string label)
    {
        while (true)
        {
            string input = AskText($"{label} (dd.MM.yyyy HH:mm)");
            if (DateTime.TryParseExact(
                    input.Trim(),
                    "dd.MM.yyyy HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime result))
            {
                return result;
            }

            AnsiConsole.MarkupLine($"[{Red}]Use format dd.MM.yyyy HH:mm (e.g., 20.12.2026 18:30).[/]");
        }
    }
}