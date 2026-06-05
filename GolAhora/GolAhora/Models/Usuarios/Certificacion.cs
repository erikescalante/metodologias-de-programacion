using System;

namespace GolAhora.Models.Usuarios
{
    public class Certificacion
    {
         private bool tipo_certificacion;
         private string matricula;
         private  string fecha_caducidad;
         private string link_archivo;

        public Certificacion() { }

        public Certificacion( DateTime? fechaVencimiento = null, string detalles = null)
        {
           
        }
    }
}
