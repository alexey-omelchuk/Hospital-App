using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Area
    {
        public Area()
        {
            Incidents = new List<Incident>();
        }
        public Area(string name, Master master)
        {
            this.Name = name;
            Master = master;
            Incidents = new List<Incident>();
        }
    }
}
