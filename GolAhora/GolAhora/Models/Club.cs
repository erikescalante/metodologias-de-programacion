using System;
using System.Collections.Generic;
using System.Text;

namespace GolAhora.Models
{
    public class Club
    {
        //variables
        public long Id { get; set; }
        public string Nombre { get; set; }
        public string Cuit { get; set; }
        public string NumTelefonico { get; set; }
        public string Email { get; set; }
        public Direccion Direccion { get; set; }
        public List<Cancha> Canchas { get; set; } = new List<Cancha>();

        //constructors
        public Club(long id, string nombre, string cuit, string numTelefonico, string email, Direccion direccion)
        {
            Id = id;
            Nombre = nombre;
            Cuit = cuit;
            NumTelefonico = numTelefonico;
            Email = email;
            Direccion = direccion;
        }

        public Club(long id, string nombre, string cuit, string numTelefonico, string email, Direccion direccion, List<Cancha> canchas)
        {
            Id = id;
            Nombre = nombre;
            Cuit = cuit;
            NumTelefonico = numTelefonico;
            Email = email;
            Direccion = direccion;
            Canchas = canchas;
        }

        //methods

    }
}