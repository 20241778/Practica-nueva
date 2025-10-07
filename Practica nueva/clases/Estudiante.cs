using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practica_nueva.clases
{
    public class Estudiante : Miembro
    {
        public Estudiante(string n) : base(n) { }
        public override void Presentarse() => Console.WriteLine($"Soy {Nombre}, estudiante.");
    }
}
