using AutoMapper;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
namespace CinemaSpark.MappingProfile
{
    public class RatingProfile : Profile
    {
        public RatingProfile()
        {
            CreateMap<RatingViewModel, Rating>().ReverseMap();
        }
    }
}