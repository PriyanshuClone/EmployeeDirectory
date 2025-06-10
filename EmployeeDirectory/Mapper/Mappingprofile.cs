using AutoMapper;
using EmployeeDirectory.DTOs;
using EmployeeDirectory.Models;

namespace EmployeeDirectory.Mapper
{
    public class Mappingprofile: Profile
    {
        public Mappingprofile()
        {

            CreateMap<EmployeePersonalDetails, EmployeePersonalDetailFDto>();
            CreateMap<EmployeePersonalDetailFDto, EmployeePersonalDetails>();

            CreateMap<Employeedetails, EmployeePersonalDetailFDto>()
            .ForMember(dest => dest.EmployeePersonalDetailsId, opt => opt.Ignore())
            .ForMember(dest => dest.Employeedetails, opt => opt.Ignore());
        }
    }
}
