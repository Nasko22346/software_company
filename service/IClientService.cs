using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using software_company.data;

namespace software_company.service
{
    internal interface IClientService
    {
        double projectPaymentPerHour(Client client, Project project);
    }
}
