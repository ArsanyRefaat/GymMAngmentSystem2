namespace GymManagementSystem.Domain.ViewModels.Trainers;

public class TrainerListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Speciality { get; set; } = null!;
}

