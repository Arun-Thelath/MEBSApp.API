using MEBSApp.Domain.Entities;
using MEBSApp.Domain.Enums;
using MEBSApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class EmployeeMasterRepository : IEmployeeMasterRepository
{
    private readonly OracleDbContext _context;
    private readonly ILogger<EmployeeMasterRepository> _logger;

    public EmployeeMasterRepository(OracleDbContext context, ILogger<EmployeeMasterRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public EmployeeMaster? GetEmployeeDeptIdAsync(int employeeCode)
    {
     _logger.LogInformation("Starting of the GetEmployeeDeptIdAsync with EmployeeCode:{EmployeeCode}",employeeCode);   
        var employeeDetails = _context.EmployeeMaster
                                    .Where(s => s.EmpCode == employeeCode && s.StatusId == AppConstant.StatusId)
                                    .Select(s => new EmployeeMaster
                                    {
                                        DepartmentId = s.DepartmentId,

                                    }).FirstOrDefault();
        if (employeeDetails != null)
        {
            _logger.LogInformation("Fetching the data from employeeDetails:{employeeDetails}", employeeDetails?.DepartmentId);
        }
        else
        {
            _logger.LogWarning("No Employee Details Found For EmployeeCode:{EmployeeCode}", employeeCode);
        }
        return employeeDetails;
    }
}
