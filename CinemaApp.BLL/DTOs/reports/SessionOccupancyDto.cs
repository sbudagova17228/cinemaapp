namespace CinemaApp.BLL.DTOs.Reports;

public class SessionOccupancyDto
{
    public int SessionId { get; set; }
    public string MovieTitle { get; set; } = "";
    public int Hall { get; set; }
    public DateTime StartTime { get; set; }
    public int SoldCount { get; set; }
    public int Capacity { get; set; } = 40;
    public decimal OccupancyPercent { get; set; }
}