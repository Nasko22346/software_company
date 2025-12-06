using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace software_company.data
{
    internal class Project
    {
        private String name;
        private List<EmployeeProjectWork> employees;
        private Client client;
    
        public Project(String name, Client client)
        { this.name = name; 
          this.client = client;
          employees = new List<EmployeeProjectWork>();
        }

        public String Name 
        { get { return name; }
          set { name = value; }
        }

        public Client Client { 
            get { return client; } 
            set {  client = value; }
        }

        public List<EmployeeProjectWork> Employees
        {  get { return employees; } }

        public override string ToString()
        {
            return "Client{" +
                "name=" + name +
                ", employees=" + employees + 
                ", client=" + client +
                "}";
        }
    }
}
