using software_company.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace software_company.service
{
    internal interface IEmployeeService
    {
        double getEmployeeSalary(Employee employee, Project project);
    }
}
