using AutoMapper;
using EvoLift.Application.DTO;
using EvoLift.Domain.Entities;

namespace EvoLift.Application;

internal class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Workout, WorkoutDto>().ReverseMap();

        CreateMap<UserSettings, UserSettingsDto>().ReverseMap();

        //CreateMap<CreateUserDto, User>()
        //    .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));
    }
}
