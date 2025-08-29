using MEBSApp.Application.Dto;
using MediatR;

namespace MEBSApp.Application.Queries.GetEmployeeLeaveAccess
{
    public class GetEmployeeLeaveAccessQuery() : IRequest<ResponseDto>
    {
        public int EmployeeCode { get; set; }
    }
}
