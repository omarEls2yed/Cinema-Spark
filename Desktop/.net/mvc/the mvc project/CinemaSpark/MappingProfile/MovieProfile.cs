using AutoMapper;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
using System.Linq;

namespace CinemaSpark.MappingProfile
{
    public class MovieProfile : Profile
    {
        public MovieProfile()
        {
            CreateMap<Movie, MovieViewModel>()
                .ForMember(dest => dest.SelectedGenreIds,
                    opt => opt.MapFrom(src => src.MovieGenres.Select(mg => mg.GenreId)))
                .ForMember(dest => dest.SelectedAwardIds,
                    opt => opt.MapFrom(src => src.MovieAwards.Select(ma => ma.AwardId)))
                .ReverseMap()
                .ForMember(dest => dest.MovieGenres, opt => opt.Ignore())
                .ForMember(dest => dest.MovieCasts, opt => opt.Ignore())
                .ForMember(dest => dest.MovieAwards, opt => opt.Ignore())
                .ForMember(dest => dest.Ratings, opt => opt.Ignore());

            CreateMap<Movie, HomeMovieViewModel>()
                .ForMember(dest => dest.AverageRating,
                    opt => opt.MapFrom(src => src.Ratings.Any() ? src.Ratings.Average(r => r.Score) : 0)).ReverseMap();
        }
    }
}