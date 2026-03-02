namespace GymManagementSystem.Domain;

public class Result
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;


    public static Result Ok(string message) => new() { Success = true, Message = message };

    public static Result Fail(string message) => new() { Success = false, Message = message };
}
