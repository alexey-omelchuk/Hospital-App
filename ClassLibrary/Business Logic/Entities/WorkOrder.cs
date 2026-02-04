using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class WorkOrder
    {
      
        public WorkOrder()
        {
            Operators = new List<Operator>();
            UsedParts = new List<UsedPart>();

        }

        public WorkOrder(DateTime startDate, Incident incident) : this()
        {
            StartDate = startDate;
            Incident = incident;

           
        }

        public void AddOperator(Operator r)
        {
            Operators.Add(r);
        }

        public void AddUsedPart(int quantity, Part part)
        {
            var newUsedPart = new UsedPart();

            newUsedPart.Quantity = quantity;
            newUsedPart.Part = part;

            
            this.UsedParts.Add(newUsedPart);
        }
    }
}
