using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using software_company.data;

namespace software_company.service
{
    internal interface IProjectService
    {
        double totalPaymentProject(Project project);
        public bool addEmployee(Project project, EmployeeProjectWork employee);
    }
}
