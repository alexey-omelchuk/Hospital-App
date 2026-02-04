using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Employee
    {
        public Employee()
        {
            ReportedIncidents = new List<Incident>();
        }
        public Employee(string fullname,string Id, string Password)
        {
            this.FullName = fullname;
            this.Id = Id;
            this.Password = Password;
            ReportedIncidents = new List<Incident>();
        }
    }
}
