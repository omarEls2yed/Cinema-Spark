using AutoMapper;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
namespace CinemaSpark.MappingProfile
{
    public class MovieCastProfile : Profile
    {
        public MovieCastProfile()
        {
            CreateMap<MovieCast, MovieCastViewModel>()
                .ForMember(dest => dest.PersonFullName,
                    opt => opt.MapFrom(src => $"{src.Person.FirstName} {src.Person.LastName}"))
                .ForMember(dest => dest.ProfileImageUrl, opt => opt.MapFrom(src => src.Person.ProfileImageUrl))
                .ForMember(dest => dest.Nationality, opt => opt.MapFrom(src => src.Person.Nationality))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.Person.DateOfBirth))
                .ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.Movie.Title));

            CreateMap<MovieCastViewModel, MovieCast>()
                .ForMember(dest => dest.Movie, opt => opt.Ignore()) 
                .ForMember(dest => dest.Person, opt => opt.Ignore());
        }
    }
}