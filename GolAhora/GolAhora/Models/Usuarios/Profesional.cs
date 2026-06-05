using System;

namespace GolAhora.Models.Usuarios
{
    public class Profesional : Usuario
    {
        //variables
        public Certificacion Certificacion { get; set; }
        
        public Profesional(long id, string username, string lvlUsuario, DateTime fechaReg, string nom, string ape, string email, string pwd, DateTime fechaNac, string dni, string numTel, Direccion dir, int genero, int nacionalidad, Club club, Certificacion certificacion) 
            : base(id, username, lvlUsuario, fechaReg, nom, ape, email, pwd, fechaNac, dni, numTel, dir, genero, nacionalidad, club)
        {
            Certificacion = certificacion;
        }
        

        //metodos de registrar asistencia, liga y torneo
    }
}
