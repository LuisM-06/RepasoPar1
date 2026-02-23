using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repaso_U1
{
    internal class Empleado
    {
        int noEmpleado;
        string nombre;
        string apellido;
        decimal Sueldohora;

        public int NoEmpleado { get => noEmpleado; set => noEmpleado = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public decimal Sueldohora1 { get => Sueldohora; set => Sueldohora = value; }
    }
}
