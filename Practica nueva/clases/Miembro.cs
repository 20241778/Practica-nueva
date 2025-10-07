using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_nueva.clases
{
    public class Miembro
    {
        public string Nombre { get; set; }

        public Miembro(string nombre)
        {
            Nombre = nombre;
        }

        public virtual void Presentarse()
        {
            Console.WriteLine($"Soy {Nombre}, miembro.");
        }
    }
}
