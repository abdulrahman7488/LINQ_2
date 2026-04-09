using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace LINQ_2
{
    

    public class Customer
    {
        public string CompanyName { get; set; }
        public string Country { get; set; }
        public List<Order> Orders { get; set; }
    }
}
