using software_company.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace software_company.service.impl
{
    // returns client's payment per hour for a specific project
    internal class ClientService : IClientService
    {
        public double projectPaymentPerHour(Client client, Project project)
        {
            foreach(Project project1 in client.Projects)
            {
                if (project1.Name == project.Name)
                    return client.PaymentPerHour;
            }

            return 0;
        }
    }
}
