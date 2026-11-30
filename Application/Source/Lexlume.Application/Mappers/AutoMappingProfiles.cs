using AutoMapper;
using Lexlume.Application.Dtos.Vocabulary;
using Lexlume.Domain.Entities.Application;

namespace Lexlume.Application.Mappers;

public abstract class BaseAutoMapperProfile : Profile
{ }

public class AutoMappingProfiles : BaseAutoMapperProfile
{
    public AutoMappingProfiles()
    {
        CreateMap<Vocabulary, GermanVocabularyDto>()
            .ForMember(dest => dest.Article, opt => opt.MapFrom(src => src.GermanVocabulary.Article));
    }
}