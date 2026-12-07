using Codeando.Datos;
using Codeando.Entidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace Codeando.Negocio
{
    public class NProblema
    {
        public List<Problema> listarProblemas ()
        {
            DProblema problemaGenerico = new DProblema ();
            return problemaGenerico.ListarProblemas();
        }
    }
}
