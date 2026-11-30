using Lexlume.Application.Dtos._Base;
using Lexlume.Domain.Enums;

namespace Lexlume.Application.Dtos.Vocabulary;

public class VocabularyDto : BaseDto
{
    public eLanguage LanguageId { get; set; }

    public string Word { get; set; }

    public ePartOfSpeech PartOfSpeechId { get; set; }

    public eWordType WordTypeId { get; set; }

    public long? ParentVocabularyId { get; set; }

    public string Example { get; set; }

    public eCEFRLevel LevelId { get; set; }
}