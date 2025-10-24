using AutoMapper;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
namespace CinemaSpark.MappingProfile
{
    public class AwardProfile : Profile
    {
        public AwardProfile()
        {
            CreateMap<Award,AwardViewModel>().ReverseMap();
        }
    }
}