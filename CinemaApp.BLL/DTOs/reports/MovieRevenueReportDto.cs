namespace CinemaApp.BLL.DTOs.Reports;

public class MovieRevenueReportDto
{
    public List<MovieRevenueRowDto> Movies { get; set; } = new();
    public decimal TotalRevenue { get; set; }
}