using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practica_nueva.clases
{
    internal class Administrativo : Empleado
    {
        public Administrativo(string n) : base(n) { }
        public override void Presentarse() => Console.WriteLine($"Soy {Nombre}, administrativo.");
    }
}
