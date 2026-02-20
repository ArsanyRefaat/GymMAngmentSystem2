namespace GymMangementSystem.Domain.ViewModels.Members;

public class ListViewMembers
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public string? Photo{ get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; }=null!;

    public string Gender { get; set; }=null!;
}
