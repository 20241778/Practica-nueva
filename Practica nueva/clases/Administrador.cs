using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practica_nueva.clases
{
    internal class Administrador : Docente
    {
        public Administrador(string n) : base(n) { }
        public override void Presentarse() => Console.WriteLine($"Soy {Nombre}, administrador.");
    }
}
