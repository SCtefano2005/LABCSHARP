using ENTITY;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace DATA
{
    public class DProducts
    {
        public void Create(Product product)
        {
            using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_insert_product", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@name", product.Name);
                cmd.Parameters.AddWithValue("@price", product.Price);
                cmd.Parameters.AddWithValue("@stock", product.Stock);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<Product> Read()
        {
            var products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_list_products", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new Product
                        {
                            ProductID = reader.GetInt32(reader.GetOrdinal("product_id")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Price = reader.GetDecimal(reader.GetOrdinal("price")),
                            Stock = reader.GetInt32(reader.GetOrdinal("stock")),
                            Active = reader.GetBoolean(reader.GetOrdinal("active"))
                        };

                        products.Add(product);
                    }
                }
            }

            return products;
        }
        public void Update(Product product)
        {
            using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_update_product", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@product_id", product.ProductID);
                cmd.Parameters.AddWithValue("@name", product.Name);
                cmd.Parameters.AddWithValue("@price", product.Price);
                cmd.Parameters.AddWithValue("@stock", product.Stock);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
            public void Delete(Product product)
            {
                using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_delete_product", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@product_id", product.ProductID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

    }
}
