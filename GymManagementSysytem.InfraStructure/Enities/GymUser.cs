using GymManagementSysytem.InfraStructure.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSysytem.InfraStructure.Enities;

public abstract class  GymUser: BaseEntity
{


    [Required]
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }

    [Required]
    public Gender Gender { get; set; } 

    public Address Address { get; set; } = null!;
}
