using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using software_company.enums;

namespace software_company.data
{
    internal class Employee
    {
        private String name;
        private PositionType positionType;
    
        public Employee(String name, PositionType positionType) 
        {
            this.name = name;
            this.positionType = positionType;
        }

        public String Name
        {
            get { return name; }
            set { name = value; }
        }

        public PositionType Position
        {
            get { return positionType; }
            set { positionType = value; }
        }

        public override String ToString() 
        {
            return "Employee{" + 
                "name=" + name +
                ", positionType=" + positionType +
                "}";
        }
    }
}
