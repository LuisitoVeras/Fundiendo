using System;
using System.Collections.Generic;
using System.Text;

namespace Codeando.Entidad
{
    public class Problema
    {
        public long id_problema { get; set; }
        public string titulo_problema { get; set; }
        public string descripcion_problema { get; set; }
        public string dificultad_problema { get; set; }
        public int tiempoLimite_problema { get; set; }
        public string outputs_problema { get; set; }
        public string inputs_problema { get; set; }
        public string setup_problema { get; set; }
        public string nombreMetodo_problema { get; set; }
        public string descripcionCorta_problema { get; set; }
    }


}
