using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ENTITY;
using DATA;

namespace BUSSINES
{
    public class BProduct
    {
        private readonly DProducts _data;

        public BProduct()
        {
            _data = new DProducts(); // instancia la capa DATA
        }
        public void Create(Product product)
        {
            _data.Create(product);  // delega en la capa DATA
        }
        public List<Product> Read()
        {
            var data = new DProducts();
            return data.Read();
        }

        public void Update(Product product)
        {
            _data.Update(product);  // delega en DATA
        }

        public void Delete(Product product)
        {
            _data.Delete(product);  // delega en DATA
        }
    }
}
