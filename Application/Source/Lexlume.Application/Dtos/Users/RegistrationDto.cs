using Lexlume.Application.Identity.Interfaces;
using Lexlume.Domain.Entities.Application;
using Lexlume.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Lexlume.Application.Dtos.Users;

public class RegistrationDto
{
    [Display(Name = "Full Name")]
    public string FullName { get; set; }

    public string Username { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }

    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; }

    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    // methods

    public void ToModel(User user, IUserManager userManager)
    {
        user.FullName = FullName;
        user.Username = Username;
        user.Email = Email;
        user.Password = userManager.HashPassword(Password);
        user.DateOfBirth = DateOfBirth;
        user.SystemRoleId = eSystemRole.Student;
    }
}