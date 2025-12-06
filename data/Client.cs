using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace software_company.data
{
    internal class Client
    {
        private String name;
        private List<Project> projects;
        private double paymentPerHour;

        public Client(String name, double paymentPerHour)
        {
            this.name = name;
            this.paymentPerHour = paymentPerHour;
            this.projects = new List<Project>();
        }

        public String Name
        {
            get { return name; }
            set { name = value; }
        }

        public double PaymentPerHour
        {
            get { return paymentPerHour; }
            set { paymentPerHour = value; } 
        }

        public List<Project> Projects
        { get { return projects; } }
        public override string ToString()
        {
            return "Client{" +
                "name=" + name + 
                ", paymentPerHour=" + paymentPerHour +
                ", projects=" + projects + 
                "}";
        }
    }
}
