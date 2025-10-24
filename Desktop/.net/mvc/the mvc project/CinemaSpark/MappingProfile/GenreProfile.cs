using AutoMapper;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
namespace CinemaSpark.MappingProfile
{
    public class GenreProfile : Profile
    {
        public GenreProfile()
        {
            CreateMap<Genre, GenreViewModel>().ReverseMap();
        }
    }
}