using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class Invoice_detail
    {
        public int DetailID { get; set; }      
        public int InvoiceID { get; set; }    
        public int ProductID { get; set; }      
        public int Quantity { get; set; }      
        public decimal Price { get; set; }       
        public decimal Subtotal { get; set; }   
        public bool Active { get; set; }
    }
}
