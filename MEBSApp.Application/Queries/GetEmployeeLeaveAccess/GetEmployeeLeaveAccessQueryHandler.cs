using MEBSApp.Application.Dto;
using MEBSApp.Domain.Entities;
using MEBSApp.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MEBSApp.Application.Queries.GetEmployeeLeaveAccess
{
    public class GetEmployeeLeaveAccessQueryHandler : IRequestHandler<GetEmployeeLeaveAccessQuery, ResponseDto>
    {
        private readonly IInfosecAcessRepository _infosecAcessRepository;
        private readonly IEmployeeMasterRepository _employeeMasterRepository;
        private readonly ILogger<GetEmployeeLeaveAccessQueryHandler> _logger;

        public GetEmployeeLeaveAccessQueryHandler(IInfosecAcessRepository infosecAcessRepository, IEmployeeMasterRepository employeeMasterRepository, ILogger<GetEmployeeLeaveAccessQueryHandler> logger)
        {
            _infosecAcessRepository = infosecAcessRepository ?? throw new ArgumentNullException(nameof(infosecAcessRepository));
            _employeeMasterRepository = employeeMasterRepository ?? throw new ArgumentNullException(nameof(employeeMasterRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ResponseDto> Handle(GetEmployeeLeaveAccessQuery request, CancellationToken cancellationToken)
        {
          
            _logger.LogInformation("Starting Handle Method For GetEmployeeLeaveAccessQuery with EmployeeCode:{Employeecode}", request.EmployeeCode);
             ResponseDto result = new ResponseDto();

            EmployeeMaster employeeMaster = _employeeMasterRepository.GetEmployeeDeptIdAsync(request.EmployeeCode);
            _logger.LogInformation("Fetch EmployeeMaster for Employeecode:{EmployeeCode}.DepartmentId:{DepartmentId}", request.EmployeeCode, employeeMaster?.DepartmentId);
                
            if (employeeMaster.DepartmentId != null)
            {
                var vAccessCount = _infosecAcessRepository.GetInfosecAcessByEmpId(request.EmployeeCode.ToString());
                var vAccDepCount = _infosecAcessRepository.GetInfosecAcessByDeptId(employeeMaster?.DepartmentId.ToString());

                _logger.LogInformation("InfosecAccess Count- employee:{vAccessCount},Department:{vAccDepCount}",vAccDepCount, vAccessCount);

                result.Response = (vAccessCount > 0 || vAccDepCount > 0) ? 1 : 0;
                _logger.LogInformation("Setting Information from the response :{Response}",result.Response);
            }
            _logger.LogInformation("Completed Handle method for GetEmployeeLeaveAccessQuery with EmployeeCode: {EmployeeCode}", request.EmployeeCode);
            return result;
        }
    }
}
