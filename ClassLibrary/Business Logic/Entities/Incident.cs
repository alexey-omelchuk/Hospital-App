using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Incident
    {
        public Incident()
        {
            Priority = Priority.Low;
            Status = Status.Created;
            CostOfUsedParts = 0;
        }
        public Incident(string department, string description, DateTime reportdate, Employee reporter) : this()
        {
            this.Department = department;
            this.Description = description;
            this.ReportDate = reportdate;

            this.Reporter = reporter;
        }
    }
}
