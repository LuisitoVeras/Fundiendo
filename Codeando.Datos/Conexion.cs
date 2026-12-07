using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Codeando.Datos
{
    public class Conexion
    {
        private string cadenaConexion;
        private int port;
        private string database;
        private string user;
        private string host;

        public Conexion ()
        {
            host = "aws-1-us-west-2.pooler.supabase.com";
            port = 5432;
            database = "postgres";
            user = "postgres.ifmiqpadjfjtkqniffft";

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = host,
                Port = port,
                Database = database,
                Username = user,
                Password = "goldoNari1234",

                SslMode = SslMode.Require,
                TrustServerCertificate = true,

                Pooling = true,
                Timeout = 15
            };

            cadenaConexion = builder.ToString();
        }

        public NpgsqlConnection crearConexion ()
        {
            try
            {
                return new NpgsqlConnection(cadenaConexion);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }
    }
}
