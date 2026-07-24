namespace TechNotes.Application.Authentication;

public class RegisterUserResponse
{
    public bool IsSucceded { get; set; }
    public List<string> Errors { get; set; } = new List<string>();
}