using MEBSApp.Domain.Entities;

namespace MEBSApp.Domain.Interfaces
{
    public interface IEmployeeMasterRepository
    {
        EmployeeMaster? GetEmployeeDeptIdAsync(int employeeCode);
    }
}
