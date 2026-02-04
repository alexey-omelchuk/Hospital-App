using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Operator
    {
        public Operator()
        {
            WorkOrders = new List<WorkOrder>();
            Shift = Shift.Morning;
        }
        public Operator(string FullName, string ID, string Password, Shift shift ) : base(FullName, ID, Password)
        {
            Shift = shift;

            WorkOrders = new List<WorkOrder>();
        }
    }
}
