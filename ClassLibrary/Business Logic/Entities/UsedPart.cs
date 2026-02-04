using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class UsedPart
    {
        public UsedPart()
        {
  
        }
        public UsedPart(int quantity,  Part part)
        {
            this.Quantity = quantity;
            Part = part;

            this.Needed = (part.CurrentQuantity - quantity) < part.MinimunQuantity;
            if (!Needed) { part.CurrentQuantity = part.CurrentQuantity - quantity; }

        }
    }
    
}
