using System.ComponentModel;

namespace Lexlume.Domain.Enums;

public enum ePartOfSpeech
{
    [Description("Noun")]
    Noun = 1,

    [Description("Verb")]
    Verb = 2,

    [Description("Adjective")]
    Adjective = 3,

    [Description("Adverb")]
    Adverb = 4,

    [Description("Pronoun")]
    Pronoun = 5,

    [Description("Preposition")]
    Preposition = 6,

    [Description("Conjunction")]
    Conjunction = 7,

    [Description("Interjection")]
    Interjection = 8,

    [Description("Article")]
    Article = 9,

    [Description("Numeral")]
    Numeral = 10,

    [Description("Particle")]
    Particle = 11,

    [Description("Determiner")]
    Determiner = 12
}