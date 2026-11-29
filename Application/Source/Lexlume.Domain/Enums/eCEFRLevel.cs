using System.ComponentModel;

namespace Lexlume.Domain.Enums;

public enum eCEFRLevel
{
    [Description("A1 - Beginner")]
    A1 = 1,

    [Description("A2 - Elementary")]
    A2 = 2,

    [Description("B1 - Intermediate")]
    B1 = 3,

    [Description("B2 - Upper Intermediate")]
    B2 = 4,

    [Description("C1 - Advanced")]
    C1 = 5,

    [Description("C2 - Proficiency")]
    C2 = 6
}