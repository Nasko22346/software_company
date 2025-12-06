using software_company.data;
using software_company.enums;

namespace software_company.service.impl
{
    internal class EmployeeService : IEmployeeService
    {
        private IClientService clientService;
        public EmployeeService()
        {
            this.clientService = new ClientService();
        }
        public EmployeeService(IClientService clientService)
        {          
            this.clientService = clientService;
        }      
        public double getEmployeeSalary(Employee employee, Project project)
        {
            foreach (EmployeeProjectWork employeeProjectWork in project.Employees)
                if (employeeProjectWork.Employee.Equals(employee))
                    return employeeProjectWork.HoursWorked *
                        clientService.projectPaymentPerHour(project.Client, project);

            return 0;
        }        
    }
}
