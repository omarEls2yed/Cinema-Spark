using AutoMapper;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
namespace CinemaSpark.MappingProfile
{
    public class PersonProfile : Profile
    {
        
        public PersonProfile()
        {
            CreateMap<Person, PersonViewModel>()
                .ForMember(dest => dest.Filmography, opt => opt.MapFrom(src =>
                    src.MovieCasts.Select(mc => new PersonInMovieViewModel
                    {
                        MovieId = mc.MovieId,
                        MovieTitle = mc.Movie.Title,
                        RoleName = mc.RoleName,
                        ReleaseDate = mc.Movie.ReleaseDate,
                        PosterImageUrl = mc.Movie.PosterImageUrl
                    }).OrderByDescending(m => m.ReleaseDate).ToList()))
                .ReverseMap();
            CreateMap<Person, HomeActorViewModel>()
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.NumberOfRoles, opt => opt.MapFrom(src => src.MovieCasts.Count)).ReverseMap();
        }
    }
    
}