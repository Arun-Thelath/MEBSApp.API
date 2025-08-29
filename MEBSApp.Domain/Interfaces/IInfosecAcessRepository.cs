using MEBSApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEBSApp.Domain.Interfaces
{
    public interface IInfosecAcessRepository
    {
        int GetInfosecAcessByEmpId(string employeeId);
        int GetInfosecAcessByDeptId(string departmentId);    
    }
}
