using System;
using System.Collections.Generic;
using System.Text;
using GolAhora.Models.Capacitaciones;

namespace GolAhora.Models.Usuarios
{
    public class Entrenador : Profesional
    {
        //variables
        private List<Entrenamiento> _entrenamientos;
        
        //constructor
        
        
        //methods
        /*lógica necesaria*/
        public Entrenador(long id, string username, string lvlUsuario, DateTime fechaReg, string nom, string ape, string email, string pwd, DateTime fechaNac, string dni, string numTel, Direccion dir, int genero, int nacionalidad, Club club, Certificacion certificacion, List<Entrenamiento> entrenamientos) 
            : base(id, username, lvlUsuario, fechaReg, nom, ape, email, pwd, fechaNac, dni, numTel, dir, genero, nacionalidad, club, certificacion)
        {
            _entrenamientos = entrenamientos;
        }
    }
}
