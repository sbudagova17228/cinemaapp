using CinemaApp.BLL;
using CinemaApp.BLL.DTOs;
using Spectre.Console;

namespace CinemaApp.ConsoleUI;

public static class BoxOfficeUI
{
    public static void ShowMenu(CinemaAppServices services)
    {
        while (true)
        {
            CinemaTheme.ShowHeader("Ticket Box Office");

            string choice = CinemaTheme.AskMenu(
                "What's happening at the ticket booth?",
                "1. View Seat Map",
                "2. Sell a Ticket",
                "3. Return a Ticket",
                "4. View Tickets for a Session",
                "0. Back to Lobby");

            try
            {
                switch (choice[0])
                {
                    case '1':
                        ShowSeatMapScreen(services);
                        break;
                    case '2':
                        SellTicket(services);
                        break;
                    case '3':
                        ReturnTicket(services);
                        break;
                    case '4':
                        ShowSessionTickets(services);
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

    private static SessionDto? PickSession(CinemaAppServices services)
    {
        List<SessionDto> sessions = services.Sessions.GetAll();
        if (sessions.Count == 0)
        {
            CinemaTheme.ShowError("No sessions scheduled yet! Add a movie and a session first.");
            CinemaTheme.Pause();
            return null;
        }

        var table = new Table()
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
            string seatColor = s.SoldCount >= 35 ? "red" : (s.SoldCount >= 20 ? "gold1" : "springgreen2");
            table.AddRow(
                s.Id.ToString(),
                Markup.Escape(s.MovieTitle),
                $"Hall {s.Hall}",
                $"{s.StartTime:dd.MM HH:mm}–{s.EndTime:HH:mm}",
                $"{s.Price:0.00} AZN",
                $"[{seatColor}]{s.SoldCount}/40[/]");
        }

        AnsiConsole.Write(table);
        int id = CinemaTheme.AskInt("Enter Session ID");
        SessionDto? selected = services.Sessions.GetById(id);

        if (selected is null)
            throw new ArgumentException($"Session #{id} doesn't exist.");

        return selected;
    }

    private static HashSet<(int Row, int Seat)> GetSoldSeatSet(CinemaAppServices services, int sessionId)
    {
        List<TicketDto> tickets = services.Tickets.GetForSession(sessionId);
        return tickets.Select(t => (t.Row, t.Seat)).ToHashSet();
    }

    private static void ShowSeatMapScreen(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Hall Seat Map");
        SessionDto? session = PickSession(services);
        if (session is null) return;

        CinemaTheme.ShowHeader($"Hall {session.Hall} — Seat Map");
        CinemaTheme.DrawSeatMap(
            session.MovieTitle,
            session.Hall,
            session.StartTime,
            GetSoldSeatSet(services, session.Id));

        CinemaTheme.Pause();
    }

    private static void SellTicket(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Sell a Ticket");
        SessionDto? session = PickSession(services);
        if (session is null) return;

        CinemaTheme.ShowHeader("Pick Your Throne");
        CinemaTheme.DrawSeatMap(
            session.MovieTitle,
            session.Hall,
            session.StartTime,
            GetSoldSeatSet(services, session.Id));

        int row = CinemaTheme.AskInt("Row (1-5)");
        int seat = CinemaTheme.AskInt("Seat (1-8)");
        string customerName = CinemaTheme.AskText("Customer Name");
        int customerAge = CinemaTheme.AskInt("Customer Age");

        TicketDto sold = services.Tickets.Sell(
            new TicketDto
            {
                SessionId = session.Id,
                Row = row,
                Seat = seat,
                CustomerName = customerName
            },
            customerAge);

        AnsiConsole.WriteLine();
        CinemaTheme.ShowTicketStub(
            sold.Id,
            session.MovieTitle,
            session.Hall,
            session.StartTime,
            sold.Row,
            sold.Seat,
            sold.CustomerName,
            sold.Price);

        CinemaTheme.Pause();
    }

    private static void ReturnTicket(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Return a Ticket");
        int ticketId = CinemaTheme.AskInt("Enter Ticket ID to refund");

        if (!CinemaTheme.Confirm($"Are you sure you want to return Ticket #{ticketId}?"))
        {
            AnsiConsole.MarkupLine($"[{CinemaTheme.Muted}]Refund cancelled — seat stays warm![/]");
            CinemaTheme.Pause();
            return;
        }

        services.Tickets.Return(ticketId);
        CinemaTheme.ShowSuccess($"Ticket #{ticketId} returned! The seat is free for a new guest.");
        CinemaTheme.Pause();
    }

    private static void ShowSessionTickets(CinemaAppServices services)
    {
        CinemaTheme.ShowHeader("Session Tickets");
        SessionDto? session = PickSession(services);
        if (session is null) return;

        List<TicketDto> tickets = services.Tickets.GetForSession(session.Id);
        if (tickets.Count == 0)
        {
            AnsiConsole.MarkupLine($"[{CinemaTheme.Muted}]No tickets sold for this session yet — front row is wide open![/]");
            CinemaTheme.Pause();
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Turquoise2)
            .AddColumn($"[{CinemaTheme.Gold}]Ticket ID[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Row[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Seat[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Customer[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Price[/]")
            .AddColumn($"[{CinemaTheme.Gold}]Sold At[/]");

        foreach (TicketDto t in tickets)
        {
            table.AddRow(
                $"#{t.Id}",
                t.Row.ToString(),
                t.Seat.ToString(),
                Markup.Escape(t.CustomerName),
                $"{t.Price:0.00} AZN",
                t.SoldAt.ToString("dd.MM.yyyy HH:mm"));
        }

        AnsiConsole.Write(table);
        CinemaTheme.Pause();
    }
}