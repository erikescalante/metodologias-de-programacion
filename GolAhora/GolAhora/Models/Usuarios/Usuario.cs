using System;
using System.Collections.Generic;
using System.Text;

namespace GolAhora.Models.Usuarios
{
    public abstract class Usuario
    {
        //variables 
        public long IdUsuario { get; set; }
        public string Username { get; set; }
        public string NivelUsuario { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Dni { get; set; }
        public string NumTelefonico { get; set; }
        public Direccion Direccion { get; set; }
        public int IdGenero { get; set; } 
        public int IdNacionalidad { get; set; }
        public Club Club { get; set; }

        //constructors
        protected Usuario(long id, string username, string lvlUsuario, DateTime fechaReg, string nom, string ape, string email, string pwd, DateTime fechaNac, string dni, string numTel, Direccion dir, int genero, int nacionalidad, Club club)
        {
            IdUsuario = id;
            Username = username;
            NivelUsuario = lvlUsuario;
            FechaRegistro = fechaReg;
            Nombre = nom;
            Apellido = ape;
            Email = email;
            Password = pwd;
            FechaNacimiento = fechaNac;
            Dni = dni;
            NumTelefonico = numTel;
            Direccion = dir;
            IdGenero = genero;
            IdNacionalidad = nacionalidad;
            Club = club;
        }
        
        //methods
        /*lógica necesaria*/
    }
}
