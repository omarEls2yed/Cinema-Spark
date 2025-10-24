using AutoMapper;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;

namespace CinemaSpark.MappingProfile
{
    public class WatchlistProfile : Profile
    {
        public WatchlistProfile()
        {

            CreateMap<WatchlistItem, WatchlistItemViewModel>()
                .ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.Movie.Title))
                .ForMember(dest => dest.PosterImageUrl, opt => opt.MapFrom(src => src.Movie.PosterImageUrl));
        }
    }
}
