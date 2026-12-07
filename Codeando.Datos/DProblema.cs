using Codeando.Entidad;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Codeando.Datos
{
    public class DProblema
    {
        public List<Problema> ListarProblemas ()
        {
            try
            {
                using var conexion = new Conexion().crearConexion();
                string sqlQuery = "SELECT * FROM listar_problemas();";
                List<Problema> listaDeProblemas = conexion.Query<Problema>(sqlQuery).ToList();

                return listaDeProblemas; 
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
