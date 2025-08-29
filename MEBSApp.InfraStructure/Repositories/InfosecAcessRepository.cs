using MEBSApp.Domain.Enums;
using MEBSApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace MEBSApp.Infrastructure.Repositories
{
    public class InfosecAcessRepository : IInfosecAcessRepository
    {
        private readonly OracleDbContext _context;
        private readonly ILogger<InfosecAcessRepository> _logger;

        public InfosecAcessRepository(OracleDbContext context, ILogger<InfosecAcessRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }


        public int GetInfosecAcessByEmpId(string employeeId)
        {
            _logger.LogInformation("Starting the GetInfosecAcessByEmpId with employeeId:{employeeId}", employeeId);
            var vAccessCount = _context.InfosecAcess.Where(t => t.FormId == AppConstant.FormId &&
                 t.EmployeeId.Contains(employeeId) &&
                 t.StatusId == AppConstant.StatusIdInfoSec).Count();
            _logger.LogInformation("Access count for EmployeeId {EmployeeId} is {vAccessCount}", employeeId, vAccessCount);

            return vAccessCount;
        }

        public int GetInfosecAcessByDeptId(string departmentId)
        {
            _logger.LogInformation("starting the GetInfosecAcessByDeptId with departmentId:{departmentId}", departmentId);
            var vAccDepCount = _context.InfosecAcess.Where(t => t.FormId == AppConstant.FormId &&
                t.DepartmentId.Contains(departmentId) &&
                t.StatusId == AppConstant.StatusIdInfoSec).Count();
            _logger.LogInformation("Access count for DepartmentId {DepartmentId} is {vAccDeptCount}", departmentId, vAccDepCount);
            return vAccDepCount;
        }
    }
}
