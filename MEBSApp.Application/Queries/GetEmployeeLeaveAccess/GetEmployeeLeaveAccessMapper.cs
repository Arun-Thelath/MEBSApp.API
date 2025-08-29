using AutoMapper;
using MEBSApp.Application.Dto;
using MEBSApp.Domain.Entities;

namespace MEBSApp.Application.Queries.GetEmployeeLeaveAccess
{
    public class GetEmployeeLeaveAccessMapper : Profile
    {
        public GetEmployeeLeaveAccessMapper()
        {
            CreateMap<EmployeeMaster, EmployeeMasterDto>().ReverseMap();
            CreateMap<InfosecAcess, InfosecAccessDto>().ReverseMap();
        }
    }
}
