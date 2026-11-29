using System.ComponentModel;

namespace Lexlume.Domain.Enums;

public enum eSystemRole
{
    [Description("Student")]
    Student = 1,

    [Description("Admin")]
    Admin = 2,
}