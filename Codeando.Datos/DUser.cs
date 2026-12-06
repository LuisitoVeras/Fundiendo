using Codeando.Entidad;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Codeando.Datos
{
    public class DUser
    {
        public bool verificarUsuario (User Usuario)
        {
            try
            {
                using var conexion = new Conexion().crearConexion();
                string sqlQuery = "SELECT verificar_usuario(@p_username, @p_password);";

                int resultado = conexion.QuerySingle<int>(
                    sqlQuery,
                    new
                    {
                        p_username = Usuario.username,
                        p_password = Usuario.password
                    }
                    );

                return resultado == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            } 
        }
    }
}
