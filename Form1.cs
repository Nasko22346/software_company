using software_company.data;
using software_company.enums;
using software_company.service;
using software_company.service.impl;
using System.Linq;

namespace software_company
{
    public partial class Form1 : Form
    {
        List<Client> _clients = new List<Client>();

        IEmployeeService _employeeService;
        IProjectService _projectService;
        public Form1()
        {
            InitializeComponent();
            _employeeService = new EmployeeService();
            _projectService = new ProjectService();
        }

        private void GenerateData()
        {
            Client cliBis = new Client("BISoft", 80);
            Client cliCor = new Client("Corax", 60);

            _clients.Add(cliBis);
            _clients.Add(cliCor);

            Employee eBoyko = new Employee("Boyko", PositionType.DIRECTOR);
            Employee eIvan = new Employee("Ivan", PositionType.SOFTWARE_ENGINEER);
            Employee eSvetla = new Employee("Svetla", PositionType.MANAGER);

            Project project = new Project("Develop best app", cliBis);
            project.Employees.Add(new EmployeeProjectWork(eSvetla, 20));
            cliBis.Projects.Add(project);

            project = new Project("Develop terrible app", cliBis);
            project.Employees.Add(new EmployeeProjectWork(eBoyko, 10));
            cliBis.Projects.Add(project);

            project = new Project("Program in Python", cliCor);
            project.Employees.Add(new EmployeeProjectWork(eSvetla, 15));
            project.Employees.Add(new EmployeeProjectWork(eIvan, 25));
            cliCor.Projects.Add(project);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnGenerateData_Click(object sender, EventArgs e)
        {
            GenerateData();

            cmbClient.DataSource = _clients;

            cmbClient.DisplayMember = "name";

            // do not set ValueMember, if it is empty, the SelectedValue return the entire object
            //cmbClient.ValueMember = "name";            
        }

        private void cmbClient_SelectedValueChanged(object sender, EventArgs e)
        {
            Client client = (Client)cmbClient.SelectedValue;

            if (client != null)
            {
                cmbProjects.DataSource = client.Projects;
                cmbProjects.DisplayMember = "name";

                txtClientRate.Text = client.PaymentPerHour.ToString() + " ˆ";              
            }
        }

        private void cmbProjects_SelectedValueChanged(object sender, EventArgs e)
        {
            Project selectedProject = (Project)cmbProjects.SelectedItem;
            if (selectedProject == null)
            {
                cmbEmployee.DataSource = null;
                totalPayment.Text = string.Empty;
                return;
            }

            List<Employee> filteredEmployees = selectedProject.Employees
                .Select(e => e.Employee)
                .ToList();

            cmbEmployee.DataSource = filteredEmployees;
            cmbEmployee.DisplayMember = "name";

            totalPayment.Text = _projectService.totalPaymentProject(selectedProject).ToString() + " ˆ";           
        }

        private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
        {
            Employee? selectedEmployee = (Employee)cmbEmployee.SelectedItem;
            Project? selectedProject = cmbProjects.SelectedItem as Project;

            if (selectedEmployee == null)
            {
                empSalary.Text = string.Empty;
                return;
            }

            if (selectedProject != null)
                empSalary.Text = _employeeService.getEmployeeSalary(selectedEmployee, selectedProject).ToString() + " ˆ";

        }
    }
}
