using CinemaApp.BLL;
using CinemaApp.ConsoleUI;
using Spectre.Console;

CinemaAppServices services = CinemaAppFactory.Create(StorageType.File);

while (true)
{
    CinemaTheme.ShowHeader("Main Lobby");

    string choice = CinemaTheme.AskMenu(
        "Choose a section (↑/↓ arrows and Enter):",
        "1. Movies",
        "2. Sessions",
        "3. Ticket Box Office",
        "4. Reports",
        "0. Exit");

    try
    {
        switch (choice[0])
        {
            
            case '1':
                MoviesUI.ShowMenu(services);
                break;
            case '2':
                SessionsUI.ShowMenu(services);
                break;
            case '3':
                BoxOfficeUI.ShowMenu(services);
                break;
            case '4':
                ReportsUI.ShowMenu(services);
                break;
            case '0':
                AnsiConsole.MarkupLine("[bold black on gold1]  ★ Thanks for visiting Grand Circus Cinema! Goodnight! ★  [/]");
                Console.ResetColor();
                return;
        }
    }
    catch (ArgumentException ex)
    {
        CinemaTheme.ShowError(ex.Message);
        CinemaTheme.Pause();
    }
}