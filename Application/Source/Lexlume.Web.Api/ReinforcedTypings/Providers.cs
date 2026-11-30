using Lexlume.Domain.Enums;
using Lexlume.Web.Api.ReinforcedTypings.Generator;

namespace Lexlume.Web.Api.ReinforcedTypings;

public enum Providers
{
    [EnumProvider<eLanguage>]
    Languages,

    [EnumProvider<ePartOfSpeech>]
    PartOfSpeeches,

    [EnumProvider<eWordType>]
    WordTypes,

    [EnumProvider<eCEFRLevel>]
    CEFRLevels,
}