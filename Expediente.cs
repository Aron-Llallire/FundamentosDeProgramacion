using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto11111
{
    // Clase que representa un expediente de la mesa de partes
    // (igual que la clase Usuario que vimos en clase)
    internal class Expediente
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Dni { get; set; }
        public string Tipo { get; set; }

        // Constructor vacío
        public Expediente()
        {
            Codigo = "";
            Nombre = "";
            Dni = "";
            Tipo = "";
        }

        // Constructor con todos los datos
        public Expediente(string codigo, string nombre, string dni, string tipo)
        {
            Codigo = codigo;
            Nombre = nombre;
            Dni = dni;
            Tipo = tipo;
        }
    }
}
