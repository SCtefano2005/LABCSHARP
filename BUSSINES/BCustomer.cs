using DATA;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSSINES
{
    public class BCustomer
    {
        private readonly DCustomer _data;
        public BCustomer()
        {
            _data = new DCustomer();
        }
        public void Create(Customer customer)
        {
            _data.Create(customer); 
        }
        public List<Customer> Read()
        {
            var data = new DCustomer();
            return data.Read();
        }

        public void Update(Customer customer)
        {
            _data.Update(customer);  
        }

        public void Delete(Customer customer)
        {
            _data.Delete(customer);  
        }
    }
}
