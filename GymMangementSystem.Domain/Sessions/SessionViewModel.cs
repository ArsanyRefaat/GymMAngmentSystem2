namespace GymMangementSystem.Domain.Sessions;

public class SessionViewModel
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;
    public string TrainerName { get; set; } = null!;

    public string CategoryName { get; set; } = null!;

    public int Capacity { get; set; }

    public int AvailableSpots { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int AvalibleSpots { get; set; }

    public string DateDisplay => StartDate.ToString("MMM dd, yyyy");
    public string TimeRangeDisplay => $"{StartDate.ToString("hh:mm tt")} - {EndDate.ToString("hh:mm tt")}";

    public TimeSpan Duration=> EndDate - StartDate;

    public string Status
    {
        get
        {
             if (StartDate > DateTime.Now)
                return "Upcoming";
            else if (EndDate < DateTime.Now)
                return "Completed";
            
                return "Ongoing";
        }
    }

}
