using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace DATA
{
    public static class ConexionDB
    {

        public static string _connectionString = 
            "Server=localhost;Database=invoicesDB;User Id=hugo;Password=mankaUqiti;TrustServerCertificate=True;";
    }
}
