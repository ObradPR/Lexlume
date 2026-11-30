using Lexlume.Domain._Grid;
using Lexlume.Domain.Enums;

namespace Lexlume.Domain.Searches;

public class VocabularySearchOptions : SearchOptions
{
    public long? Id { get; set; }

    public ePartOfSpeech? PartOfSpeechId { get; set; }

    public eWordType? WordTypeId { get; set; }

    public eCEFRLevel? LevelId { get; set; }
}