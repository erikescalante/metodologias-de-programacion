using System;
using System.Collections.Generic;
using System.Text;

namespace GolAhora.Models.Usuarios
{
    internal class Cliente : Usuario
    {
        //variables
        private List<ReservaCancha> _reservas;
        
        //constructor
        public Cliente(long id, string username, string lvlUsuario, DateTime fechaReg, string nom, string ape, string email, string pwd, DateTime fechaNac, string dni, string numTel, Direccion dir, int genero,  int nacionalidad, Club club, List<ReservaCancha> reservas) 
            : base(id, username, lvlUsuario, fechaReg, nom, ape, email, pwd, fechaNac,
            dni, numTel, dir, genero, nacionalidad, club)
        {
            _reservas = reservas;
        }
        
        //methods
        /*lógica necesaria*/
    }
}
