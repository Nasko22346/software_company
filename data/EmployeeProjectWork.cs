using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace software_company.data
{
    internal class EmployeeProjectWork
    {
        private Employee employee;
        private int hoursWorked;

        public EmployeeProjectWork(Employee employee, int hoursWorked)
        {
            this.employee = employee;
            this.hoursWorked = hoursWorked;
        }
        
        public Employee Employee
        {
            get { return employee; }
            set { employee = value; }
        }

        public int HoursWorked
        { get { return hoursWorked; } 
          set { hoursWorked = value; } 
        }
        
        public override string ToString()
        {
            return "EmployeeProjectWork{" +
                    "employee=" + employee +
                    ", hoursWorked=" + hoursWorked +
                    "}";
        }

    }
}
