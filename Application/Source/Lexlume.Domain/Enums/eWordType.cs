using System.ComponentModel;

namespace Lexlume.Domain.Enums;

public enum eWordType
{
    [Description("Base Form")]
    BaseForm = 1,

    [Description("Singular")]
    Singular = 2,

    [Description("Plural")]
    Plural = 3,

    [Description("Infinitive")]
    Infinitive = 4,

    [Description("Conjugated Form")]
    ConjugatedForm = 5,

    [Description("Past Participle")]
    PastParticiple = 6,

    [Description("Present Participle")]
    PresentParticiple = 7,

    [Description("Comparative")]
    Comparative = 8,

    [Description("Superlative")]
    Superlative = 9,

    [Description("Positive")]
    Positive = 10,

    [Description("Imperative")]
    Imperative = 11
}