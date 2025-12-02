using AutoMapper;
using Identity.Dto.Requests;
using Identity.Entities;

namespace Identity.Services.profiles
{
    public class PersonProfile : Profile
    {
        public PersonProfile() {

            CreateMap<PersonRequestDto, Person>();


        }
    }
}
