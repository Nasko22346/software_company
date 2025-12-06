using software_company.data;

namespace software_company.service.impl
{
    internal class ProjectService : IProjectService
    {
        private IEmployeeService employeeService;

        public ProjectService()
        {
            employeeService = new EmployeeService();
        }
        public ProjectService(IEmployeeService employeeService)
        {
            this.employeeService = new EmployeeService();
        }       

        public double totalPaymentProject(Project project)
        {
            double total = 0;

            foreach(EmployeeProjectWork employeeProjectWork in project.Employees)
                total += employeeService.getEmployeeSalary(employeeProjectWork.Employee, project);

            return total;
        }

        public bool addEmployee(Project project, EmployeeProjectWork employee)
        {
            project.Employees.Add(employee);
            return true;
        }
    }
}
