using Microsoft.AspNetCore.Identity;
using TechNotes.Domain.Notes;
using TechNotes.Domain.User;

namespace TechNotes.Infrastructure.Users;

public class User : IdentityUser, IUser
{
    // En el curso no implementa este campo
    //public string? Username { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public List<Note> Notes { get; set; } = new List<Note>();
}