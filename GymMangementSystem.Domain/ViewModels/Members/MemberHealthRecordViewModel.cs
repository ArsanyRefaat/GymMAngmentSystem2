namespace GymMangementSystem.Domain.ViewModels.Members;

public class MemberHealthRecordViewModel
{
    public int MemberId { get; set; }
    public decimal Weight { get; set; }
    public decimal Height { get; set; }
    public string BloodType { get; set; }
    public string Notes { get; set; }
}
