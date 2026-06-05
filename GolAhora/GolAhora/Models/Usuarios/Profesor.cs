using System;
using System.Collections.Generic;
using System.Text;
using GolAhora.Models.Capacitaciones;

namespace GolAhora.Models.Usuarios
{
     public class Profesor : Profesional
     {
         //variables
         private List<Clase> _clases;
         
         //constructor
         public Profesor(long id, string username, string lvlUsuario, DateTime fechaReg, string nom, string ape, string email, string pwd, DateTime fechaNac, string dni, string numTel, Direccion dir, int genero, int nacionalidad, Club club, Certificacion certificacion, List<Clase> clases) 
             : base(id, username, lvlUsuario, fechaReg, nom, ape, email, pwd, fechaNac, dni, numTel, dir, genero, nacionalidad, club, certificacion)
         {
             _clases = clases;
         }
         
         //methods
         /*lógica necesaria*/
     }
}
