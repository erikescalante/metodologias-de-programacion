using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;

namespace GolAhora.Models
{
    public class Direccion
    {
        private string _calle;
        private int _numero;
        private string _codigoPostal;
        private string _localidad;
        private string _provincia;
        private string _pais;

        public Direccion(string calle, int numero, string codigoPostal, string localidad, string provincia, string pais)
        {
            this._calle = calle;
            this._numero = numero;
            this._codigoPostal = codigoPostal;
            this._localidad = localidad;
            this._provincia = provincia;
            this._pais = pais;
        }

        public string Calle
        {
            get { return _calle; }
            set { _calle = value; }
        }

        public int Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        public string CodigoPostal
        {
            get { return _codigoPostal; }
            set { _codigoPostal = value; }
        }

        public string Localidad
        {
            get { return _localidad; }
            set { _localidad = value; }
        }

        public string Provincia
        {
            get { return _provincia; }
            set { _provincia = value; }
        }

        public string Pais
        {
            get { return _pais; }
            set { _pais = value; }
        }


    }
}
