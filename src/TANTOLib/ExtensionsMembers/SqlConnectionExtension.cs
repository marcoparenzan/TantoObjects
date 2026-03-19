using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace TANTOLib;

public static class SqlConnectionExtension
{
    extension(SqlConnection conn)
    { 
        public string GetConnectionStringWithoutPassword()
        {
            var builder = new SqlConnectionStringBuilder(conn.ConnectionString);
            if (builder.ContainsKey("Password"))
            {
                builder["Password"] = "*****";
            }
            return builder.ConnectionString;
        }
    }
}
