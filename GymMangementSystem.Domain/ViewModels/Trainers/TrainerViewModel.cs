namespace GymMangementSystem.Domain.ViewModels.Trainers;

public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string Specialization { get; set; } = string.Empty;
    public int TotalSessions { get; set; }
    public int ActiveSessions { get; set; }
}