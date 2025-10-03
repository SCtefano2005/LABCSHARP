using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ENTITY;

namespace DATA
{
    public class DCustomer
    {

        public void Create(Customer customer)
        {
            using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_insert_customer", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@name", customer.Name);
                cmd.Parameters.AddWithValue("@address", customer.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@phone", customer.Phone ?? (object)DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Customer> Read()
        {
            var customers = new List<Customer>();

            using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_list_customers", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var customer = new Customer
                        {
                            CustomerID = reader.GetInt32(reader.GetOrdinal("customer_id")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString(reader.GetOrdinal("address")),
                            Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? null : reader.GetString(reader.GetOrdinal("phone")),
                            Active = reader.GetBoolean(reader.GetOrdinal("active"))
                        };

                        customers.Add(customer);
                    }
                }
            }

            return customers;
        }

        public void Update(Customer customer)
        {
            using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_update_customer", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@customer_id", customer.CustomerID);
                cmd.Parameters.AddWithValue("@name", customer.Name);
                cmd.Parameters.AddWithValue("@address", customer.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@phone", customer.Phone ?? (object)DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(Customer customer)
        {
            using (SqlConnection conn = new SqlConnection(ConexionDB._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_delete_customer", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customer_id", customer.CustomerID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
